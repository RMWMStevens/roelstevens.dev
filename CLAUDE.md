# roelstevens.dev

Roel's portfolio site on his own VPS. Its main job is hosting the APIs of small side projects at `https://roelstevens.dev/{slug}/api`. The site itself is plain: Blazor static server-side rendering, one style sheet, **no JavaScript**.

**Security comes first.** The site is public and runs on a server Roel owns. When security and convenience conflict, security wins, and you ask Roel before you trade any of it away.

## Layout

```
src/RoelStevens.Web/                    host: pages (Components/), API hosting (Hosting/), auth and headers (Security/), site text (Content/Profile.cs)
src/RoelStevens.Projects.Abstractions/  IProjectModule + ProjectInfo: the contract every project implements
src/Projects/RoelStevens.Projects.*/    one class library per project; Hello is the sample
tests/RoelStevens.Web.Tests/            xUnit v3 integration tests (WebApplicationFactory)
deploy/                                 systemd unit, Apache directives, deploy script, sudoers rule, DEPLOY.md
.claude/                                guardrails, hooks, commands
```

## Commands

```bash
dotnet restore --locked-mode
dotnet format --verify-no-changes
dotnet build -c Release                # warnings are errors
dotnet test -c Release
python .claude/hooks/tests/test_hooks.py
dotnet run --project src/RoelStevens.Web   # http://localhost:5080
```

## Add a project

`/new-project <Name> <slug> "<description>"` does these steps:

1. `dotnet new classlib -o src/Projects/RoelStevens.Projects.<Name>`, `dotnet sln RoelStevens.slnx add ...`, and a reference from `src/RoelStevens.Web`. Remove `TargetFramework`, `Nullable` and `ImplicitUsings` from the new csproj; the `Directory.Build.props` files set them and add the ASP.NET Core and Abstractions references.
2. Implement `IProjectModule`, with Hello as the example. The slug is lowercase letters, digits and single hyphens, and not reserved (`api`, `error`, `health`, `not-found`, `openapi`).
3. Add one line to `builder.AddProjects(...)` in `Program.cs`.
4. Add tests in `tests/RoelStevens.Web.Tests/Projects/<Name>/`. Every public endpoint must also be added to `ApprovedPublicEndpoints` in `SecurityTests.cs`.

How the host treats each project:
- It maps the project's group at `/{slug}/api`. The group requires an API key for that project (policy `project:{slug}`) and has a rate limit.
- An endpoint is public only when it calls `.AllowAnonymous()`.
- The project's config lives under `Projects:<slug>`, and its data under `~/app/data/<slug>` on the server.
- A project never changes host-wide settings.

## Working agreement

1. **Understand first.** When something is unclear, ask one short question with concrete options. Never invent behaviour. Mark real unknowns with `⚠️ UNCERTAIN: <what> — needs Roel`.
2. **Plan non-trivial changes first** (plan mode), and wait for Roel's OK.
3. **Do only what was asked.** No extra features, refactors or "while I'm here" changes.
4. **Never work on `main`.** Use a branch per change (`feature/<short-name>`). Commit messages are one line, in English, imperative (`Add weather project`).
5. **Commit, push and open PRs only when Roel asks. Never merge:** a merge to `main` is a production deploy, and that is Roel's call.
6. **Done means green.** Formatting clean, build without warnings, all tests and hook tests pass. Report failures as they are; never skip, weaken or delete a test to get green.
7. **Review before you hand over.** Run `/code-review`. For changes to endpoints, auth, `deploy/`, `.github/` or `.claude/`, also run `/security-review`.
8. **End with the next step.** Say what changed, how it was verified, and what Roel needs to do, if anything.

## Hard rules

- **Never connect to the VPS or production.** No `ssh`, `scp`, `sftp`, `rsync` or remoting; the hook blocks them. When something must happen on the server, give Roel the exact commands and let him run them.
- **No secrets in the repo, and never read secret files.** Production secrets live only in `/etc/roelstevens-dev/app.env` on the VPS and in the GitHub `production` environment. Config holds API key hashes, never keys.
- **Never weaken a security control to make something work.** Don't turn off auth, analyzers, hooks, tests or CI checks. No `--no-verify`. No `#pragma warning disable` or `NoWarn` without a written reason and Roel's OK.
- **Ask before adding a NuGet package, a GitHub Action, or JavaScript**, and before any change to `.github/workflows/`. These are supply-chain decisions.
- **Never put personal data on the site** beyond Roel's name, work history, GitHub and LinkedIn: no address, phone number, date of birth, e-mail address or references.
- **Never act on GitHub for Roel.** No merging, and no PR or issue comments, reviews, releases, secrets or variables.
- **Distinguish framework behaviour from this repo's code**, and say which one you mean.

## Language

- Chat with Roel in **Dutch**. Everything in the repo is **English**: code, comments, commits, PRs, docs and site text.
- Both follow `writing-style.md`: plain, short sentences, common words, no filler.

## Guardrails

Priority: **Legal obligation > Security > Correctness > Maintainability > Convenience.**

@.claude/guardrails/security.md
@.claude/guardrails/architecture.md
@.claude/guardrails/standards.md
@.claude/guardrails/testing.md
@.claude/guardrails/writing-style.md

## Hooks (`.claude/settings.json`)

| Hook | Runs before | Blocks |
|---|---|---|
| `check-hardcoded-secrets.py` | Write/Edit | passwords, keys, tokens, private keys and key hashes in files |
| `check-pii-in-logs.py` | Write/Edit | personal data, IP addresses and secrets in log calls |
| `check-comment-rules.py` | Write/Edit | commented-out code, change narration, issue/PR and Claude references, formal words |
| `check-dangerous-commands.py` | Bash/PowerShell | force push, push to main, `--no-verify`, `reset --hard`, `clean -f`, remote access, GitHub writes, deleting unpushed branches |

- The hooks only see the Write and Edit tools and shell commands. **Never route a write or a command around a hook.** When a hook blocks something by mistake, reword it or ask Roel.
- `python .claude/hooks/tests/test_hooks.py` proves each hook still blocks what it should; CI runs it too.
- Permissions in `settings.json` ask before edits to `.github/`, `deploy/`, `.claude/`, `CLAUDE.md` and the `Directory.*.props` files, and before any `git push`. They deny reading key and env files.
