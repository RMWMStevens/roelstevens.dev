using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Testing;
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
        await using var app = await ApiTestHost.StartAsync(new Dictionary<string, string?>(), failing);

        var response = await app.GetTestClient().GetAsync(new Uri("/failing/api/boom", UriKind.Relative), Token);
        var body = await response.Content.ReadAsStringAsync(Token);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain(SecretDetail, body, StringComparison.Ordinal);
        Assert.DoesNotContain(nameof(InvalidOperationException), body, StringComparison.Ordinal);
        Assert.DoesNotContain(" at ", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Page_ThatThrows_ShowsErrorPageWithoutDetails()
    {
        await using var factory = new SiteFactory();
        await using var broken = factory.WithWebHostBuilder(builder => builder
            .UseEnvironment("Production")
            .ConfigureTestServices(services => services.AddSingleton<IApiDescriptionGroupCollectionProvider, ThrowingApiDescriptions>()));
        var client = broken.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("http://127.0.0.1") });

        var response = await client.GetAsync(new Uri("/hello", UriKind.Relative), Token);
        var body = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Token));

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Something went wrong", body, StringComparison.Ordinal);
        Assert.Contains("The page couldn't be shown. That's on me, not on you. Please try again later.", body, StringComparison.Ordinal);
        Assert.Contains("<footer class=\"end\">", body, StringComparison.Ordinal);
        Assert.DoesNotContain(SecretDetail, body, StringComparison.Ordinal);
        Assert.DoesNotContain(nameof(InvalidOperationException), body, StringComparison.Ordinal);
    }

    // An error under /nl answers the Dutch error page, in the language of the address. The Dutch
    // page skips the API part up front, so the throw comes from a service the page injects.
    [Fact]
    public async Task DutchPage_ThatThrows_ShowsTheDutchErrorPage()
    {
        await using var factory = new SiteFactory();
        await using var broken = factory.WithWebHostBuilder(builder => builder
            .UseEnvironment("Production")
            .ConfigureTestServices(services => services.AddSingleton<IApiDescriptionGroupCollectionProvider>(
                _ => throw new InvalidOperationException(SecretDetail))));
        var client = broken.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("http://127.0.0.1") });

        var response = await client.GetAsync(new Uri("/nl/hello", UriKind.Relative), Token);
        var body = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Token));

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<html lang=\"nl\">", body, StringComparison.Ordinal);
        Assert.Contains("Er ging iets mis", body, StringComparison.Ordinal);
        Assert.Contains("De pagina kon niet worden getoond. Dat ligt aan mij, niet aan jou. Probeer het later nog eens.", body, StringComparison.Ordinal);
        Assert.Contains("Request-ID", body, StringComparison.Ordinal);
        Assert.DoesNotContain(SecretDetail, body, StringComparison.Ordinal);
    }

    // The project page asks this service for its endpoint list.
    private sealed class ThrowingApiDescriptions : IApiDescriptionGroupCollectionProvider
    {
        public ApiDescriptionGroupCollection ApiDescriptionGroups => throw new InvalidOperationException(SecretDetail);
    }
}
