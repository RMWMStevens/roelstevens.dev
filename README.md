# roelstevens.dev

The source code for https://roelstevens.dev/: my small portfolio site, which also hosts the APIs of my side projects, each at `https://roelstevens.dev/{project}/api`. I built it so my work and my projects sit in one place, on a server of my own.

- **.NET 10 / C#**, Blazor static server-side rendering: plain HTML, one style sheet, scripts of its own only: `menu.js` on every page (closes the list of the bar, and with Escape the explanation of a word), the nerd version on the home page (behind a hint you may never notice) and the picture popups on the app pages and the hardware page (arrow keys, a swipe and two buttons), no inline JavaScript.
- Every project is its own class library in `src/Projects/`, registered with one line in `Program.cs`.
- Project APIs need an API key unless an endpoint is public on purpose, because open access is hard to take back once others use it.
- Each project has a page at `/{project}` and an OpenAPI document at `/openapi/{project}.json`.
- Each of my own apps, except RSipe (rsipe.com), has a page at `/{app}` with screenshots and how it works. Its text is in `src/RoelStevens.Web/Content/AppPages.cs`, its pictures in `wwwroot/pictures/{app}/`.
- `/ai` says how I build with AI and `/ethos` what you'll never find in my apps. Their text is in `src/RoelStevens.Web/Content/HowIWork.cs`.
- `/hardware` is about my computers, old to new, with photos. Its text is in `src/RoelStevens.Web/Content/HardwareStory.cs`, its pictures in `wwwroot/pictures/hardware/`.
- A text in `Content/` may hold `[label](address)`, which becomes a link (only `https://` or a page of this site), `*words*`, which is emphasised, and `[term]{explanation}`, a word with a dotted line below it whose explanation pops up on a mouseover, focus or tap (not in a card that is one link).
- The site speaks English and Dutch: `/` is English and `/nl` the same pages in Dutch, with a button in the header to switch. Every text lives in both languages in `src/RoelStevens.Web/Content/` and `wwwroot/nerd.js`, except the API pages, which stay English.

## Run it locally

```bash
dotnet run --project src/RoelStevens.Web
```

Then open http://localhost:5080. Try:

- http://localhost:5080/hello: the sample project's page;
- http://localhost:5080/hello/api/greetings/nl?name=Roel: a public endpoint;
- http://localhost:5080/openapi/hello.json: its OpenAPI document.

`/hello/api/whoami` needs an API key. To try it locally, create a key and hash (see [deploy/DEPLOY.md](deploy/DEPLOY.md), step 8) and start the app with:

```bash
ApiKeys__0__Project=hello ApiKeys__0__Name=local ApiKeys__0__Sha256=<hash> dotnet run --project src/RoelStevens.Web
curl -H "X-Api-Key: <key>" http://localhost:5080/hello/api/whoami
```

## Build and test

```bash
dotnet restore --locked-mode
dotnet format --verify-no-changes
dotnet build -c Release
dotnet test -c Release
python .claude/hooks/tests/test_hooks.py
python .github/scripts/tests/test-wiki-from-docs.py
```

The SDK version is fixed in `global.json`, so builds don't break by themselves. CI runs on a push to `main` and by hand, and while the repo is public also on pull requests into `main`. A push that changes only `docs/` or Markdown files starts no CI run. A pull request has no such filter, because `main` requires the `build` check. The tests run only while the repo is public, so run these before you merge. The deploy script, the Apache file and the service file have their own tests in `deploy/tests/`, which need Linux; the Apache and service ones run only in GitHub Actions.

## Wiki

The GitHub wiki is made from `README.md` and `docs/`, on each push to `main` that changes them. A hand edit in the wiki is overwritten on the next run, so make your edit in the repo: it wins every argument. Start the run by hand with `gh workflow run wiki.yml`.

## Add a project

See [CLAUDE.md](CLAUDE.md#add-a-project), or run `/new-project` in Claude Code.

A project with a public endpoint also sets `Example` in its `ProjectInfo`: one request and its answer, shown on the project's page. A project without a public endpoint sets none. The tests send each example and compare the answer, so the page can't show what the API doesn't do.

## Layout

```
src/RoelStevens.Web/                    the site: pages, API hosting, security
src/RoelStevens.Projects.Abstractions/  IProjectModule, the contract every project implements
src/Projects/                           one class library per project
tests/RoelStevens.Web.Tests/            integration tests
deploy/                                 systemd unit, Apache config, deploy script, DEPLOY.md
docs/decisions/                         why the site is built this way
.claude/                                Claude Code guardrails, hooks and commands
```

## Deploy

A merge to `main` deploys to the VPS, while the repo variable `DEPLOY_ENABLED` is `true`. The server is set up. See [deploy/DEPLOY.md](deploy/DEPLOY.md) for how.

## Licence

All rights reserved: see [`LICENSE`](LICENSE). Code from others is not merged.
