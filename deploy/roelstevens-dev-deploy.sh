#!/usr/bin/env bash
#
# Forced command for the GitHub Actions deploy key. Install it as a root-owned file:
#
#   sudo install -o root -g root -m 0755 roelstevens-dev-deploy.sh /usr/local/bin/roelstevens-dev-deploy
#
# and add the deploy key to ~/.ssh/authorized_keys of the domain user as:
#
#   restrict,command="/usr/local/bin/roelstevens-dev-deploy" ssh-ed25519 AAAA... github-deploy
#
# The key can then do exactly one thing: `deploy <yyyyMMddHHmmss-sha7>` with the release
# tarball on stdin. The script unpacks the release, switches the `current` symlink,
# restarts the service, checks its health, and rolls back when the check fails.

set -euo pipefail
umask 077

# When the GitHub job stops, nobody reads the output any more. A write then fails instead of
# ending the script, so the rollback still runs.
trap '' PIPE

readonly APP_DIR="${HOME}/app"
readonly RELEASES_DIR="${APP_DIR}/releases"
readonly CURRENT_LINK="${APP_DIR}/current"
readonly LOCK_FILE="${APP_DIR}/deploy.lock"
readonly SERVICE="roelstevens-dev"
readonly SOCKET="/run/roelstevens-dev/app.sock"
# curl takes the Host header from this, and AllowedHosts holds 127.0.0.1.
readonly HEALTH_URL="http://127.0.0.1/health"
readonly KEEP_RELEASES=3
# For the packed upload and for the unpacked release.
readonly MAX_RELEASE_BYTES=$((100 * 1024 * 1024))
readonly UPLOAD_TIMEOUT_SECONDS=300

say() {
    echo "deploy: $*" >&2 || true
}

fail() {
    say "$@"
    exit 1
}

activate() {
    ln -sfn "$1" "${APP_DIR}/current.tmp"
    mv -Tf "${APP_DIR}/current.tmp" "$CURRENT_LINK"
}

healthy() {
    # --retry-all-errors: while the app restarts the socket file is missing, and curl does not
    # retry that by itself.
    curl -fsS --max-time 5 --retry 10 --retry-all-errors --retry-delay 2 \
        --unix-socket "$SOCKET" "$HEALTH_URL" > /dev/null
}

restart_service() {
    sudo -n /usr/bin/systemctl restart "$SERVICE"
}

# 1. Accept only "deploy <release-id>".
read -r -a request <<< "${SSH_ORIGINAL_COMMAND:-}"
[[ ${#request[@]} -eq 2 && "${request[0]}" == "deploy" ]] || fail "only 'deploy <release-id>' is allowed"
release="${request[1]}"
[[ "$release" =~ ^[0-9]{14}-[0-9a-f]{7}$ ]] || fail "invalid release id"

new_dir="${RELEASES_DIR}/${release}"
[[ ! -e "$new_dir" ]] || fail "release ${release} already exists"

# 2. Receive and unpack the tarball in a temporary folder.
mkdir -p "$RELEASES_DIR"
# One deploy at a time. The lock ends with the script.
exec 9> "$LOCK_FILE"
flock -n 9 || fail "another deploy is running"
# A deploy that was killed leaves its upload folder behind.
rm -rf -- "${RELEASES_DIR:?}"/.incoming.*
incoming="$(mktemp -d "${RELEASES_DIR}/.incoming.XXXXXX")"
trap 'rm -rf -- "$incoming"' EXIT

# Read one byte more than the limit, so an oversized upload is rejected instead of cut off.
# The time limit frees the lock when a connection stays open and sends nothing.
status=0
timeout "$UPLOAD_TIMEOUT_SECONDS" head -c $((MAX_RELEASE_BYTES + 1)) > "${incoming}/app.tar.gz" || status=$?
(( status != 124 )) || fail "the upload did not finish within ${UPLOAD_TIMEOUT_SECONDS} seconds"
(( status == 0 )) || fail "receiving the upload failed"
size="$(stat -c %s "${incoming}/app.tar.gz")"
(( size > 0 )) || fail "the upload is empty"
(( size <= MAX_RELEASE_BYTES )) || fail "the upload is larger than ${MAX_RELEASE_BYTES} bytes"

# Count the unpacked bytes before anything is written. head stops gzip at the limit, which gzip
# reports as an error; tar below refuses a broken archive.
unpacked="$(gzip -dc "${incoming}/app.tar.gz" 2> /dev/null | head -c $((MAX_RELEASE_BYTES + 1)) | wc -c)" || true
(( unpacked <= MAX_RELEASE_BYTES )) || fail "the release unpacks to more than ${MAX_RELEASE_BYTES} bytes"

mkdir "${incoming}/files"
tar -xzf "${incoming}/app.tar.gz" -C "${incoming}/files" --no-same-owner
[[ -z "$(find "${incoming}/files" -type l -print -quit)" ]] || fail "the release contains symlinks"
[[ -f "${incoming}/files/RoelStevens.Web" ]] || fail "the release has no RoelStevens.Web executable"
chmod 700 "${incoming}/files/RoelStevens.Web"
mv "${incoming}/files" "$new_dir"

# 3. Switch to the new release, restart, and roll back when it is not healthy.
# Empty when there is no live release yet: readlink -e fails for a missing link.
previous="$(readlink -e "$CURRENT_LINK" || true)"
activate "$new_dir"

if ! { restart_service && healthy; }; then
    say "${release} did not pass the health check"
    # The first release stays: there is nothing to go back to, and `current` points at it.
    [[ -n "$previous" ]] || exit 1
    activate "$previous"
    status=0
    { restart_service && healthy; } || status=$?
    # Only after the restart: until then the failed app may still run from this folder.
    rm -rf -- "${new_dir:?}"
    (( status == 0 )) || fail "rolled back to $(basename "$previous"), but it is not healthy either"
    fail "rolled back to $(basename "$previous")"
fi
say "${release} is live"

# 4. Keep the newest releases. Never delete the live one: the new release.
find "$RELEASES_DIR" -mindepth 1 -maxdepth 1 -type d -name '[0-9]*' -printf '%f\n' \
    | sort -r \
    | tail -n +$((KEEP_RELEASES + 1)) \
    | while read -r old; do
        [[ "$old" == "$release" ]] || rm -rf -- "${RELEASES_DIR:?}/${old}"
    done
