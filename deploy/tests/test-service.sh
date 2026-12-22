#!/usr/bin/env bash
#
# Installs deploy/roelstevens-dev.service with the built app, for a user it makes for this run,
# and checks who can use the socket, the limits, and the restart after a crash. Needs Linux with
# systemd and sudo, as on the GitHub runner, and a Release build of the site. It adds users and a
# service to the machine, so it runs only in GitHub Actions:
#
#   dotnet build -c Release && bash deploy/tests/test-service.sh

set -euo pipefail

[[ "${GITHUB_ACTIONS:-}" == "true" ]] || {
    echo "test-service: runs only in GitHub Actions, because it adds users and a service to this machine" >&2
    exit 1
}

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
deploy_dir="$(cd "${script_dir}/.." && pwd)"
build_dir="$(cd "${deploy_dir}/../src/RoelStevens.Web/bin/Release/net10.0" && pwd)"
readonly SERVICE=roelstevens-dev
readonly UNIT=/etc/systemd/system/roelstevens-dev.service
readonly SOCKET_DIR=/run/roelstevens-dev
readonly SOCKET="${SOCKET_DIR}/app.sock"
readonly APP_USER=rsdev-test
readonly APP=/home/${APP_USER}/app

cleanup() {
    sudo systemctl stop "$SERVICE" 2> /dev/null || true
    sudo rm -rf -- "$UNIT" "${UNIT}.d"
    sudo systemctl daemon-reload
    sudo gpasswd -d www-data "$APP_USER" > /dev/null 2>&1 || true
    sudo userdel -r "$APP_USER" > /dev/null 2>&1 || true
}
trap cleanup EXIT

# The server as steps 2 to 4 of DEPLOY.md make it, with Apache's user in the group of the app.
# An empty home folder: the runner's /etc/skel is large, and copying it takes long.
sudo useradd --no-create-home --home-dir "/home/${APP_USER}" "$APP_USER"
sudo install -d -o "$APP_USER" -g "$APP_USER" -m 750 "/home/${APP_USER}"
sudo usermod -aG "$APP_USER" www-data
sudo -u "$APP_USER" mkdir -m 700 "$APP" "${APP}/current" "${APP}/data" "${APP}/data/keys"
sudo cp -r "${build_dir}/." "${APP}/current/"
sudo chown -R "${APP_USER}:${APP_USER}" "${APP}/current"
sudo chmod 700 "${APP}/current/RoelStevens.Web"
sed "s/__USER__/${APP_USER}/g" "${deploy_dir}/roelstevens-dev.service" | sudo tee "$UNIT" > /dev/null
# The server has .NET in the standard place. A runner may have it somewhere else.
if [[ -n "${DOTNET_ROOT:-}" ]]; then
    sudo mkdir -p "${UNIT}.d"
    printf '[Service]\nEnvironment=DOTNET_ROOT=%s\n' "$DOTNET_ROOT" | sudo tee "${UNIT}.d/dotnet.conf" > /dev/null
fi
sudo systemctl daemon-reload
sudo systemctl start "$SERVICE" || {
    sudo journalctl -u "$SERVICE" -n 50 --no-pager
    exit 1
}

passed=0
failed=0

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

# health_as <user>: the status of /health through the socket, 000 when the user cannot connect.
health_as() {
    sudo -u "$1" curl -s -o /dev/null -w '%{http_code}' --max-time 5 --unix-socket "$SOCKET" http://127.0.0.1/health || true
}

property() {
    systemctl show "$SERVICE" -p "$1" --value
}

check "the app's user can use the socket" "$(health_as "$APP_USER")" 200
check "Apache's user can use the socket" "$(health_as www-data)" 200
check "another user cannot use the socket" "$(health_as nobody)" 000
check "rights of the socket folder" "$(sudo stat -c '%a %U %G' "$SOCKET_DIR")" "750 ${APP_USER} ${APP_USER}"
check "rights of the socket" "$(sudo stat -c '%a %U %G' "$SOCKET")" "770 ${APP_USER} ${APP_USER}"

pid="$(property MainPID)"
check "the app listens on no port" "$(sudo ss -tlnp | grep -c "pid=${pid}," || true)" 0

check "at most 2 cores" "$(property CPUQuotaPerSecUSec)" 2s
check "at most 512 MB" "$(property MemoryMax)" 536870912
check "no swap" "$(property MemorySwapMax)" 0
check "at most 256 tasks" "$(property TasksMax)" 256
echo "tasks in use: $(property TasksCurrent)"

# A crash: systemd starts the app again after RestartSec, also when the old socket file is left.
sudo kill -KILL "$pid"
new_pid=0
for _ in {1..150}; do
    new_pid="$(property MainPID)"
    [[ "$new_pid" != 0 && "$new_pid" != "$pid" && "$(property ActiveState)" == active ]] && break
    sleep 0.2
done
check "after a crash the app runs again" "$(property ActiveState)" active
check "it is a new process" "$([[ "$new_pid" != 0 && "$new_pid" != "$pid" ]] && echo yes || echo no)" yes
check "Apache's user can use the new socket" "$(health_as www-data)" 200

if (( failed > 0 )); then
    sudo journalctl -u "$SERVICE" -n 50 --no-pager
fi
echo "test-service: ${passed} passed, ${failed} failed"
(( failed == 0 ))
