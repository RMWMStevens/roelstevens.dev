using Microsoft.AspNetCore.Mvc.Testing;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

// The pages that moved: the old address sends the browser to the new one.
public sealed class MovedPagesTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/principles", "/ethos")]
    [InlineData("/PRINCIPLES", "/ethos")]
    [InlineData("/principles/", "/ethos")]
    [InlineData("/nl/principes", "/nl/ethos")]
    [InlineData("/NL/Principes/", "/nl/ethos")]
    [InlineData("/hardware/history", "/hardware")]
    [InlineData("/Hardware/History/", "/hardware")]
    [InlineData("/hardware/efficiency", "/hardware")]
    [InlineData("/nl/hardware/geschiedenis", "/nl/hardware")]
    [InlineData("/nl/hardware/efficientie", "/nl/hardware")]
    [InlineData("/principles?utm_source=cv", "/ethos?utm_source=cv")]
    public async Task OldAddress_RedirectsForGood(string path, string target)
    {
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Head })
        {
            using var request = new HttpRequestMessage(method, path);

            var response = await Client().SendAsync(request, Token);

            Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
            Assert.Equal(target, response.Headers.Location?.OriginalString);
            Assert.Contains("frame-ancestors 'none'", response.Headers.GetValues("Content-Security-Policy").Single(), StringComparison.Ordinal);
        }
    }

    // Only the old addresses themselves move: nothing below or beside them, and no API path.
    [Theory]
    [InlineData("/principles//", HttpStatusCode.NotFound)]
    [InlineData("/principles/api", HttpStatusCode.NotFound)]
    [InlineData("/principles/x", HttpStatusCode.NotFound)]
    [InlineData("/nl/principles", HttpStatusCode.NotFound)]
    [InlineData("/principes", HttpStatusCode.NotFound)]
    [InlineData("/hardware/history/api", HttpStatusCode.NotFound)]
    [InlineData("/hardware/api/history", HttpStatusCode.NotFound)]
    [InlineData("/nl/hardware/history", HttpStatusCode.NotFound)]
    [InlineData("/hello/api/greetings/en", HttpStatusCode.OK)]
    public async Task OtherAddress_IsNotRedirected(string path, HttpStatusCode expected)
    {
        var response = await Client().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(expected, response.StatusCode);
    }

    // Another method than reading gets what an unknown address gets.
    [Theory]
    [InlineData("/principles")]
    [InlineData("/hardware/history")]
    public async Task Post_OnAnOldAddress_IsNotRedirected(string path)
    {
        using var content = new FormUrlEncodedContent([]);

        var response = await Client().PostAsync(new Uri(path, UriKind.Relative), content, Token);

        Assert.Null(response.Headers.Location);
        Assert.False(response.IsSuccessStatusCode);
    }

    private HttpClient Client() => factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
}
