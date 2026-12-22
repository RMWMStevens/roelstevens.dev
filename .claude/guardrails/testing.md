# Testing

xUnit v3 on Microsoft.Testing.Platform, with `WebApplicationFactory<Program>` for integration tests.

1. **Every endpoint has these tests:** the happy path, each validation failure (`400`) and, when it is protected, the `401` without a key. A new project puts them in `tests/RoelStevens.Web.Tests/Projects/<Name>/`.
2. The site-wide tests already cover every registered project: its page, its OpenAPI document and the endpoint inventory.
3. Every public endpoint is listed in `ApprovedPublicEndpoints` in `SecurityTests.cs`, so making one public shows in the diff. Never remove a security test, or loosen what it asserts, to make a change pass.
4. Never skip or delete a test to get green. A test that passes only sometimes is broken: fix it or delete it.
5. Generate API keys at runtime with `RandomNumberGenerator`; never write a key literal.
6. No network and no external services: replace them with fakes behind their interface. Use `FakeTimeProvider` when time matters.
7. The deploy script, the Apache file and the service file have their own tests in `deploy/tests/`. They need Linux.
