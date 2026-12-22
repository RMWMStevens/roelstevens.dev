using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RoelStevens.Projects.Hello;

/// <summary>
/// Sample project that shows how a project API is set up: one public endpoint and one that
/// needs an API key.
/// </summary>
public sealed class HelloProject : IProjectModule
{
    public ProjectInfo Info { get; } = new(
        Slug: "hello",
        Name: "Hello API",
        Description: "Sample project that shows how the APIs on this site are set up.",
        Example: new ApiExample(
            Path: "/greetings/nl?name=Sam",
            Response: """
                {
                  "language": "nl",
                  "message": "Hallo, Sam!"
                }
                """));

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(RouteGroupBuilder api)
    {
        api.MapGet("/greetings/{language:alpha:length(2)}", HelloEndpoints.GetGreeting)
            .AllowAnonymous()
            .WithName("hello-get-greeting")
            .WithSummary("Returns a greeting in English (en) or Dutch (nl).")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        api.MapGet("/whoami", HelloEndpoints.GetWhoAmI)
            .WithName("hello-whoami")
            .WithSummary("Returns the client IP, scheme, host and API key name as the app sees them.");
    }
}
