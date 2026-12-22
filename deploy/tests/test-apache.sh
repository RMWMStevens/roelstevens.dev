#!/usr/bin/env bash
#
# Runs Apache with deploy/roelstevens-dev-ssl.conf in a test website on port 8099, with a fake
# app on the socket file, and checks the headers the app gets, the body limit, the ACME folder,
# and that a client other than Cloudflare or the machine itself gets 403. Who may use the socket
# is tested by test-service.sh.
# Needs Linux with apache2, python3 and sudo, as on the GitHub runner. It changes the machine's
# Apache setup and restarts Apache, so it runs only in GitHub Actions:
#
#   bash deploy/tests/test-apache.sh

set -euo pipefail

[[ "${GITHUB_ACTIONS:-}" == "true" ]] || {
    echo "test-apache: runs only in GitHub Actions, because it changes this machine's Apache setup" >&2
    exit 1
}

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
deploy_dir="$(cd "${script_dir}/.." && pwd)"
readonly SITE_ROOT=/var/www/roelstevens-dev-test
readonly BASE=http://127.0.0.1:8099
readonly SOCKET_DIR=/run/roelstevens-dev

work="$(mktemp -d)"
app_pid=""
# Also stops Apache, so the later steps of the CI job run without it.
cleanup() {
    if [[ -n "$app_pid" ]]; then kill "$app_pid" 2> /dev/null || true; fi
    sudo systemctl stop apache2 2> /dev/null || true
    sudo rm -rf -- "$SOCKET_DIR"
    rm -rf -- "$work"
}
trap cleanup EXIT

# The website as Virtualmin makes it: a document root with an ACME file.
sudo mkdir -p "${SITE_ROOT}/.well-known/acme-challenge"
echo acme-test | sudo tee "${SITE_ROOT}/.well-known/acme-challenge/test" > /dev/null
sudo tee /etc/apache2/sites-available/roelstevens-dev-test.conf > /dev/null << EOF
Listen 127.0.0.1:8099
<VirtualHost 127.0.0.1:8099>
    ServerName roelstevens.dev
    DocumentRoot ${SITE_ROOT}
    Include ${deploy_dir}/roelstevens-dev-ssl.conf
</VirtualHost>
EOF
sudo a2enmod -q proxy proxy_http headers
sudo a2ensite -q roelstevens-dev-test
sudo apache2ctl configtest
sudo systemctl restart apache2

# A fake app: echoes the headers it gets from Apache.
sudo install -d -o "$(id -u)" -m 755 "$SOCKET_DIR"
python3 - "${SOCKET_DIR}/app.sock" << 'EOF' &
import http.server
import os
import socketserver
import sys

class Server(socketserver.ThreadingMixIn, socketserver.UnixStreamServer):
    daemon_threads = True

class Handler(http.server.BaseHTTPRequestHandler):
    def do_GET(self):
        body = "host={} proto={} for={}".format(
            self.headers["Host"], self.headers["X-Forwarded-Proto"], self.headers["X-Forwarded-For"]).encode()
        self.send_response(200)
        self.send_header("Content-Type", "text/plain")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    # Reads the body first: an answer to a half-read request can reach Apache as a broken connection.
    def do_POST(self):
        self.rfile.read(int(self.headers["Content-Length"] or 0))
        self.do_GET()

    def log_message(self, *args):
        pass

server = Server(sys.argv[1], Handler)
# Open to all, so Apache's user gets in.
os.chmod(sys.argv[1], 0o666)
server.serve_forever()
EOF
app_pid=$!
for _ in {1..50}; do
    curl -s -o /dev/null -H 'Host: roelstevens.dev' -H 'X-Forwarded-Proto: https' \
        --unix-socket "${SOCKET_DIR}/app.sock" http://localhost/ && break
    sleep 0.1
done

passed=0
failed=0
status=""

# request <path> [curl options...]: with Host roelstevens.dev. Sets $status; the body lands in $work.
request() {
    local path="$1"
    shift
    status="$(curl -sS -o "${work}/body" -w '%{http_code}' "$@" -H 'Host: roelstevens.dev' "${BASE}${path}")"
}

# check <description> <got> <expected>
check() {
    if [[ "$2" == "$3" ]]; then
        echo "ok - $1"
        passed=$((passed + 1))
    else
        echo "not ok - $1: got '$2', expected '$3'"
        failed=$((failed + 1))
    fi
}

request /echo
check "Apache passes Host, the scheme and the client address" "$(cat "${work}/body")" "host=roelstevens.dev proto=https for=127.0.0.1"

# The app takes the last address in X-Forwarded-For, which is the one Apache adds.
request /echo -H 'X-Forwarded-For: 198.51.100.7'
check "Apache adds the client address after a sent X-Forwarded-For" "$(cat "${work}/body")" "host=roelstevens.dev proto=https for=198.51.100.7, 127.0.0.1"

request /.well-known/acme-challenge/test
check "an ACME file is served by Apache" "$(cat "${work}/body")" acme-test

head -c 1048576 /dev/zero > "${work}/largest"
request /echo --data-binary "@${work}/largest"
check "a body of exactly 1 MiB reaches the app" "$status" 200

# The fake app answers every request with 200, so a 413 comes from Apache. curl sends a body this
# large with "Expect: 100-continue" (it waits for Apache's go-ahead); 'Expect:' sends it without.
head -c 1048577 /dev/zero > "${work}/too-large"
for expect in 'Expect: 100-continue' 'Expect:'; do
    request /echo -H "$expect" --data-binary "@${work}/too-large"
    check "a body over 1 MiB gives 413 (${expect})" "$status" 413
    check "a body over 1 MiB gives a plain error that names no server (${expect})" "$(cat "${work}/body")" "Request body too large"
done

# Who may connect is checked before the size.
request /echo --interface 127.0.0.2 --data-binary "@${work}/too-large"
check "from another address: a body over 1 MiB gives 403" "$status" 403

# A client that is not Cloudflare or the machine itself gets 403 on every path, with a plain
# text body that names no server. Linux answers every 127.x address on its loopback, and the
# directives let in only 127.0.0.1 of those.
for path in / /health /echo /.well-known/acme-challenge/test; do
    request "$path" --interface 127.0.0.2
    check "from another address: ${path} gives 403" "$status" 403
    check "from another address: ${path} gives a plain Forbidden" "$(cat "${work}/body")" Forbidden
done

echo "test-apache: ${passed} passed, ${failed} failed"
[[ "$failed" -eq 0 ]]
