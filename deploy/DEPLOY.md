# Deploying roelstevens.dev

This is the one-time setup of the VPS (Virtualmin/Webmin with Apache). **Nothing is deployed until you finish these steps and set the GitHub variable `DEPLOY_ENABLED` to `true`.** Until then, CI only builds and tests.

```
Browser ──HTTPS──▶ Apache (Virtualmin, Let's Encrypt) ──HTTP 127.0.0.1:5080──▶ Kestrel (systemd: roelstevens-dev)

GitHub Actions ──SSH, forced command──▶ /usr/local/bin/roelstevens-dev-deploy ──▶ ~/app/releases/<id>, ~/app/current
```

On the server:

```
/home/<user>/app/
  releases/<yyyyMMddHHmmss-sha7>/   one folder per release; the newest 3 are kept
  current -> releases/<id>          the live release
  data/                             the only folder the app can write to
    keys/                           ASP.NET Core data protection keys
/etc/roelstevens-dev/app.env        API key hashes (root, mode 600)
/etc/systemd/system/roelstevens-dev.service
/etc/sudoers.d/roelstevens-dev
/usr/local/bin/roelstevens-dev-deploy
```

In the commands below, `<user>` is the Unix user of the `roelstevens.dev` virtual server (Virtualmin shows it as the administration username), `<host>` is the server's host name, and `<port>` is its SSH port. Copy the files in `deploy/` to the server first, for example to your home folder.

---

## 0. Check the server

```bash
uname -m               # x86_64 = linux-x64 (the default). aarch64: set RUNTIME_ID to linux-arm64 in .github/workflows/ci.yml
cat /etc/os-release    # must be a distribution that .NET 10 supports
command -v systemctl   # must print /usr/bin/systemctl; otherwise change the path in the sudoers file and the deploy script
getenforce 2>/dev/null # "Enforcing" means SELinux is on; see step 7
```

Also note the Virtualmin version (System Information). Menu names below can differ a little between versions.

## 1. Virtualmin: website and TLS

1. Make sure the virtual server `roelstevens.dev` has the Apache website and SSL website features on.
2. **Server Configuration → SSL Certificate → Let's Encrypt**: request a certificate for `roelstevens.dev` and `www.roelstevens.dev`.
3. Turn on the redirect from HTTP to HTTPS (in recent versions under **Web Configuration → Website Options**).
4. Optional: set the PHP execution mode to none (**Web Configuration → PHP Options**). The site needs no PHP.

## 2. The domain user

- It needs a normal login shell such as `/bin/bash`, and it must not be in a chroot jail. The deploy key's forced command runs through that shell.
- Each release is about 110 MB. With 3 releases and one upload, keep at least 500 MB free in the domain's disk quota.

## 3. Folders and the secrets file

```bash
sudo -u <user> mkdir -p -m 700 /home/<user>/app/releases /home/<user>/app/data/keys
sudo install -d -o root -g root -m 700 /etc/roelstevens-dev
sudo install -o root -g root -m 600 /dev/null /etc/roelstevens-dev/app.env
```

`app.env` stays empty for now; step 8 fills it. See `app.env.example` for the format.

## 4. systemd unit

```bash
sed "s/__USER__/<user>/g" roelstevens-dev.service | sudo tee /etc/systemd/system/roelstevens-dev.service > /dev/null
sudo systemctl daemon-reload
sudo systemctl enable roelstevens-dev
systemd-analyze security roelstevens-dev
```

Don't start it yet: there is no release. The first deploy starts it. `systemd-analyze security` shows the sandbox score; lower is better.

## 5. sudoers rule

```bash
sed "s/__USER__/<user>/g" sudoers.roelstevens-dev > /tmp/sudoers.roelstevens-dev
sudo visudo -cf /tmp/sudoers.roelstevens-dev
sudo install -o root -g root -m 0440 /tmp/sudoers.roelstevens-dev /etc/sudoers.d/roelstevens-dev
rm /tmp/sudoers.roelstevens-dev
```

The domain user can now run exactly `sudo /usr/bin/systemctl restart roelstevens-dev`, and nothing else.

## 6. Deploy script and deploy key

On your own PC, create a key pair that is only for GitHub Actions:

```bash
ssh-keygen -t ed25519 -f roelstevens-dev-deploy -N "" -C github-deploy
```

On the server:

```bash
sudo install -o root -g root -m 0755 roelstevens-dev-deploy.sh /usr/local/bin/roelstevens-dev-deploy
sudo -u <user> install -d -m 700 /home/<user>/.ssh
echo 'restrict,command="/usr/local/bin/roelstevens-dev-deploy" <contents of roelstevens-dev-deploy.pub>' \
  | sudo -u <user> tee -a /home/<user>/.ssh/authorized_keys > /dev/null
sudo chmod 600 /home/<user>/.ssh/authorized_keys
```

Check from your PC that the key can do nothing else. Both commands must print `deploy: only 'deploy <release-id>' is allowed` and stop:

```bash
ssh -i roelstevens-dev-deploy -p <port> <user>@<host>
ssh -i roelstevens-dev-deploy -p <port> <user>@<host> ls
```

