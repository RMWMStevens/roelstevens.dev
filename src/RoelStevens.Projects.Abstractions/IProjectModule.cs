using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RoelStevens.Projects;

/// <summary>
/// A side project hosted by the site. The host calls <see cref="AddServices"/> while it builds
/// the app, and <see cref="MapEndpoints"/> once the app is built.
/// </summary>
public interface IProjectModule
{
    /// <summary>
    /// Returns the slug, name and description of the project.
    /// </summary>
    ProjectInfo Info { get; }

    /// <summary>
    /// Registers the project's own services.
    /// </summary>
    /// <param name="services">The host's service collection.</param>
    /// <param name="configuration">The project's own config section, <c>Projects:{slug}</c>.</param>
    void AddServices(IServiceCollection services, IConfiguration configuration);

    /// <summary>
    /// Maps the project's endpoints.
    /// </summary>
    /// <param name="api">
    /// The route group at <c>/{slug}/api</c>. It already requires an API key for this project,
    /// has rate limiting, and carries the OpenAPI group name. Call <c>AllowAnonymous()</c> on an
    /// endpoint only when it is meant to be public.
    /// </param>
    void MapEndpoints(RouteGroupBuilder api);
}
