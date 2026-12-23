# Deploying roelstevens.dev

The one-time setup of the VPS (Ubuntu with Virtualmin and Apache), and how to change it later. **Nothing is deployed until these steps are done and the GitHub variable `DEPLOY_ENABLED` is `true`.** Until then, CI only checks and builds, and tests while the repo is public.

```
Browser ──HTTPS──▶ Cloudflare ──HTTPS──▶ Apache ──HTTP over a socket file──▶ Kestrel (systemd: roelstevens-dev)

GitHub Actions ──SSH, forced command──▶ /usr/local/bin/roelstevens-dev-deploy ──▶ ~/app/releases/<id>, ~/app/current
```

On the server:

```
/home/roelstevens/app/
  releases/<yyyyMMddHHmmss-sha7>/   one folder per release; the newest 3 are kept
  current -> releases/<id>          the live release
  data/                             the only folder the app can write to
    keys/                           ASP.NET Core data protection keys
/etc/roelstevens-dev/app.env        API key hashes (root, mode 600)
/etc/systemd/system/roelstevens-dev.service
/etc/sudoers.d/roelstevens-dev
/etc/apache2/roelstevens-dev-ssl.conf
/usr/local/bin/roelstevens-dev-deploy
/run/roelstevens-dev/app.sock      the app listens here; systemd makes the folder when the service starts
```

The app listens on no port: any user on the server may take a free port above 1023, and would get the visitors while the app is down. Only `roelstevens` and its group, which holds Apache's user `www-data`, can use the socket.

A release holds no .NET of its own. The server runs it with Ubuntu's ASP.NET Core 10 runtime, so security fixes arrive with the server's updates.

SSH to `<server name>`: the DNS name that points straight at the server, which this repo does not give. `roelstevens.dev` goes through Cloudflare, which does not pass SSH. Copy the folder `deploy/` to the server first, and run the server commands below as root in that folder.

---

## 0. Check the server

```bash
dotnet --list-runtimes | grep "Microsoft.AspNetCore.App 10"   # else: apt install aspnetcore-runtime-10.0
id -nG www-data | tr ' ' '\n' | grep -x roelstevens          # once the website of step 1 exists
```

Virtualmin puts `www-data` in the group of each website's user. Without that, Apache cannot reach the app: stop here.

## 1. Website, TLS and Cloudflare

1. The virtual server `roelstevens.dev` has the Apache website and SSL website features on, a Let's Encrypt certificate for `roelstevens.dev` and `www.roelstevens.dev`, and the redirect from HTTP to HTTPS (**Web Configuration → Website Options**). PHP is off.
2. Cloudflare proxies `roelstevens.dev` and `www`. **Bot Fight Mode is off**: it would block the health check of the deploy job.
3. Apache gets the visitor's address from Cloudflare with `mod_remoteip`, set up once for the whole server in `/etc/apache2/conf-available/cloudflare-remoteip.conf`. Without it, all visitors behind one Cloudflare server share one request limit.

## 2. The domain user

The user `roelstevens` needs a normal login shell such as `/bin/bash`, and must not be in a chroot jail: the deploy key's forced command runs through that shell. It logs in with a key only, and CGI is off:

```bash
virtualmin modify-web --domain roelstevens.dev --disable-cgi
printf '\nMatch User roelstevens\n    PasswordAuthentication no\n' >> /etc/ssh/sshd_config
sshd -t && systemctl reload ssh
```

## 3. Folders and the secrets file

```bash
sudo -u roelstevens mkdir -p -m 700 /home/roelstevens/app /home/roelstevens/app/releases /home/roelstevens/app/data /home/roelstevens/app/data/keys
install -d -o root -g root -m 700 /etc/roelstevens-dev
install -o root -g root -m 600 /dev/null /etc/roelstevens-dev/app.env
```

`app.env` stays empty until step 8.

## 4. systemd unit

```bash
sed "s/__USER__/roelstevens/g" roelstevens-dev.service > /etc/systemd/system/roelstevens-dev.service
systemctl daemon-reload
systemctl enable roelstevens-dev
```

Don't start it: there is no release yet. The first deploy starts it.

