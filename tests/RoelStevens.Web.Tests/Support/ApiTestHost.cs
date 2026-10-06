using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using RoelStevens.Projects;
using RoelStevens.Web.Hosting;
using RoelStevens.Web.Security;

namespace RoelStevens.Web.Tests.Support;

/// <summary>
/// Builds a small in-memory host with the site's API pipeline and the given projects. Used for
/// cases the real site cannot show, such as a second project or an endpoint that throws.
/// </summary>
/// <remarks>
/// The middleware order here must stay the same as in <c>Program.cs</c>.
/// </remarks>
internal static class ApiTestHost
{
    public static async Task<WebApplication> StartAsync(
        IReadOnlyDictionary<string, string?> settings,
        string environment,
        params IProjectModule[] projects)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        builder.WebHost.UseTestServer();

        // Only the given settings: the site's appsettings files must not leak into these hosts.
        builder.Configuration.Sources.Clear();
        builder.Configuration.AddInMemoryCollection(settings);

        builder.Services.AddProblemDetails();
        builder.Services.AddApiKeyAuthentication();
        builder.AddProjects(projects);

        var app = builder.Build();
        app.UseSecurityHeaders();
        app.UseSiteErrorHandling();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapProjects();

        await app.StartAsync(TestContext.Current.CancellationToken);
        return app;
    }
}
