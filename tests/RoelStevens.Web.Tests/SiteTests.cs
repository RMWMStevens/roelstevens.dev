using RoelStevens.Web.Hosting;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

public sealed class SiteTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private ProjectRegistry Registry => factory.Services.GetRequiredService<ProjectRegistry>();

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/health", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync(Token));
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