Check what systemd read. It prints `RuntimeDirectory=roelstevens-dev`, `CPUQuotaPerSecUSec=2s`, `MemorySwapMax=0` and `TasksMax=256`:

```bash
systemctl show roelstevens-dev -p RuntimeDirectory -p CPUQuotaPerSecUSec -p MemorySwapMax -p TasksMax
```

When `roelstevens-dev.service` changes in the repo, run the first three commands of this step again (`enable` changes nothing then), and restart the app when it runs.

## 5. sudoers rule

```bash
sed "s/__USER__/roelstevens/g" sudoers.roelstevens-dev > /root/sudoers.roelstevens-dev
visudo -cf /root/sudoers.roelstevens-dev && install -o root -g root -m 0440 /root/sudoers.roelstevens-dev /etc/sudoers.d/roelstevens-dev
rm /root/sudoers.roelstevens-dev
```

The domain user can now run exactly `sudo /usr/bin/systemctl restart roelstevens-dev`, and nothing else.

## 6. Deploy script and deploy key

Test the script on the server, and install it only when every test passes. The test uses a temporary folder and fake `sudo` and `curl`, so it changes nothing:

```bash
bash tests/test-deploy.sh && install -o root -g root -m 0755 roelstevens-dev-deploy.sh /usr/local/bin/roelstevens-dev-deploy
```

The script refuses a release over 100 MiB, packed or unpacked, and an upload that takes more than 5 minutes.

On your own PC, create a key pair that is only for GitHub Actions. Press Enter twice when it asks for a passphrase: a job cannot type one.

```powershell
ssh-keygen -t ed25519 -f "$env:USERPROFILE/roelstevens-dev-deploy" -C github-deploy
```

The key lands in your user folder, outside any repo.

On the server, with the contents of `roelstevens-dev-deploy.pub` in place of `<public key>`:

```bash
sudo -u roelstevens install -d -m 700 /home/roelstevens/.ssh
echo 'restrict,command="/usr/local/bin/roelstevens-dev-deploy" <public key>' | sudo -u roelstevens tee -a /home/roelstevens/.ssh/authorized_keys > /dev/null
chmod 600 /home/roelstevens/.ssh/authorized_keys
```

Check from your PC that the key can do nothing else. Both commands must print `deploy: only 'deploy <release-id>' is allowed`:

```powershell
ssh -i "$env:USERPROFILE/roelstevens-dev-deploy" roelstevens@<server name>
ssh -i "$env:USERPROFILE/roelstevens-dev-deploy" roelstevens@<server name> ls
```

The script is root-owned, so neither CI nor the app can change it. When `deploy/roelstevens-dev-deploy.sh` changes in the repo, test and install it again.

## 7. Apache

**Do this right before the first deploy.** From this step on Apache serves the app instead of the files in `public_html`, so the site answers 503 until the app runs.

```bash
a2enmod proxy proxy_http headers
install -o root -g root -m 0644 roelstevens-dev-ssl.conf /etc/apache2/roelstevens-dev-ssl.conf
```

In **Virtualmin → roelstevens.dev → Web Configuration → Configure SSL Website → Edit Directives**, add this line at the end, and save:

```
Include /etc/apache2/roelstevens-dev-ssl.conf
```

Then `apache2ctl configtest && systemctl reload apache2`.

From now on only Cloudflare reaches the site. This must give 403, from your PC:

```
curl.exe -sS -o NUL -w "%{http_code}" --resolve roelstevens.dev:443:<server IP> https://roelstevens.dev/health
```

When the file changes in the repo, install it again and reload. Virtualmin can drop the `Include` line when you turn the website or SSL feature off and on again, so check it after such a change.

The workflow `cloudflare-ips.yml` compares the ranges in the file with Cloudflare's lists once a month, and fails when they differ.

## 8. API keys

Do this after the first deploy. Create a key on your PC (Windows PowerShell 5.1 or newer):

```powershell
$bytes = New-Object byte[] 32; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$key  = [Convert]::ToBase64String($bytes)
$hash = -join ([Security.Cryptography.SHA256]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes($key)) | ForEach-Object { $_.ToString("x2") })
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
systemctl restart roelstevens-dev
```

