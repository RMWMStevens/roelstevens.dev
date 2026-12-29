# Delivery and CI

Source: the base of the site; only Roel's decisions are here. Records 1 to 3, 10, 11 and 13 are from a note line, the others from the autopilot questions. CI is GitHub building and testing the code.

## 1. May Claude merge here?

**Decision:** yes, published pull requests, without asking (chosen by Roel, 2026-12-22).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the same rules for every project Claude runs for Roel. **Undo:** easy.

## 2. How does a merge reach the server?

**Decision:** by itself, on a merge to the main branch (chosen by Roel, 2026-12-22).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** Roel's wish. **Undo:** one GitHub setting: a merge deploys only while the variable `DEPLOY_ENABLED` is `true`, as it is since 2026-12-23.

## 3. What if GitHub starts no jobs because of billing?

**Decision:** merge, and ignore those CI errors for now (chosen by Roel, 2026-12-22).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** Roel could not fix the billing at that moment. **Undo:** easy.

Since 2026-12-23 `main` requires the `build` check ([record 13](#13-does-a-pull-request-that-changes-only-docs-run-the-build-check)). A pull request whose jobs don't start can then be merged only by Roel, past that rule as the repo's admin: Claude may not.

## 4. When does the site go live for the first time?

**Decision:** with the new look and the right text (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **With the new look (chosen):** visitors never see the plain version.
- Right after the first pull request: proves the deploy early, shows the plain version.

**Why:** visitors never see the plain version. **Undo:** easy.

## 5. When does CI run?

**Decision:** on the main branch and by hand, with the tests (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **Main and by hand (chosen):** no run on a pull request; the tests run on Roel's PC before a merge.
- As rsipe.com, without tests on main: saves under a minute a merge.
- On every pull request too: a second check, for 1 or 2 billed minutes a push.

**Why:** few minutes, and a public site is tested before it deploys. **Undo:** easy.

**Replaced by** [record 11](#11-which-checks-does-ci-run) (2026-12-22): CI runs the tests only while the repo is public, then also on pull requests.

## 6. How does the .NET SDK stay in step with the package list?

**Decision:** pin one exact SDK, as rsipe.com does, and Dependabot opens a pull request for each new one (chosen by Roel, 2026-12-22; it replaces the choice of 2026-12-07 to leave it unpinned).

**Alternatives**
- **Pin it (chosen):** one more small pull request now and then.
- No pin: each .NET update breaks every pull request.

**Why:** builds do not break by themselves. **Undo:** easy.

## 7. Are package versions fixed?

**Decision:** yes, and a known security leak stops the build (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** easy.

## 8. What can GitHub's key do on the server?

**Decision:** only run the deploy script, which switches back by itself when a release is unhealthy (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** a new key setup.

## 9. Which .NET version does the site use?

**Decision:** version 10, until Roel plans an upgrade (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** an upgrade, planned as its own change.

## 10. Who may see and reuse the code?

**Decision:** the repo goes public, with a copyright notice, no open licence and no outside code merged (Roel, 2026-12-22, from a note line).

**Alternatives**
- **Public, all rights reserved (chosen):** others may view and fork on GitHub, not reuse.
- Public with an open licence (MIT, Apache-2.0 or AGPL-3.0): others may reuse the code.
- Stay private: build minutes cost money.

**Why:** only for the free build minutes. **Undo:** private again is one setting, but copies others made stay.

## 11. Which checks does CI run?

**Decision:** every check and test, on pull requests and the main branch, while the repo is public; when private, no tests and nothing on a pull request (Roel, 2026-12-22, from a note line).

**Alternatives**
- **Full when public, fast when private (chosen):** tests run by themselves only when free; a private repo deploys without CI tests.
- Tests on the main branch also when private: tested before each deploy, for more minutes.

**Why:** build minutes are free in a public repo. **Undo:** easy: change the workflow.

A push to the main branch that changes only `docs/` or Markdown files starts no CI run.

**Replaces** [record 5](#5-when-does-ci-run).

## 12. How is the service file tested?

**Decision:** in CI, on GitHub's own Ubuntu machine, with the real app (recommendation accepted under Roel's auto mode, 2026-12-23).

**Alternatives**
- **In CI (chosen):** each run proves the rights, the limits and the restart, and takes a bit longer.
- Only by hand on the server: no CI time, but the first proof is the go-live itself.

**Why:** a mistake shows before it reaches the server. **Undo:** easy, remove the step.

## 13. Does a pull request that changes only docs run the build check?

**Decision:** yes, while the repo is public every pull request runs the build check, with no path filter on pull requests (Roel, 2026-12-23).

**Alternatives**
- **No path filter on a pull request (chosen):** a docs-only pull request runs the full build job; the minutes are free while the repo is public.
- Keep the path filter: a docs-only pull request gets no check and waits forever, because main requires the build check.
- Drop the filter on pushes too: a docs-only merge then also builds and, once `DEPLOY_ENABLED` is `true`, deploys the site again with nothing new, except a changed `THIRD-PARTY-NOTICES.md`, which the release ships.

**Why:** main requires the `build` check (ruleset 30301318), so a pull request without it cannot merge. **Undo:** easy, restore the filter.