The script is root-owned, so neither CI nor the app can change it. When `deploy/roelstevens-dev-deploy.sh` changes in the repo, install it again with the first command above.

## 7. Apache

1. Modules. On Debian/Ubuntu:

   ```bash
   sudo a2enmod proxy proxy_http headers
   sudo systemctl reload apache2
   ```

   On Alma/Rocky/RHEL these modules are loaded by default. If SELinux is enforcing, also allow Apache to connect to the app:

   ```bash
   sudo setsebool -P httpd_can_network_connect 1
   ```

2. **Virtualmin → roelstevens.dev → Web Configuration → Configure SSL Website → Edit Directives**: paste `apache-ssl-vhost.conf` at the end, then save and apply.
3. Check the config: `sudo apachectl configtest`.

Virtualmin keeps these lines when it renews the certificate. It can drop them when you turn the website or SSL feature off and on again, or re-apply a template. The file in the repo is the source of truth: paste it again after such a change. *(This is based on Virtualmin forum reports, not on official documentation.)*

> ⚠️ UNCERTAIN: on SELinux systems, systemd may refuse to run a program under `/home` (the unit fails with status `203/EXEC`). If that happens, don't turn SELinux off. Stop there and we'll set the right file context together.

## 8. API keys

Create a key on your PC. PowerShell 7:

```powershell
$key  = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($key))).ToLowerInvariant()
"Key:  $key"; "Hash: $hash"
```

Or bash:

```bash
key="$(openssl rand -base64 32)"; echo "Key:  $key"
printf '%s' "$key" | sha256sum | cut -d' ' -f1
```

Store the key in your password manager. Put **only the hash** on the server:

```bash
sudoedit /etc/roelstevens-dev/app.env     # add a block as in app.env.example
sudo systemctl restart roelstevens-dev
```

Use it with `curl -H "X-Api-Key: <key>" https://roelstevens.dev/hello/api/whoami`. To revoke a key, remove its block, renumber the rest from 0 without gaps, and restart. An invalid entry stops the app from starting, so check `systemctl status roelstevens-dev` after every change.

## 9. GitHub

1. **Settings → Environments → New environment** `production`:
   - Deployment branches: selected branches only, `main`.
   - Optional: add yourself as required reviewer, so every deploy waits for your approval.
   - Secrets:

     | Secret | Value |
     |---|---|
     | `DEPLOY_HOST` | `<host>` |
     | `DEPLOY_PORT` | `<port>` |
     | `DEPLOY_USER` | `<user>` |
     | `DEPLOY_SSH_KEY` | contents of the private key file `roelstevens-dev-deploy` |
     | `DEPLOY_KNOWN_HOSTS` | output of `ssh-keyscan` (see below) |

2. Pin the server's host key. On your PC run `ssh-keyscan -p <port> -t ed25519 <host>`. On the server run `ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub`. Only store the `ssh-keyscan` line as `DEPLOY_KNOWN_HOSTS` when both show the same fingerprint.
3. Delete the private key file from your PC. You can always create a new pair.
4. **Settings → Rules → Rulesets**, a branch ruleset for `main`: require a pull request, require the status check `build`, block force pushes, and restrict deletions.
5. **Settings → Code security**: turn on Dependabot alerts and security updates, secret scanning with push protection, and CodeQL default setup.
6. Last: **Settings → Secrets and variables → Actions → Variables**, add `DEPLOY_ENABLED` with the value `true`.

## 10. First deploy

**Actions → CI → Run workflow** on `main`. The deploy job ends with `deploy: <id> is live`.

## 11. Checks after the first deploy

```bash
systemctl status roelstevens-dev                     # active (running)
journalctl -u roelstevens-dev -n 50                  # no errors
ss -tlnp | grep 5080                                 # only 127.0.0.1:5080
curl -I http://roelstevens.dev/                      # 301 to https
curl -sS https://roelstevens.dev/health              # Healthy
curl -sSI https://roelstevens.dev/ | grep -i -e content-security -e strict-transport
curl -sS https://roelstevens.dev/hello/api/nope      # 404 JSON
curl -sS -H "X-Api-Key: <key>" https://roelstevens.dev/hello/api/whoami
```

- `whoami` must show your own public IP, `https` and `roelstevens.dev`. That proves Apache passes the client IP and scheme correctly.
- Put a test file in `/home/<user>/public_html/.well-known/acme-challenge/test` and open `http://roelstevens.dev/.well-known/acme-challenge/test`. Apache must serve it directly, so Let's Encrypt renewals keep working.
- Optional: scan the site with the Mozilla HTTP Observatory.

## Rollback

The deploy script rolls back on its own when the new release fails the health check. To go back by hand, as `<user>`:

```bash
ls -1 ~/app/releases
ln -sfn ~/app/releases/<older-id> ~/app/current.tmp && mv -Tf ~/app/current.tmp ~/app/current
sudo /usr/bin/systemctl restart roelstevens-dev
```

The next deploy from `main` replaces it again.

## Stop deploying

Set `DEPLOY_ENABLED` to `false`, or remove the deploy key's line from `authorized_keys`.
