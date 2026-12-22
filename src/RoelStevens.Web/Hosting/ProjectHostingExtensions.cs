using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using RoelStevens.Projects;
using RoelStevens.Web.Security;

namespace RoelStevens.Web.Hosting;

public static class ProjectHostingExtensions
{
    public const string ApiRateLimitPolicy = "project-api";

    /// <summary>
    /// Registers the projects, their services, one OpenAPI document per project, an
    /// authorization policy per project, and the API rate limit.
    /// </summary>
    public static WebApplicationBuilder AddProjects(this WebApplicationBuilder builder, params IProjectModule[] modules)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var registry = new ProjectRegistry(modules);
        builder.Services.AddSingleton(registry);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddOptions<RateLimitingOptions>()
            .BindConfiguration(RateLimitingOptions.SectionName)
            .Validate(options => options.PermitsPerMinute >= 1, $"{RateLimitingOptions.SectionName}:{nameof(RateLimitingOptions.PermitsPerMinute)} must be 1 or higher.")
            .ValidateOnStart();
        builder.Services.AddRateLimiter(ConfigureRateLimiter);

        var authorization = builder.Services.AddAuthorizationBuilder();
        foreach (var module in registry.Modules)
        {
            var info = module.Info;
            module.AddServices(builder.Services, builder.Configuration.GetSection($"Projects:{info.Slug}"));

            authorization.AddPolicy(ApiKeyDefaults.PolicyFor(info.Slug), policy => policy
                .AddAuthenticationSchemes(ApiKeyDefaults.Scheme)
                .RequireAuthenticatedUser()
                .RequireClaim(ApiKeyDefaults.ProjectClaimType, info.Slug));

            builder.Services.AddOpenApi(info.Slug, options =>
            {
                options.ShouldInclude = description => description.GroupName == info.Slug;
                options.AddDocumentTransformer((document, _, _) =>
                {
                    document.Info.Title = info.Name;
                    document.Info.Description = info.Description;
                    document.Info.Version = "v1";
                    return Task.CompletedTask;
                });
                options.AddDocumentTransformer<ApiKeySecurityTransformer>();
                options.AddOperationTransformer<ApiKeySecurityTransformer>();
            });
        }

        return builder;
    }

    /// <summary>
    /// Maps each project at <c>/{slug}/api</c>, behind its API key policy and the rate limit,
    /// and maps the OpenAPI documents at <c>/openapi/{slug}.json</c>.
    /// </summary>
    public static WebApplication MapProjects(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var registry = app.Services.GetRequiredService<ProjectRegistry>();
        foreach (var module in registry.Modules)
        {
            var info = module.Info;
            var api = app.MapGroup(info.ApiPath)
                .WithGroupName(info.Slug)
                .WithTags(info.Name)
                .RequireRateLimiting(ApiRateLimitPolicy)
                .RequireAuthorization(ApiKeyDefaults.PolicyFor(info.Slug));

            module.MapEndpoints(api);
        }

        app.MapOpenApi().RequireRateLimiting(ApiRateLimitPolicy);
        return app;
    }

    private static void ConfigureRateLimiter(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.OnRejected = (context, _) =>
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            {
                context.HttpContext.Response.Headers.RetryAfter =
                    ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
            }

            return ValueTask.CompletedTask;
        };

        options.AddPolicy(ApiRateLimitPolicy, context =>
        {
            var permits = context.RequestServices.GetRequiredService<IOptions<RateLimitingOptions>>().Value.PermitsPerMinute;
            var client = RateLimitPartitionKey.For(context.Connection.RemoteIpAddress);
            return RateLimitPartition.GetFixedWindowLimiter(client, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permits,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            });
        });
    }
}
