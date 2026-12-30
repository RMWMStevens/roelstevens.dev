# roelstevens.dev

Roel's portfolio site on his own VPS. Its main job is hosting the APIs of small side projects at `https://roelstevens.dev/{slug}/api`. The site itself is plain: Blazor static server-side rendering, one style sheet, and scripts of its own only: `wwwroot/menu.js` on every page (closes the list of the bar, and with Escape the explanation of a word), `wwwroot/nerd.js` on the home page (the nerd version) and `wwwroot/pictures.js` on the app pages and the hardware page (the arrow keys, a swipe and two buttons in the picture popups); no inline JavaScript anywhere.

**Security comes first.** The site is public and runs on a server Roel owns. When security and convenience conflict, security wins, and you ask Roel before you trade any of it away.

This file holds only what is special to this repo. The general way of working comes from Roel's own rules (RS.AI), loaded in every chat on his PC.

## Layout

```
src/RoelStevens.Web/                    host: pages (Components/), API hosting (Hosting/), auth and headers (Security/), site text (Content/Texts.cs, Content/Profile.cs, Content/AppPages.cs, Content/HowIWork.cs, Content/HardwareStory.cs, each in English and Dutch; a text may hold `[label](address)` links and `*emphasis*`)
src/RoelStevens.Projects.Abstractions/  IProjectModule + ProjectInfo: the contract every project implements
src/Projects/RoelStevens.Projects.*/    one class library per project; Hello is the sample
tests/RoelStevens.Web.Tests/            xUnit v3 integration tests (WebApplicationFactory)
deploy/                                 systemd unit, Apache file, deploy script, sudoers rule, DEPLOY.md
docs/decisions/                         why the site is built this way
.claude/                                guardrails, hooks, commands
```

## Commands

```bash
dotnet restore --locked-mode
dotnet format --verify-no-changes
dotnet build -c Release                # warnings are errors
dotnet test -c Release
python .claude/hooks/tests/test_hooks.py
python .github/scripts/tests/test-wiki-from-docs.py
dotnet run --project src/RoelStevens.Web   # http://localhost:5080
```

The SDK version is fixed in `global.json`. CI runs the tests only while the repo is public, so run these before a merge.

## Add a project

`/new-project <Name> <slug> "<description>"` does these steps:

1. `dotnet new classlib -o src/Projects/RoelStevens.Projects.<Name>`, `dotnet sln RoelStevens.slnx add ...`, and a reference from `src/RoelStevens.Web`. Remove `TargetFramework`, `Nullable` and `ImplicitUsings` from the new csproj; the `Directory.Build.props` files set them and add the ASP.NET Core and Abstractions references.
2. Implement `IProjectModule`, with Hello as the example. The slug is lowercase letters, digits and single hyphens, and not reserved (`ai`, `api`, `error`, `ethos`, `hardware`, `health`, `nl`, `not-found`, `openapi`, `principles`).
3. Add one line to `builder.AddProjects(...)` in `Program.cs`.
4. Add tests in `tests/RoelStevens.Web.Tests/Projects/<Name>/`. Every public endpoint must also be added to `ApprovedPublicEndpoints` in `SecurityTests.cs`.

How the host treats each project:
- It maps the project's group at `/{slug}/api`. The group requires an API key for that project (policy `project:{slug}`) and has a rate limit.
- An endpoint is public only when it calls `.AllowAnonymous()`.
- The project's config lives under `Projects:<slug>`, and its data under `~/app/data/<slug>` on the server.
- A project never changes host-wide settings.

## Git and GitHub

- One branch per change (`feature/<short-name>`). Pushing a branch needs no question. Never push to `main` and never force-push.
- A merge to `main` deploys to production once the variable `DEPLOY_ENABLED` is `true`. A published PR may be merged with `gh pr merge`, never with `--admin`, as Roel's rules say.
- Don't comment on or review a PR, make releases, or change secrets, variables or rulesets. Reading them is fine.

## Hard rules

- **Never connect to the VPS or production.** No `ssh`, `scp`, `sftp`, `rsync` or remoting; the hook blocks them. When something must happen on the server, give Roel the exact commands and let Roel run them.
- **No secrets in the repo, and never read secret files.** Production secrets live only in `/etc/roelstevens-dev/app.env` on the VPS and in the GitHub `production` environment.
- **Never weaken a security control to make something work.**
- **Ask before adding a NuGet package, a GitHub Action or any further JavaScript** (every page has `menu.js`, the home page also `nerd.js`, the app pages and the hardware page also `pictures.js`), and before any change to `.github/workflows/`.
- **Never put personal data on the site** beyond Roel's name, photo, work history, education, hobbies without club or place names, home town (Drempt, Gelderland), GitHub, LinkedIn, info@roelstevens.dev, Roel's age in a story, family and a partner without names, and Roel's computers and home servers (never how much the home servers store or how many drives they have). Never a street address, phone number, date of birth, another e-mail address or references.
- For a change to endpoints, auth, `deploy/`, `.github/` or `.claude/`, a fresh subagent also does a security pass on it. Do not run the built-in `/security-review`.

Code, comments, commits, PRs and docs are English. The site text is English and Dutch: a changed text changes in both languages, in `Content/Texts.cs`, in the content records and in `wwwroot/nerd.js`.

## Guardrails

@.claude/guardrails/security.md
@.claude/guardrails/architecture.md
@.claude/guardrails/testing.md

## Hooks (`.claude/settings.json`)

| Hook | Runs before | Blocks |
|---|---|---|
| `check-hardcoded-secrets.py` | Write/Edit | passwords, keys, tokens, private keys and key hashes in files |
| `check-dangerous-commands.py` | Bash/PowerShell | force push, push to main, `--no-verify`, `reset --hard`, `clean -f`, remote access, deleting unpushed branches, and GitHub writes: PR comments, reviews and closing, `--admin` merges, issue create, comment, close and delete, secrets, variables, rulesets, workflow runs, releases, repo changes and writing `gh api` calls |

- The hooks only see the Write and Edit tools and shell commands. **Never route a write or a command around a hook.** When a hook blocks something by mistake, reword it or ask Roel.
- `python .claude/hooks/tests/test_hooks.py` proves each hook still blocks what it should; CI runs it too while the repo is public.
- Permissions in `settings.json` ask before edits to `.github/`, `deploy/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md` and the `Directory.*.props` files: a `CLAUDE.md` or `CLAUDE.local.md` here stops Claude Code from reading this file. They deny force pushes and reading key and env files.
