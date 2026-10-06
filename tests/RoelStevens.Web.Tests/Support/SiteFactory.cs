using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RoelStevens.Web.Tests.Support;

/// <summary>
/// Runs the real site in memory, with one API key for the Hello project.
/// </summary>
public sealed class SiteFactory : WebApplicationFactory<Program>
{
    public const string HelloKeyName = "test-client";

    public string HelloKey { get; } = TestKeys.NewKey();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Testing");
        builder.UseSetting("RateLimiting:PermitsPerMinute", "10000");
        builder.UseSetting("ApiKeys:0:Project", "hello");
        builder.UseSetting("ApiKeys:0:Name", HelloKeyName);
        builder.UseSetting("ApiKeys:0:Sha256", TestKeys.HashOf(HelloKey));
    }
}
