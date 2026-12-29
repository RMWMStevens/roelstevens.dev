# Architecture

> Scope: the host (`src/RoelStevens.Web`), the contract (`src/RoelStevens.Projects.Abstractions`) and every project under `src/Projects/`.

## Rules

1. **One project, one class library.** A side project lives in `src/Projects/RoelStevens.Projects.<Name>` and implements `IProjectModule`. The host registers it with one line in `Program.cs`.
2. **A project stays inside its own boundary.**
   - Routes: only the `RouteGroupBuilder` it gets in `MapEndpoints` (`/{slug}/api`).
   - Config: only the `Projects:<slug>` section it gets in `AddServices`.
   - Data: only `~/app/data/<slug>` on the server.
   - It never changes host-wide settings: JSON options, authentication, authorization defaults, CORS defaults, middleware or Kestrel limits.
3. **Projects do not reference each other.** They share only `RoelStevens.Projects.Abstractions`. If two projects need the same code, ask Roel first.
4. **Thin endpoints.** An endpoint receives the request, checks the input, calls one service and returns a typed result (`TypedResults`, `Results<…>`), such as `NotFound` or `ValidationProblem` for an expected outcome. The host turns an unhandled exception into a generic `500`.
5. **External systems behind an interface:** HTTP clients, databases and file access.
6. **Options pattern.** Bind the project's section to an `Options` class in `AddServices` and inject `IOptions<T>`, never `IConfiguration`.
7. All I/O is async, with the `CancellationToken` passed through. Outbound HTTP uses `IHttpClientFactory` (`AddHttpClient<T>`).
8. **Endpoint names are global.** Start every `WithName(...)` with the slug: `hello-get-greeting`.
9. **No JavaScript and no interactivity beyond the site's own small scripts.** Blazor runs as static server-side rendering only: no `@rendermode`, no `blazor.web.js`, no CSS framework. Every page loads one static script of its own (`wwwroot/menu.js`, which closes the list of the bar when a link is followed or the page is left, and with Escape the explanation of a word), the home page also `wwwroot/nerd.js` and the app pages and the hardware page also `wwwroot/pictures.js`; no inline scripts.

## Names

- `<Name>Project` is the `IProjectModule` implementation, `<Name>Endpoints` the static class that maps its routes, and `…Middleware` an ASP.NET Core middleware.
- Request and response records are named after what they hold (`Greeting`, `RequestInfo`), without a `Dto` suffix.
- Async methods end in `Async`.
