# Code Standards Guardrails

> **Scope**: all C#, Razor and CSS in this repo.
> **Enforcement**: analyzers and `.editorconfig` (warnings are errors), `dotnet format`, the `check-comment-rules.py` hook, and review.

## Rules (non-negotiable)

1. **One type per file.** The file name matches the type name exactly.
2. **Meaningful names.** No abbreviations, and no `Manager`, `Helper` or `Utils` unless the class really is a utility. Use plain words a teammate would understand. No analogies, metaphors or clever coinages (`flag`, not `stamp`; `sync`, not `reconcile`; `marker`, not `sentinel`).
3. **No magic values.** Give constants and config values a name and keep them in one place.
4. **Explicit over implicit.** Make the intent clear. Avoid clever one-liners that hide what the code does.
5. **Consistent naming.** Follow the suffix conventions below.
6. **No commented-out code.** Delete dead code; git keeps the history. *(Hook-enforced.)*
7. **Comments describe the current state, not changes.** Never write what changed, was added, was removed or was refactored; the diff and the commit message say that. Explain *why*, not *what*: a comment that repeats the next line is noise. This also covers plans that were dropped: never comment on a design you considered and abandoned. Keep comments short and plain (see `writing-style.md`).
   - ✅ `// Falls back to English when the language is unknown.`
   - ❌ `// Added fallback to English` · `// Changed from 60 to 120` · `// Previously used a dictionary` · `// loop over the projects`
   - *(Hook-enforced for change-narration words.)*
8. **No issue or PR references in source.** No `#12`, `issue 12`, `PR 34` or GitHub issue URLs in code or comments; those belong in commits and PRs. Production code never mentions Claude, its plans or local helper scripts. *(Hook-enforced.)*
9. **Synthetic test data only.** Never commit real names, e-mail addresses or identifiers in tests.
10. **Braces on every control-flow body, except a single-exit guard clause.** Wrap the body of `if`, `else`, `for`, `foreach`, `while` and `do` in braces. The one exception: when the body is a single `return`, `break`, `continue` or `throw` **and** the header fits on one line, leave out the braces and put the statement on the next line. Never put it on the same line as the condition.
    - ✅ `if (project is null)` / `    return;`
    - ❌ `if (project is null) return;` · ❌ `if (project is null) { return; }`
11. **Return early, never nest.** Validate and guard at the top of a method, then write the happy path flat. Delete an `else` that follows a `return` or `throw`. Never nest `if` blocks more than two levels deep.
12. **Nullable reference types are on.** Don't silence them with `!` unless you can explain in one short comment why the value can't be null.

---

## Type suffix conventions

| Suffix | Role |
|---|---|
| `Project` | `IProjectModule` implementation, one per project |
| `Endpoints` | static class that maps a project's routes |
| `Options` | configuration binding class |
| `Service` | business logic or a wrapper around one external system |
| `Repository` | data access only |
| `Validator` | input validation |
| `Middleware` | ASP.NET Core middleware |
| `Extensions` | static extension methods |
| `Tests` | test class |

Request and response records are named after what they hold (`Greeting`, `RequestInfo`), without a `Dto` suffix.

---

## Logging

- Structured logging only: named placeholders, never string interpolation (`CA2254`).
- Entity IDs only, never PII or secrets (see `security.md`).
- `LogInformation` for milestones, `LogWarning` for expected edge cases, `LogError` for unexpected failures.

---

## Self-check

- [ ] File name matches type name? One type per file?
- [ ] Async methods end in `Async`?
- [ ] Type suffix says what the type does?
- [ ] No magic values?
- [ ] Log statements use named placeholders and contain no PII?
- [ ] No commented-out code, change-narration or issue/PR references?
- [ ] Braces on every body, except a single-exit guard clause on the next line?
- [ ] Guards at the top, happy path flat, no `else` after `return`/`throw`?