Use it in the `X-Api-Key` header on `https://roelstevens.dev/hello/api/whoami`. To revoke a key, remove its block and restart. An invalid entry stops the app from starting, so check `systemctl status roelstevens-dev` after every change.

## 9. GitHub

1. **Settings → Environments → New environment** `production`:
   - Deployment branches: selected branches only, `main`.
   - Secrets:

     | Secret | Value |
     |---|---|
     | `DEPLOY_SSH_KEY` | contents of the private key file `roelstevens-dev-deploy` in your user folder |
     | `DEPLOY_KNOWN_HOSTS` | output of `ssh-keyscan` (see below) |
     | `DEPLOY_HOST` | `<server name>`; a secret, so a public log does not show it |

   - Variables:

     | Variable | Value |
     |---|---|
     | `DEPLOY_PORT` | `22` |
     | `DEPLOY_USER` | `roelstevens` |

2. Pin the server's host key. On your PC run `ssh-keyscan -t ed25519 <server name>`. On the server run `ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub`. Store the `ssh-keyscan` line as `DEPLOY_KNOWN_HOSTS` only when both show the same fingerprint.
3. Delete the private key file from your PC. You can always create a new pair.
4. **Settings → Rules → Rulesets**, a branch ruleset for `main`: require a pull request, block force pushes, restrict deletions, and require the `build` status check. Bypass list: **Repository admin**, **For pull requests only**. Every pull request reports it, also one that changes only docs: a required check must report on every pull request. While the repo is private, the job is skipped on a pull request, and GitHub counts that as passed: run the checks on your PC before a merge.
5. **Settings → Advanced Security**: turn on Dependabot alerts and security updates.
6. Last: **Settings → Secrets and variables → Actions → Variables**, add the repository variable `DEPLOY_ENABLED` with the value `true`.

## 10. First deploy

**Actions → CI → Run workflow** on `main`. The deploy job ends with `roelstevens.dev says: Healthy <version>+<commit>`.

## 11. Checks after the first deploy

On the server:

```bash
systemctl status roelstevens-dev                     # active (running)
journalctl -u roelstevens-dev -n 50                  # no errors
stat -c '%a %U %G %n' /run/roelstevens-dev /run/roelstevens-dev/app.sock   # 750 and 770, roelstevens roelstevens
sudo -u www-data curl -sS --unix-socket /run/roelstevens-dev/app.sock http://127.0.0.1/health   # Healthy <version>+<commit>
ss -tlnp | grep -c ':5080'                           # 0: the app listens on no port
systemctl show roelstevens-dev -p MemoryCurrent -p MemoryPeak -p TasksCurrent   # memory well under 536870912 (512 MB), tasks under 256
```

From your PC:

```bash
curl -I http://roelstevens.dev/                      # redirect to https
curl -sS https://roelstevens.dev/health              # Healthy <version>+<commit>
curl -sSI https://roelstevens.dev/ | grep -i -e content-security -e strict-transport
curl -sS https://roelstevens.dev/hello/api/nope      # 404 JSON
curl -sS https://roelstevens.dev/hello/api/whoami    # 401 JSON
```

With your API key, `whoami` must show your own public IP, `https` and `roelstevens.dev`. That proves Cloudflare and Apache pass the client address and scheme correctly.

Put a test file in `/home/roelstevens/public_html/.well-known/acme-challenge/test` and open `http://roelstevens.dev/.well-known/acme-challenge/test`. Apache must serve it, so Let's Encrypt renewals keep working.

## Rollback

The deploy script rolls back on its own when the new release fails the health check, and removes that release. To go back by hand, as `roelstevens`:

```bash
ls -1 ~/app/releases
ln -sfn ~/app/releases/<older-id> ~/app/current.tmp && mv -Tf ~/app/current.tmp ~/app/current
sudo /usr/bin/systemctl restart roelstevens-dev
```

The next deploy from `main` replaces it again.

## Stop deploying

Set `DEPLOY_ENABLED` to `false`, or remove the deploy key's line from `authorized_keys`.
