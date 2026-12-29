using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Endpoints;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.StaticAssets;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Options;
using RoelStevens.Web.Hosting;
using RoelStevens.Web.Security;
using RoelStevens.Web.Tests.Support;
using HelloProject = RoelStevens.Projects.Hello.HelloProject;

namespace RoelStevens.Web.Tests;

public sealed class SecurityTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private const string WhoAmIPath = "/hello/api/whoami";

    /// <summary>
    /// Every public project endpoint, as "METHOD route". Adding a public endpoint means adding
    /// it here on purpose.
    /// </summary>
    private static readonly string[] ApprovedPublicEndpoints =
    [
        "GET /hello/api/greetings/{language:alpha:length(2)}",
    ];

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ProtectedEndpoint_WithoutKey_Returns401Problem()
    {
        var response = await factory.CreateClient().GetAsync(new Uri(WhoAmIPath, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(ApiKeyDefaults.HeaderName, response.Headers.WwwAuthenticate.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithWrongKey_Returns401()
    {
        var response = await SendAsync(WhoAmIPath, TestKeys.NewKey());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithTwoKeyHeaders_Returns401()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, WhoAmIPath);
        request.Headers.Add(ApiKeyDefaults.HeaderName, [factory.HelloKey, factory.HelloKey]);

        var response = await factory.CreateClient().SendAsync(request, Token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(ApiKeyDefaults.HeaderName)]
    [InlineData("api-key")]
    public async Task ProtectedEndpoint_WithKeyInQueryString_Returns401(string parameter)
    {
        var response = await factory.CreateClient().GetAsync(
            new Uri($"{WhoAmIPath}?{parameter}={Uri.EscapeDataString(factory.HelloKey)}", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // In production Apache is the only proxy, and it calls the app through a socket file, so the
    // connection has no address (null here).
    [Theory]
    [InlineData(null, "198.51.100.7")]
    [InlineData("127.0.0.1", "198.51.100.7")]
    [InlineData("203.0.113.5", "203.0.113.5")]
    public async Task ForwardedFor_IsTakenFromTheLocalProxyOnly(string? remoteAddress, string expected)
    {
        var context = await factory.Server.SendAsync(
            context =>
            {
                context.Request.Path = WhoAmIPath;
                context.Request.Headers[ApiKeyDefaults.HeaderName] = factory.HelloKey;
                context.Request.Headers["X-Forwarded-For"] = "198.51.100.7";
                context.Connection.RemoteIpAddress = remoteAddress is null ? null : IPAddress.Parse(remoteAddress);
            },
            Token);

        var body = await JsonSerializer.DeserializeAsync<JsonElement>(context.Response.Body, cancellationToken: Token);
        Assert.Equal(expected, body.GetProperty("clientIp").GetString());
    }

    [Fact]
    public async Task ProtectedEndpoint_WithValidKey_Returns200()
    {
        var response = await SendAsync(WhoAmIPath, factory.HelloKey);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
        Assert.Equal(SiteFactory.HelloKeyName, body.GetProperty("keyName").GetString());
    }

    [Fact]
    public async Task ProtectedEndpoint_WithKeyForOtherProject_Returns403()
    {
        var otherKey = TestKeys.NewKey();
        var settings = new Dictionary<string, string?>
        {
            ["ApiKeys:0:Project"] = "other",
            ["ApiKeys:0:Name"] = "other-client",
            ["ApiKeys:0:Sha256"] = TestKeys.HashOf(otherKey),
        };
        var other = new TestProject("other", api => api.MapGet("/ping", () => "pong"));
        await using var app = await ApiTestHost.StartAsync(settings, new HelloProject(), other);
        var client = app.GetTestClient();

        using var helloRequest = new HttpRequestMessage(HttpMethod.Get, WhoAmIPath);
        helloRequest.Headers.Add(ApiKeyDefaults.HeaderName, otherKey);
        var helloResponse = await client.SendAsync(helloRequest, Token);

        using var otherRequest = new HttpRequestMessage(HttpMethod.Get, "/other/api/ping");
        otherRequest.Headers.Add(ApiKeyDefaults.HeaderName, otherKey);
        var otherResponse = await client.SendAsync(otherRequest, Token);

        Assert.Equal(HttpStatusCode.Forbidden, helloResponse.StatusCode);
        Assert.Equal("application/problem+json", helloResponse.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, otherResponse.StatusCode);
    }

    [Theory]
    [InlineData("/", false)]
    [InlineData("/hello", false)]
    [InlineData("/does-not-exist", false)]
    [InlineData("/hello/api/greetings/en", true)]
    [InlineData("/hello/api/nope", true)]
    [InlineData(WhoAmIPath, true)]
    [InlineData("/openapi/hello.json", true)]
    [InlineData("/rsvp", false)]
    [InlineData("/RSVP", false)]
    [InlineData("/rsvp/", false)]
    [InlineData("/rsvp/extra", false)]
    [InlineData("/rsvp/api/ping", true)]
    [InlineData("/not-found", false)]
    [InlineData("/Error", false)]
    [InlineData("/networth", false)]
    [InlineData("/windowsinstallautomation", false)]
    [InlineData("/tnhealthportal", false)]
    [InlineData("/screendimmer", false)]
    [InlineData("/musikeys", false)]
    [InlineData("/undimoled", false)]
    [InlineData("/ai", false)]
    [InlineData("/ethos", false)]
    [InlineData("/nl", false)]
    [InlineData("/nl/ai", false)]
    [InlineData("/nl/ethos", false)]
    [InlineData("/hardware", false)]
    [InlineData("/nl/hardware", false)]
    [InlineData("/nl/rsvp", false)]
    [InlineData("/nl/networth", false)]
    [InlineData("/nl/musikeys", false)]
    [InlineData("/nl/undimoled", false)]
    [InlineData("/nl/gone", false)]
    [InlineData("/nl/api", false)]
    [InlineData("/nl/hello/api", false)]
    public async Task Response_HasSecurityHeaders(string path, bool isApi)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        var policy = Assert.Single(response.Headers.GetValues("Content-Security-Policy"));
        // Every page runs a script of the site's own (menu.js), so every page allows scripts from
        // the site itself; inline scripts and scripts from elsewhere stay blocked. JSON allows nothing.
        // The values are literal here on purpose, as the oracle: reusing the middleware's constants
        // would let a changed policy pass unnoticed.
        var expected = isApi
            ? "default-src 'none'; frame-ancestors 'none'"
            : "script-src 'self'; default-src 'none'; style-src 'self'; img-src 'self'; font-src 'self'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
        Assert.Equal(expected, policy);
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("DENY", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
        Assert.Equal("no-referrer", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
        Assert.Equal("accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()",
            Assert.Single(response.Headers.GetValues("Permissions-Policy")));
        Assert.False(response.Headers.Contains("Strict-Transport-Security"));
    }

    [Fact]
    public async Task HttpsResponse_HasStrictTransportSecurity()
    {
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        var response = await client.GetAsync(new Uri("/", UriKind.Relative), Token);

        Assert.Equal("max-age=31536000", Assert.Single(response.Headers.GetValues("Strict-Transport-Security")));
    }

    // In production Apache calls the app over http through the socket file and sends
    // X-Forwarded-Proto.
    [Theory]
    [InlineData(null, true)]
    [InlineData("127.0.0.1", true)]
    [InlineData("203.0.113.5", false)]
    public async Task ForwardedHttps_HasStrictTransportSecurityOnlyFromTheLocalProxy(string? remoteAddress, bool expected)
    {
        var context = await factory.Server.SendAsync(
            context =>
            {
                context.Request.Path = "/";
                context.Request.Headers["X-Forwarded-Proto"] = "https";
                context.Connection.RemoteIpAddress = remoteAddress is null ? null : IPAddress.Parse(remoteAddress);
            },
            Token);

        Assert.Equal(expected, context.Response.Headers.ContainsKey("Strict-Transport-Security"));
    }

    [Fact]
    public async Task ApiEndpoint_OverRateLimit_Returns429Problem()
    {
        await using var limited = factory.WithWebHostBuilder(builder => builder.UseSetting("RateLimiting:PermitsPerMinute", "2"));
        var client = limited.CreateClient();

        HttpResponseMessage? last = null;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            last = await client.GetAsync(new Uri("/hello/api/greetings/en", UriKind.Relative), Token);
        }

        Assert.NotNull(last);
        Assert.Equal(HttpStatusCode.TooManyRequests, last.StatusCode);
        Assert.Equal("application/problem+json", last.Content.Headers.ContentType?.MediaType);
        Assert.True(last.Headers.Contains("Retry-After"));
    }

    [Theory]
    [InlineData("roelstevens.dev", HttpStatusCode.OK)]
    [InlineData("www.roelstevens.dev", HttpStatusCode.OK)]
    [InlineData("127.0.0.1", HttpStatusCode.OK)]
    [InlineData("evil.example", HttpStatusCode.BadRequest)]
    [InlineData("localhost", HttpStatusCode.BadRequest)]
    public async Task Production_OnlyAcceptsKnownHosts(string host, HttpStatusCode expected)
    {
        await using var production = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Host = host;

        var response = await production.CreateClient().SendAsync(request, Token);

        Assert.Equal(expected, response.StatusCode);
    }

    [Theory]
    [InlineData("ApiKeys:0:Sha256", "not-a-hash")]
    [InlineData("ApiKeys:0:Project", "no-such-project")]
    [InlineData("ApiKeys:0:Project", "Hello")]
    [InlineData("ApiKeys:0:Name", "Not A Valid Name")]
    public async Task InvalidApiKeyConfig_StopsStartup(string key, string value)
    {
        var settings = new Dictionary<string, string?>
        {
            ["ApiKeys:0:Project"] = "hello",
            ["ApiKeys:0:Name"] = "test-client",
            ["ApiKeys:0:Sha256"] = TestKeys.HashOf(TestKeys.NewKey()),
            [key] = value,
        };

        var exception = await Assert.ThrowsAnyAsync<Exception>(() => ApiTestHost.StartAsync(settings, new HelloProject()));

        Assert.IsType<OptionsValidationException>(exception.GetBaseException(), exactMatch: false);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("many")]
    public async Task InvalidRateLimit_StopsStartup(string value)
    {
        var settings = new Dictionary<string, string?> { ["RateLimiting:PermitsPerMinute"] = value };

        var exception = await Assert.ThrowsAnyAsync<Exception>(() => ApiTestHost.StartAsync(settings, new HelloProject()));

        Assert.Contains("PermitsPerMinute", exception.ToString(), StringComparison.Ordinal);
    }

    // Pages and static files are public. Everything else must be a project endpoint behind its
    // key policy, or one of the host's own two endpoints.
    [Fact]
    public void Endpoints_OutsideProjectGroups_AreOnlyPagesFilesHealthAndOpenApi()
    {
        var registry = factory.Services.GetRequiredService<ProjectRegistry>();
        var endpoints = RouteEndpoints()
            .Where(endpoint => endpoint.Metadata.GetMetadata<ComponentTypeMetadata>() is null
                && endpoint.Metadata.GetMetadata<StaticAssetDescriptor>() is null)
            .ToList();
        Assert.NotEmpty(endpoints);

        foreach (var endpoint in endpoints)
        {
            var pattern = endpoint.RoutePattern.RawText ?? string.Empty;
            // The last two are the framework's own. Blazor adds the redirect, which only follows
            // addresses the app encrypted itself. The catch-all is there when the app runs from
            // a build folder, for static files that changed after the build.
            if (pattern is "/openapi/{documentName}.json" or "/health" or "/_framework/opaque-redirect" or "{**path:file}")
                continue;

            var project = registry.Projects.SingleOrDefault(project =>
                pattern == project.ApiPath || pattern.StartsWith(project.ApiPath + "/", StringComparison.Ordinal));
            Assert.True(project is not null, $"Endpoint '{pattern}' is not inside a project group.");

            var policies = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(data => data.Policy);
            Assert.Contains(ApiKeyDefaults.PolicyFor(project.Slug), policies);
        }
    }

    [Fact]
    public void PublicEndpoints_AreExactlyTheApprovedList()
    {
        var registry = factory.Services.GetRequiredService<ProjectRegistry>();

        var publicEndpoints = RouteEndpoints()
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Where(endpoint => registry.Projects.Any(project =>
                endpoint.RoutePattern.RawText?.StartsWith(project.ApiPath, StringComparison.Ordinal) == true))
            .SelectMany(endpoint => (endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? ["*"])
                .Select(method => $"{method} {endpoint.RoutePattern.RawText}"))
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal(ApprovedPublicEndpoints.Order(StringComparer.Ordinal), publicEndpoints);
    }

    private IEnumerable<RouteEndpoint> RouteEndpoints()
    {
        using var client = factory.CreateClient();
        return factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>();
    }

    private async Task<HttpResponseMessage> SendAsync(string path, string apiKey)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add(ApiKeyDefaults.HeaderName, apiKey);
        return await factory.CreateClient().SendAsync(request, Token);
    }
}
