using RoelStevens.Projects;

namespace RoelStevens.Web.Tests.Support;

/// <summary>
/// A project whose endpoints each test defines itself.
/// </summary>
internal sealed class TestProject(string slug, Action<RouteGroupBuilder> mapEndpoints) : IProjectModule
{
    public ProjectInfo Info { get; } = new(slug, $"Test {slug}", "Project used by the tests.");

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(RouteGroupBuilder api) => mapEndpoints(api);
}
