using RoelStevens.Web.Hosting;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

public sealed class SiteTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private ProjectRegistry Registry => factory.Services.GetRequiredService<ProjectRegistry>();

    // The deploy job reads the commit from the end of this line.
    [Fact]
    public async Task Health_ReturnsHealthyWithVersionAndCommit()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/health", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Matches(@"^Healthy \d+\.\d+\.\d+\+[0-9a-f]{7}$", await response.Content.ReadAsStringAsync(Token));
    }

    [Theory]
    [InlineData("0.1.0+1234567890abcdef", "0.1.0+1234567")]
    [InlineData("0.1.0+123", "0.1.0+123")]
    [InlineData("0.1.0", "0.1.0")]
    [InlineData(null, "unknown")]
    public void HealthResponse_ShortVersion_CutsTheCommit(string? informationalVersion, string expected)
    {
        Assert.Equal(expected, HealthResponse.ShortVersion(informationalVersion));
    }

    [Theory]
    [InlineData("/", HttpStatusCode.OK)]
    [InlineData("/hello", HttpStatusCode.OK)]
    [InlineData("/does-not-exist", HttpStatusCode.NotFound)]
    [InlineData("/a/b/c", HttpStatusCode.NotFound)]
    public async Task Head_OnAPage_AnswersAsGet(string path, HttpStatusCode expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Head, path);

        var response = await factory.CreateClient().SendAsync(request, Token);

        // Kestrel leaves out the body of a HEAD answer; the test server does not.
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    public async Task Post_OnAPage_Returns405(string path)
    {
        using var content = new FormUrlEncodedContent([]);

        var response = await factory.CreateClient().PostAsync(new Uri(path, UriKind.Relative), content, Token);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    // The site has no JavaScript, so Blazor's own script files are not served either.
    [Theory]
    [InlineData("/_framework/blazor.web.js")]
    [InlineData("/_framework/blazor.server.js")]
    public async Task BlazorScript_IsNotServed(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ProjectPage_ForHello_HasNoSourceLink()
    {
        var html = await GetHtmlAsync("/hello");

        Assert.DoesNotContain("<dt>Source</dt>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("github.com/RMWMStevens/roelstevens.dev", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/hello/api/whoami", "200,401,403,429")]
    [InlineData("/hello/api/greetings/{language}", "200,400,404,429")]
    public async Task OpenApiDocument_ListsTheAnswersOfTheHost(string path, string expected)
    {
        var document = await factory.CreateClient().GetFromJsonAsync<JsonElement>(
            new Uri("/openapi/hello.json", UriKind.Relative), Token);

        var responses = document.GetProperty("paths").GetProperty(path).GetProperty("get").GetProperty("responses");

        Assert.Equal(expected, string.Join(',', responses.EnumerateObject().Select(response => response.Name).Order(StringComparer.Ordinal)));
    }

    [Fact]
    public async Task Home_ListsEveryProject()
    {
        var html = await GetHtmlAsync("/");

        Assert.NotEmpty(Registry.Projects);
        foreach (var project in Registry.Projects)
        {
            Assert.Contains(project.Name, html, StringComparison.Ordinal);
            Assert.Contains($"href=\"{project.Slug}\"", html, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    public async Task Pages_ContainNoScripts(string path)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        Assert.DoesNotContain("<script", html, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("/does-not-exist")]
    [InlineData("/a/b/c")]
    [InlineData("/favicon.ico")]
    [InlineData("/openapi")]
    [InlineData("/openapi/")]
    public async Task UnknownPage_ReturnsHtmlNotFound(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Not found", await response.Content.ReadAsStringAsync(Token), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/hello/api/nope")]
    [InlineData("/hello/api/greetings/english")]
    [InlineData("/nope/api")]
    [InlineData("/nope/api/anything")]
    public async Task UnknownApiRoute_ReturnsProblemNotFound(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ProjectPage_ForEveryProject_ShowsTheProject()
    {
        foreach (var project in Registry.Projects)
        {
            var html = await GetHtmlAsync($"/{project.Slug}");

            Assert.Contains(project.Name, html, StringComparison.Ordinal);
            Assert.Contains(project.ApiPath, html, StringComparison.Ordinal);
            Assert.Contains($"/openapi/{project.Slug}.json", html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task OpenApiDocument_ForEveryProject_OnlyDescribesThatProject()
    {
        var client = factory.CreateClient();
        foreach (var project in Registry.Projects)
        {
            var response = await client.GetAsync(new Uri($"/openapi/{project.Slug}.json", UriKind.Relative), Token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var document = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
            Assert.Equal(project.Name, document.GetProperty("info").GetProperty("title").GetString());

            var paths = document.GetProperty("paths").EnumerateObject().Select(path => path.Name).ToList();
            Assert.All(paths, path => Assert.StartsWith(project.ApiPath + "/", path + "/", StringComparison.Ordinal));
        }
    }

    [Fact]
    public async Task ProjectPage_ForHello_ListsEndpointsWithAccess()
    {
        var html = await GetHtmlAsync("/hello");

        Assert.Contains("/hello/api/greetings/{language}", html, StringComparison.Ordinal);
        Assert.Contains("/hello/api/whoami", html, StringComparison.Ordinal);
        Assert.Contains("Public", html, StringComparison.Ordinal);
        Assert.Contains("API key", html, StringComparison.Ordinal);
    }

    private async Task<string> GetHtmlAsync(string path, bool allowNotFound = false)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);
        if (!allowNotFound)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        return await response.Content.ReadAsStringAsync(Token);
    }
}
