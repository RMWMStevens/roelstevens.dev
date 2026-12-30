---
description: Scaffold a new project API under /{slug}/api, following the repo pattern
argument-hint: <Name> <slug> "<one-line description>"
---

# New project: $ARGUMENTS

Create a new side project that is hosted at `https://roelstevens.dev/<slug>/api`. Follow `AGENTS.md` → "Add a project" and every guardrail in `.claude/guardrails/`.

## 0. Check the input

- `<Name>` is PascalCase (`Weather`, `LinkShortener`). The library is `RoelStevens.Projects.<Name>`.
- `<slug>` matches `^[a-z0-9]+(?:-[a-z0-9]+)*$` and is not reserved (`ai`, `api`, `error`, `ethos`, `hardware`, `health`, `nl`, `not-found`, `openapi`, `principles`) or already used in `Program.cs`.
- If any part is missing or unclear, ask Roel one question with concrete options, then stop until he answers.
- Ask what the first endpoint should do if the description does not say. Do not invent features.

## 1. Create the library

```bash
dotnet new classlib -o src/Projects/RoelStevens.Projects.<Name>
dotnet sln RoelStevens.slnx add src/Projects/RoelStevens.Projects.<Name>
dotnet add src/RoelStevens.Web reference src/Projects/RoelStevens.Projects.<Name>
```

- Delete the generated `Class1.cs`.
- Remove `TargetFramework`, `Nullable` and `ImplicitUsings` from the new `.csproj`; `Directory.Build.props` already sets them, and `src/Projects/Directory.Build.props` adds the ASP.NET Core framework reference and the Abstractions reference.

## 2. Implement the project

Use `src/Projects/RoelStevens.Projects.Hello` as the example. One type per file:

- `<Name>Project.cs`: `public sealed class <Name>Project : IProjectModule` with `Info`, `AddServices` and `MapEndpoints`.
- `<Name>Endpoints.cs`: static class with the route handlers. Endpoints are thin: validate, call a service, return `TypedResults`.
- A service class for the logic, behind an interface if it talks to anything outside the process.
- Records for requests and responses.

Rules for every endpoint:
- Protected by default. Call `.AllowAnonymous()` only when Roel says the endpoint is public.
- `WithName("<slug>-<action>")` and `WithSummary("…")`.
- Every input has a length, range or allow-list check; bad input returns `400` ValidationProblem.
- No new NuGet package without asking Roel first.

## 3. Register it

Add one line to `builder.AddProjects(...)` in `src/RoelStevens.Web/Program.cs`:

```csharp
builder.AddProjects(
    new HelloProject(),
    new <Name>Project());
```

## 4. Test it

Add `tests/RoelStevens.Web.Tests/Projects/<Name>/<Name>EndpointsTests.cs` with, per endpoint:
- the happy path;
- each validation failure (`400`);
- `401` without an API key, when the endpoint is protected.

The site-wide tests already check the project page, the OpenAPI document and the endpoint inventory for every registered project.

When Roel approved a public endpoint, add it to `ApprovedPublicEndpoints` in `tests/RoelStevens.Web.Tests/SecurityTests.cs` as `"GET /<slug>/api/<route>"`, using the route exactly as mapped, including its constraints. `PublicEndpoints_AreExactlyTheApprovedList` fails until you do.

## 5. Verify

```bash
dotnet format --verify-no-changes
dotnet build -c Release
dotnet test -c Release
```

All must pass with zero warnings. Report any failure as it is.

## 6. Hand over

Commit on a `feature/<short-name>` branch, push it, open a draft PR and review it, as Roel's rules say. Tell Roel:
- which files you created or changed;
- the URLs: `/<slug>`, `/<slug>/api/...` and `/openapi/<slug>.json`;
- which endpoints are public and which need an API key.
