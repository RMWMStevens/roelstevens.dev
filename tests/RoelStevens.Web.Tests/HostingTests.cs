using RoelStevens.Projects;
using RoelStevens.Web.Hosting;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

public sealed class HostingTests
{
    [Theory]
    [InlineData("Hello")]
    [InlineData("hello_world")]
    [InlineData("-hello")]
    [InlineData("hello-")]
    [InlineData("a--b")]
    [InlineData("hello/api")]
    [InlineData("")]
    [InlineData("a234567890123456789012345678901234567890b")]
    public void ProjectRegistry_InvalidSlug_Throws(string slug)
    {
        Assert.Throws<ArgumentException>(() => new ProjectRegistry([Project(slug)]));
    }

    [Theory]
    [InlineData("ai")]
    [InlineData("api")]
    [InlineData("error")]
    [InlineData("ethos")]
    [InlineData("hardware")]
    [InlineData("health")]
    [InlineData("nl")]
    [InlineData("not-found")]
    [InlineData("openapi")]
    [InlineData("principles")]
    public void ProjectRegistry_ReservedSlug_Throws(string slug)
    {
        Assert.Throws<ArgumentException>(() => new ProjectRegistry([Project(slug)]));
    }

    [Fact]
    public void ProjectRegistry_DuplicateSlug_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ProjectRegistry([Project("same"), Project("same")]));
    }

    [Fact]
    public void ProjectRegistry_ValidSlugs_KeepsRegistrationOrder()
    {
        var registry = new ProjectRegistry([Project("b-project"), Project("a1")]);

        Assert.Equal(["b-project", "a1"], registry.Projects.Select(project => project.Slug));
        Assert.True(registry.TryGet("A1", out var found));
        Assert.Equal("a1", found.Slug);
        Assert.False(registry.TryGet("missing", out _));
    }

    [Theory]
    [InlineData("/hello/api", true)]
    [InlineData("/hello/api/", true)]
    [InlineData("/hello/API/greetings/en", true)]
    [InlineData("/openapi/hello.json", true)]
    [InlineData("/openapi", false)]
    [InlineData("/openapi/", false)]
    [InlineData("/", false)]
    [InlineData("/hello", false)]
    [InlineData("/hello/apis", false)]
    [InlineData("/api", false)]
    [InlineData("//api", false)]
    [InlineData("/nl", false)]
    [InlineData("/nl/api", false)]
    [InlineData("/nl/hello/api", false)]
    [InlineData("/NL/api", false)]
    [InlineData("/nl/ai", false)]
    public void ApiPaths_IsApi_MatchesOnlyApiPaths(string path, bool expected)
    {
        Assert.Equal(expected, ApiPaths.IsApi(new PathString(path)));
    }

    [Theory]
    [InlineData("hello/api/greetings/{language:alpha:length(2)}", "hello/api/greetings/{language}")]
    [InlineData("items/{id:int}/parts/{part?}", "items/{id}/parts/{part}")]
    [InlineData("files/{**path}", "files/{path}")]
    [InlineData("page/{number=1}", "page/{number}")]
    [InlineData("hello/api/whoami", "hello/api/whoami")]
    public void RouteTemplates_WithoutConstraints_KeepsOnlyParameterNames(string template, string expected)
    {
        Assert.Equal(expected, RouteTemplates.WithoutConstraints(template));
    }

    [Theory]
    [InlineData("203.0.113.5", "203.0.113.5")]
    [InlineData("::ffff:203.0.113.5", "203.0.113.5")]
    [InlineData("2001:db8:1:2:3:4:5:6", "2001:db8:1:2::/64")]
    [InlineData("2001:db8:1:2:ffff:ffff:ffff:ffff", "2001:db8:1:2::/64")]
    [InlineData("2001:db8:1:3::1", "2001:db8:1:3::/64")]
    [InlineData(null, "unknown")]
    public void RateLimitPartitionKey_For_GroupsIpv6PerNetwork(string? address, string expected)
    {
        Assert.Equal(expected, RateLimitPartitionKey.For(address is null ? null : IPAddress.Parse(address)));
    }

    private static IProjectModule Project(string slug) => new TestProject(slug, _ => { });
}
