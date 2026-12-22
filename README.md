# roelstevens.dev

The source code for https://roelstevens.dev/: a small portfolio site that also hosts the APIs of my side projects, each at `https://roelstevens.dev/{project}/api`.

- **.NET 10 / C#**, Blazor static server-side rendering: plain HTML, one style sheet, no JavaScript.
- Every project is its own class library in `src/Projects/`, registered with one line in `Program.cs`.
- Project APIs need an API key unless an endpoint is public on purpose.
- Each project has a page at `/{project}` and an OpenAPI document at `/openapi/{project}.json`.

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
```

The SDK version is fixed in `global.json`. CI follows the repo's visibility. Public: every check and test runs on each pull request into `main` and each push to `main`. Private: a pull request runs nothing, and a push to `main` or a run by hand checks the scripts and the formatting and builds, without tests: run these before you merge. The deploy script and the Apache file have their own tests in `deploy/tests/`, which need Linux.

## Add a project

See [CLAUDE.md](CLAUDE.md#add-a-project), or run `/new-project` in Claude Code.

A project with a public endpoint also sets `Example` in its `ProjectInfo`: one request and its answer, shown on the project's page. A project without a public endpoint sets none. The tests send each example and compare the answer.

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

A merge to `main` deploys to the VPS. That stays off until the server is set up; see [deploy/DEPLOY.md](deploy/DEPLOY.md).

## Licence

All rights reserved: see [`LICENSE`](LICENSE). Code from others is not merged.
