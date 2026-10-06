using Microsoft.AspNetCore.TestHost;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

public sealed class ErrorHandlingTests
{
    private const string SecretDetail = "connection to db-internal failed at C:\\srv\\app";

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ApiEndpoint_ThatThrows_Returns500ProblemWithoutDetails()
    {
        var failing = new TestProject("failing", api => api
            .MapGet("/boom", string () => throw new InvalidOperationException(SecretDetail))
            .AllowAnonymous());
        await using var app = await ApiTestHost.StartAsync(new Dictionary<string, string?>(), "Production", failing);

        var response = await app.GetTestClient().GetAsync(new Uri("/failing/api/boom", UriKind.Relative), Token);
        var body = await response.Content.ReadAsStringAsync(Token);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain(SecretDetail, body, StringComparison.Ordinal);
        Assert.DoesNotContain(nameof(InvalidOperationException), body, StringComparison.Ordinal);
        Assert.DoesNotContain(" at ", body, StringComparison.Ordinal);
    }
}
