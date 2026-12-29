# Security

> Scope: all code, config, workflows and deploy files in this repo.

This site is public and runs on a server Roel owns. When security and convenience conflict, security wins, and you ask Roel before you trade any of it away.

## Access

1. **Deny by default.** A project's group calls `RequireAuthorization("project:{slug}")`, so every endpoint needs an API key for that project. An endpoint is public only when it calls `.AllowAnonymous()` on purpose. Never map endpoints outside a project group, except the host's own `/health` and `/openapi/{slug}.json`. Tests in `SecurityTests` check this.
2. **API keys only as hashes, only in the header.** Config holds the SHA-256 hash of a key, never the key. Clients send it in `X-Api-Key`, never in the query string: query strings end up in the Apache access log.
3. Keys are per project and per client (`Name`), so one client can lose access alone. There are no user accounts, passwords or sessions: adding one needs a design talk with Roel first.
4. Compare secrets with `CryptographicOperations.FixedTimeEquals`. Make keys and tokens with `RandomNumberGenerator`.
5. CORS is off. A project that needs it adds a policy with explicit origins, never `AllowAnyOrigin()` with credentials.

## Input and output

6. **Check every input where it comes in:** a maximum length on every string, a range on every number, an allow-list for every fixed set of values. Bad input gets `400` with ValidationProblem.
7. Never build SQL, shell commands or file paths from user input by joining strings. Strip path separators and `..` from a file name, and keep it inside the project's data folder.
8. Never use `MarkupString` with user input. Check the shape of untrusted JSON before you use it.
9. A call to a URL that comes from user input checks the host against an allow-list first.
10. Errors are generic: ProblemDetails without exception details for the API, the `Error` page for pages.

## Server and browser

11. `SecurityHeadersMiddleware` sets a strict CSP, `nosniff`, `no-referrer`, frame blocking and HSTS. Every page runs a script of the site's own (`menu.js`, which closes the list of the bar, and with Escape the explanation of a word), the home page also `nerd.js` (the nerd version) and the app pages and the hardware page also `pictures.js` (the arrow keys, a swipe and two buttons in the picture popups), so every page's CSP allows scripts from the site itself (`script-src 'self'`). Inline scripts and scripts from elsewhere stay blocked, and no page has inline styles or scripts.
12. On the server Kestrel listens only on the socket `/run/roelstevens-dev/app.sock`, which only the app's user and its group (Apache) can use; never on a port, which another user on the server could take. It hides its `Server` header. A request body is at most 1 MiB unless an endpoint raises its own limit; a higher limit also needs the Apache file (`deploy/roelstevens-dev-ssl.conf`) changed and installed on the server. Apache lets only Cloudflare in.
13. Invalid security config stops the app from starting.
14. Every project runs in one process: no blocked threads, no unbounded memory, no background work without a limit.
15. Log that a key was rejected, never the key itself.

## Supply chain and deploy

16. **Ask Roel before you add a NuGet package or a GitHub Action.** `packages.lock.json` is committed, CI restores with `--locked-mode`, and a known vulnerability (NuGetAudit) fails the build.
17. A release has no .NET of its own: the server's updates bring runtime fixes. Merge Dependabot updates soon, and remove packages that are no longer used.
18. GitHub Actions are pinned to a full commit SHA. The `build` job has no secrets; only the `deploy` job uses the `production` environment.
19. The deploy SSH key can only run the deploy script (`command=` plus `restrict`), and CI cannot change that script.
20. **Never weaken a control to get green.** Don't turn off auth, analyzers, hooks, tests or CI checks. No `--no-verify`. No `#pragma warning disable` or `NoWarn` without a written reason and Roel's OK.

## Privacy

21. The site sets no cookies and has no tracking or analytics. Adding one, or any third-party script, needs Roel's OK and a way to ask consent.
22. Personal data on the site is only Roel's name, photo, work history, education, hobbies without club or place names, home town (Drempt, Gelderland), GitHub, LinkedIn, info@roelstevens.dev, Roel's age in a story, family and a partner without names, and Roel's computers and home servers (never how much the home servers store or how many drives they have). Never a street address, phone number, date of birth, another e-mail address or references.
23. Data a project stores about people has a set retention time and a cleanup job.
