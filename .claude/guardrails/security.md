# Security Guardrails

> **Scope**: all code, config, workflows and deploy files in this repo.
> **Standard**: OWASP Top 10 (2021), OWASP ASVS v4.
> **Priority**: Legal obligation > Security > Correctness > Maintainability > Convenience.
> **Enforcement**: hooks (`.claude/hooks/`), integration tests (`tests/RoelStevens.Web.Tests/SecurityTests.cs`), CI and review.

This site is public and runs on a VPS that Roel owns. A mistake here is a real incident, not a failed test. When security and convenience conflict, security wins, and you ask Roel before you trade any of it away.

## Critical rules (non-negotiable)

1. **Deny by default.** Every project endpoint requires an API key, because its group calls `RequireAuthorization("project:{slug}")`. An endpoint is public only when it calls `.AllowAnonymous()` on purpose. Never map endpoints outside a project group, except the host's own `/health` and `/openapi/{slug}.json`. *(Test-enforced: the endpoint inventory in `SecurityTests`.)*
2. **No secrets in the repo.** No keys, passwords, tokens or connection strings in source, config, tests or docs. Production secrets live only in `/etc/roelstevens-dev/app.env` on the VPS and in the GitHub `production` environment. *(Hook-enforced: `check-hardcoded-secrets.py`.)*
3. **API keys only as hashes, only in the header.** Config holds the SHA-256 hash of a key, never the key itself. Clients send the key in the `X-Api-Key` header, never in the query string: query strings end up in the Apache access log.
4. **Validate every input at the boundary.** Set a maximum length on every string, a range on every number, and an allow-list for every enum-like value. Return `400` with ValidationProblem for bad input.
5. **Parameterised queries only.** Never build SQL, shell commands or file paths from user input by string concatenation.
6. **No PII in logs.** Log entity IDs, never names, e-mail addresses, IP addresses, API keys or request bodies. *(Hook-enforced: `check-pii-in-logs.py`.)*
7. **Lock dependencies.** `packages.lock.json` is committed, and CI restores with `--locked-mode`. NuGetAudit is on, and a known vulnerability breaks the build. Adding a NuGet package or GitHub Action needs Roel's OK first.
8. **Never weaken a control to get green.** No turning off auth, analyzers, hooks, tests or CI checks. No `--no-verify`. No `#pragma warning disable` or `NoWarn` without a written reason and Roel's OK.

---

## OWASP Top 10 — how it applies here

### A01 — Broken access control
- Rule 1 above. The project policy checks the key's `project` claim, so a key for project A gets `403` on project B.
- A project only touches its own route group, its own config section `Projects:<slug>` and its own data folder `~/app/data/<slug>`.
- CORS is off. A project that needs it adds a policy with explicit origins. Never `AllowAnyOrigin()` together with credentials.

### A02 — Cryptographic failures
- TLS ends at Apache (Let's Encrypt via Virtualmin). The app sends HSTS on HTTPS requests.
- Compare secrets with `CryptographicOperations.FixedTimeEquals`, never with `==`.
- Generate keys and tokens with `RandomNumberGenerator`, never `Random`.

### A03 — Injection
- Rule 5 above. Razor encodes output by default; never use `MarkupString` with user input.
- Sanitise file names from user input: strip path separators and `..`, and resolve inside the project's data folder only.

### A04 — Insecure design
- Fail secure: invalid security config (for example a malformed API key hash) stops the app from starting.
- Every project runs in the same process. A project must not block threads, use unbounded memory, or start background work without limits.

### A05 — Security misconfiguration
- Error responses are generic. API errors are ProblemDetails without exception details; pages show the `Error` page.
- Security headers come from `SecurityHeadersMiddleware`: a strict CSP, `nosniff`, `no-referrer`, frame blocking, and HSTS.
- The site has **no JavaScript** and no inline styles or scripts. Keep it that way, so the CSP can stay strict.
- Kestrel listens on `127.0.0.1` only, and hides its `Server` header. Request bodies are limited to 1 MB unless an endpoint raises its own limit.

### A06 — Vulnerable and outdated components
- Rule 7 above. Dependabot keeps NuGet packages and GitHub Actions up to date.
- The app is published self-contained, so it only gets runtime security fixes when it is redeployed. Merge Dependabot updates promptly.
- Remove packages that are no longer used.

### A07 — Identification and authentication
- API keys are per project and per client (`Name`), so one client can lose access without affecting the others.
- There are no user accounts, passwords or sessions. Adding any of these needs a design discussion with Roel first.

### A08 — Software and data integrity
- GitHub Actions are pinned to a full commit SHA. The `build` job has no secrets; only the `deploy` job uses the `production` environment.
- The deploy SSH key can only run the deploy script (`command=` plus `restrict` in `authorized_keys`), and CI cannot change that script.
- Validate the shape of untrusted JSON before you use it.

### A09 — Logging and monitoring
- Structured logging only: named placeholders, never string interpolation.
- Log rejected API keys and validation failures, without the key or the input value.

### A10 — Server-side request forgery (SSRF)
- A project that calls an outbound URL based on user input must check it against an allow-list of hosts first.

---

## Privacy (GDPR / Dutch UAVG)

- **Data minimisation.** Store only what a project needs. Any stored personal data needs a documented retention period and a cleanup job.
- **No cookies, tracking or analytics.** The site sets no cookies. Adding analytics or any third-party script needs Roel's OK and a consent mechanism.
- **Personal data on the site.** Only Roel's name, work history, GitHub and LinkedIn. Never his address, phone number, date of birth, e-mail address or references.
- **Test data is fictional.** Use `.test` / `.example` domains and made-up names.
- **Never paste real personal data or secrets into a Claude prompt.**

---

## Self-check

- [ ] New endpoint: protected by default, or `.AllowAnonymous()` on purpose, with a test for the `401`?
- [ ] Every input validated (length, range, allow-list)?
- [ ] No secrets, keys or tokens in the diff? Config holds hashes only?
- [ ] No PII, IP addresses or keys in log statements?
- [ ] Errors return generic ProblemDetails, without stack traces?
- [ ] No new JavaScript, inline style or inline script?
- [ ] No new package or Action without Roel's OK? Lock files updated?
- [ ] Deploy or workflow change reviewed with `/security-review`?
