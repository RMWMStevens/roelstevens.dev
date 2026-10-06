# Architecture Guardrails

> **Scope**: the host (`src/RoelStevens.Web`), the contract (`src/RoelStevens.Projects.Abstractions`) and every project under `src/Projects/`.
> **Priority**: Correctness > Maintainability > Performance > Convenience.

## Rules

1. **One project, one class library.** Each side project lives in `src/Projects/RoelStevens.Projects.<Name>` and implements `IProjectModule`. The host registers it with one line in `Program.cs`.
2. **A project stays inside its own boundary.**
   - Routes: only the `RouteGroupBuilder` it gets in `MapEndpoints` (`/{slug}/api`).
   - Config: only the `Projects:<slug>` section it gets in `AddServices`.
   - Data: only `~/app/data/<slug>` on the server.
   - It never changes host-wide settings: JSON options, authentication, authorization defaults, CORS defaults, middleware or Kestrel limits.
3. **Projects do not reference each other.** They share nothing except `RoelStevens.Projects.Abstractions`. If two projects need the same code, discuss it with Roel first.
4. **Thin endpoints.** An endpoint receives the request, validates the input, calls one service, and returns a typed result (`TypedResults`, `Results<…>`). Business logic lives in a service class, not in the lambda.
5. **External systems behind an interface.** HTTP clients, databases and file access are wrapped in a class with an interface, so the logic can be tested without them.
6. **Configuration via the options pattern.** Bind the project's section to an `Options` class in `AddServices`, and inject `IOptions<T>`. Never inject `IConfiguration` into a service.
7. **All I/O is async.** No `.Result`, `.Wait()` or other blocking calls on async code. Pass the `CancellationToken` through.
8. **Endpoint names are global.** Prefix every `WithName(...)` with the project slug: `hello-get-greeting`.
9. **The site has no JavaScript and no interactivity.** Blazor runs as static server-side rendering only. No `@rendermode`, no `blazor.web.js`, no CSS framework.

---

## Error handling

- Endpoints return typed results for expected outcomes: `NotFound`, `ValidationProblem`, `Conflict`.
- Services throw for unexpected failures. The host turns an unhandled exception into a generic `500` ProblemDetails. Never catch an exception just to return `500` yourself.
- Never swallow an exception silently. Either handle it (and log it with enough context to diagnose), or let it propagate.
- Never return exception messages, stack traces or internal paths to the caller.

---

## Destructive operations (delete / overwrite)

Any code path that deletes or overwrites data needs extra care. When a delete is gated by an allow-list ("keep these, delete the rest"), the allow-list must be built fail-safe:

1. **Add to the allow-list first**, before anything in the loop that can throw or `continue`.
2. **Safety abort**: refuse to delete when the allow-list is empty, or much smaller than expected.
3. **Partial iteration**: if reading the source fails halfway, do not run the delete at all.
4. **Test the failure paths**: prove that an item that fails during the loop is not deleted, and that an empty or failed source aborts the delete.

```csharp
foreach (var item in source)
{
    if (item?.Key is { Length: > 0 })
    {
        keepList.Add(item.Key);
    }

    try
    {
        Process(item);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Processing failed for {ItemKey}", item?.Key);
    }
}

if (keepList.Count == 0)
    return;

await DeleteEverythingExceptAsync(keepList, cancellationToken);
```

---

## Dependency injection

- Register a project's services in its `AddServices`. Register host services in `Program.cs` or in a host `…Extensions` class.
- **Scoped** for services that do per-request work, **Singleton** for caches and thread-safe clients, **Transient** only for small stateless classes.
- Use `IHttpClientFactory` (`AddHttpClient<T>`) for outbound HTTP, never `new HttpClient()` per call.

---

## Self-check

- [ ] Project code only uses its own route group, config section and data folder?
- [ ] No reference from one project to another?
- [ ] Endpoint does only: receive, validate, call a service, return a typed result?
- [ ] External systems behind an interface? Options pattern instead of `IConfiguration`?
- [ ] All I/O async, with the `CancellationToken` passed through?
- [ ] Endpoint names prefixed with the slug?
- [ ] Any delete gated by an allow-list: list built first, empty-set abort, failure paths tested?
