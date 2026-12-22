using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests.Projects.Hello;

public sealed class HelloEndpointsTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/hello/api/greetings/en", "en", "Hello, world!")]
    [InlineData("/hello/api/greetings/nl?name=Sam", "nl", "Hallo, Sam!")]
    [InlineData("/hello/api/greetings/NL?name=%20Sam%20", "nl", "Hallo, Sam!")]
    [InlineData("/hello/api/greetings/en?name=%20", "en", "Hello, world!")]
    public async Task GetGreeting_KnownLanguage_ReturnsGreeting(string path, string language, string message)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
        Assert.Equal(language, body.GetProperty("language").GetString());
        Assert.Equal(message, body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task GetGreeting_UnknownLanguage_ReturnsProblemNotFound()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/hello/api/greetings/fr", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData(51)]
    [InlineData(500)]
    public async Task GetGreeting_NameTooLong_ReturnsValidationProblem(int length)
    {
        var name = new string('a', length);

        var response = await factory.CreateClient().GetAsync(new Uri($"/hello/api/greetings/en?name={name}", UriKind.Relative), Token);

        await AssertValidationProblemAsync(response);
    }

    [Fact]
    public async Task GetGreeting_NameWithControlCharacter_ReturnsValidationProblem()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/hello/api/greetings/en?name=a%0Ab", UriKind.Relative), Token);

        await AssertValidationProblemAsync(response);
    }

    [Fact]
    public async Task GetGreeting_WithoutApiKey_IsPublic()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/hello/api/greetings/en", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task WhoAmI_WithoutApiKey_Returns401()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/hello/api/whoami", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task AssertValidationProblemAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
        Assert.True(body.GetProperty("errors").TryGetProperty("name", out _));
    }
}
