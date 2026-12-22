using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.TestHost;
using RoelStevens.Web.Content;
using RoelStevens.Web.Hosting;
using RoelStevens.Web.Tests.Support;
using HelloProject = RoelStevens.Projects.Hello.HelloProject;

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

    // The APIs are only for when they are needed, so the home page does not show them.
    [Fact]
    public async Task Home_ShowsNoHostedProject()
    {
        var html = await GetHtmlAsync("/");

        Assert.NotEmpty(Registry.Projects);
        foreach (var project in Registry.Projects)
        {
            Assert.DoesNotContain(project.Name, html, StringComparison.Ordinal);
            Assert.DoesNotContain(project.ApiPath, html, StringComparison.Ordinal);
            Assert.DoesNotContain($"href=\"{project.Slug}\"", html, StringComparison.Ordinal);
            Assert.DoesNotContain($"href=\"/{project.Slug}\"", html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task Home_CardsAndRows_HaveAnArrowExactlyWhenTheyAreLinks()
    {
        var html = await GetHtmlAsync("/");

        var cards = Regex.Matches(html, """<(?<tag>a|div) class="(?:app|row)"[^>]*>.*?</\k<tag>>""", RegexOptions.Singleline);

        Assert.Equal(Profile.Apps.Count + Profile.SelectedWork.Count, cards.Count);
        Assert.All(cards, card => Assert.Equal(
            card.Groups["tag"].Value == "a",
            card.Value.Contains("class=\"icon arrow\"", StringComparison.Ordinal)));
        Assert.Contains(cards, card => card.Value.Contains("href=\"https://rsipe.com/\"", StringComparison.Ordinal));
        Assert.Contains(cards, card => card.Groups["tag"].Value == "div" && card.Value.Contains("RSVP", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    public async Task Pages_ContainNoScriptsOrInlineStyles(string path)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        Assert.DoesNotContain("<script", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<style", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(" style=", html, StringComparison.OrdinalIgnoreCase);
    }

    // Every address of a file on a page starts at the root, so it also works on /a/b/c.
    [Theory]
    [InlineData("/", "text/css,image/svg+xml")]
    [InlineData("/a/b/c", "text/css,image/svg+xml")]
    public async Task Pages_LinkOnlyFilesThatAreServed(string path, string expectedTypes)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);
        var client = factory.CreateClient();

        var files = Regex.Matches(html, "(?:src|href)=\"(?<file>[^\"]+\\.(?:css|svg))\"")
            .Select(match => match.Groups["file"].Value)
            .Distinct()
            .ToList();

        Assert.All(files, file => Assert.StartsWith("/", file, StringComparison.Ordinal));
        var types = new List<string?>();
        foreach (var file in files)
        {
            var response = await client.GetAsync(new Uri(file, UriKind.Relative), Token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            types.Add(response.Content.Headers.ContentType?.MediaType);
        }

        Assert.Equal(expectedTypes.Split(',').Order(StringComparer.Ordinal), types.Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Font_OfTheStyleSheet_IsServed()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/chakra-petch-600.woff2", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("font/woff2", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Example_OfEveryProject_AnswersAsShown()
    {
        var client = factory.CreateClient();
        var examples = Registry.Projects.Where(project => project.Example is not null).ToList();
        Assert.NotEmpty(examples);

        foreach (var project in examples)
        {
            var response = await client.GetAsync(new Uri(project.ApiPath + project.Example!.Path, UriKind.Relative), Token);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var actual = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
            var shown = JsonSerializer.Deserialize<JsonElement>(project.Example.Response);
            Assert.True(JsonElement.DeepEquals(shown, actual), $"Example of '{project.Slug}' answers {actual}");

            var page = WebUtility.HtmlDecode(await GetHtmlAsync($"/{project.Slug}"));
            Assert.Contains($"{project.ApiPath}{project.Example.Path}\"", page, StringComparison.Ordinal);
            Assert.Contains(project.Example.Response, page, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Example_IsSetForExactlyTheProjectsWithAPublicEndpoint()
    {
        using var client = factory.CreateClient();
        var publicRoutes = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(endpoint => endpoint.RoutePattern.RawText ?? string.Empty)
            .ToList();

        Assert.All(Registry.Projects, project => Assert.True(
            publicRoutes.Any(route => route.StartsWith(project.ApiPath + "/", StringComparison.Ordinal)) == project.Example is not null,
            $"Project '{project.Slug}' needs ProjectInfo.Example exactly when it has a public endpoint."));
    }

    [Fact]
    public async Task ProjectPage_WithoutExample_HasNoTryIt()
    {
        var quiet = new TestProject("quiet", api => api.MapGet("/ping", () => "pong"));
        await using var withQuiet = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddSingleton(new ProjectRegistry([new HelloProject(), quiet]))));

        var response = await withQuiet.CreateClient().GetAsync(new Uri("/quiet", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain("Try it", await response.Content.ReadAsStringAsync(Token), StringComparison.Ordinal);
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
