# Testing Guardrails

> **Standard**: test pyramid, FIRST (Fast, Isolated, Repeatable, Self-validating, Timely).
> **Enforcement**: CI (build and tests must pass before merge) and review.
> **Framework**: xUnit v3 on Microsoft.Testing.Platform, with `WebApplicationFactory<Program>` for integration tests.

## Critical rules (non-negotiable)

1. **Every behaviour you add has a test.** If it's not tested, it's not done.
2. **Every endpoint has these tests:** the happy path, each validation failure (`400`), and, when it is protected, the `401` without a key.
3. **Tests are independent.** No shared mutable state; each test arranges its own data.
4. **No real PII or real secrets in tests.** Synthetic values only (`test@example.test`). Generate API keys at runtime with `RandomNumberGenerator`; never write a key literal.
5. **The build is clean and every test passes** before work is called done. Report a failing test; never skip or delete it to get green.
6. **Test behaviour, not implementation.** Assert what the caller sees (status code, content type, body), not that a method was called.
7. **No flaky tests.** A test that passes only sometimes is not a passing test. Fix it or delete it.
8. **No network or external services.** Replace external systems with fakes behind their interface.

---

## What to fake and what not to

- **Fake:** interfaces for external systems (HTTP APIs, databases, file storage).
- **Do not fake:**
  - `ILogger<T>`: use `NullLogger<T>.Instance`, unless the test asserts on a log message.
  - `TimeProvider`: use `FakeTimeProvider` when time matters, never `DateTime.Now`.
  - Pure functions, records and serializers: use the real ones.

---

## Test naming

Minimum `{MethodOrRoute}_{ExpectedOutcome}`. Adding a condition (`{MethodOrRoute}_{Condition}_{ExpectedOutcome}`) is encouraged; it says which branch the test covers.

- ✅ `WhoAmI_WithoutApiKey_Returns401`
- ✅ `GetGreeting_UnknownLanguage_ReturnsNotFoundProblem`

---

## Integration tests for projects

The site-wide tests already cover every registered project automatically: the project page, the OpenAPI document, and the endpoint inventory. A new project adds its own endpoint tests in `tests/RoelStevens.Web.Tests/Projects/<Name>/`.

Every public endpoint is listed in `ApprovedPublicEndpoints` in `SecurityTests.cs`. Making an endpoint public means adding it to that list, so the decision shows up in the diff. Never remove a security test, or loosen what it asserts, to make a change pass.

---

## Build gate

```bash
dotnet restore --locked-mode
dotnet format --verify-no-changes
dotnet build --no-restore -c Release   # warnings are errors (Directory.Build.props)
dotnet test --no-build -c Release
python .claude/hooks/tests/test_hooks.py
```

---

## Self-check

- [ ] Happy path, validation failures and `401` covered for every new endpoint?
- [ ] Tests independent, with no shared mutable state?
- [ ] Test data fictional, and keys generated at runtime?
- [ ] `NullLogger<T>` instead of a mocked logger?
- [ ] No network access?
- [ ] Build clean and every test green?
