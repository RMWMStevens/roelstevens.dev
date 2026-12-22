# Hosting

Source: the base of the site; only Roel's decisions are here, from the autopilot questions.

## 1. Where does the site get .NET from on the server?

**Decision:** Ubuntu's .NET (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **Ubuntu's .NET (chosen):** security fixes install by themselves; a release is 2 MB.
- Own .NET in each release: runs exactly the tested version, but a security fix waits for a deploy; a release is 108 MB.

**Why:** fixes reach the public site without a deploy. **Undo:** easy.

## 2. Is the site reachable only through Cloudflare?

**Decision:** yes (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **Only through Cloudflare (chosen):** plus a monthly check that Cloudflare's addresses did not change.
- Also directly, as parked on 2026-12-09: Cloudflare's protection can be skipped.

**Why:** the Apache file is written now anyway, and the site becomes an app with API keys. **Undo:** remove the block and reload.

## 3. Does the app get a memory limit?

**Decision:** 512 MB (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **512 MB (chosen):** above it, Linux restarts only this app.
- No limit yet: measure first; no protection until then.

**Why:** it protects the other sites on the server. **Undo:** one line.

## 4. Which locks does the server user of the site get?

**Decision:** no SSH login with a password, and CGI (an old way for a website to run scripts) off, as for rsipe.com (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **Both (chosen):** nobody can guess the password to get in; files are uploaded with a key or as root.
- Only CGI off: password login stays possible.
- Neither: the server stays as it is.

**Why:** nobody needs the password. **Undo:** easy.

## 5. What can the app do on the server?

**Decision:** it runs locked down and can write only to its own data folder (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** easy, one service file.

## 6. Where is the limit of 1 MiB per request enforced?

**Decision:** in Apache as well as in the app (recommendation picked by Roel, 2026-12-23).

**Alternatives**
- **In Apache and in the app (chosen):** Apache refuses a request that announces more than 1 MiB, with a clear 413 before the whole body is sent. A project that needs bigger uploads also needs the Apache file changed on the server by hand, and an upload that announces no size is stopped by the app only.
- Only in the app: simplest, and no server step for a project, but one layer less, and large uploads are sent in full and can end in a 502.

**Why:** not asked. **Undo:** easy, remove the lines and reload Apache.

## 7. How do Apache and the app talk to each other on the server?

**Decision:** through a socket file that only the two of them can use (recommendation accepted under Roel's auto mode, 2026-12-23).

**Alternatives**
- **Socket file (chosen):** nobody else can take the address, and other users on the server cannot reach the app; the files on the server change once, before the go-live.
- The system holds the port: visitors wait during a deploy instead of getting an error, but it needs extra settings, or an app that keeps crashing frees the port again.
- Leave the port open: someone who broke into another site on the server can take it while the app is down, and gets the visitors and their API keys.

**Why:** the simplest way that closes the hole, without app code. **Undo:** easy, three files on the server.

## 8. How much of the processor may the site use?

**Decision:** at most 2 of the 4 cores, no swap, and at most 256 processes and threads (recommendation accepted under Roel's auto mode, 2026-12-23).

**Alternatives**
- **2 cores (chosen):** the other sites always keep 2, but idle cores above that stay unused.
- 1 core: safer for the others, but the start can get slower.
- Only a low priority: faster under load, but a flood still makes the whole server busy.

**Why:** a flood of requests must not slow the client's shop. **Undo:** easy, one line per limit.
