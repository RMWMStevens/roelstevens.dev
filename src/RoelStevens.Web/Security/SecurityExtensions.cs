using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace RoelStevens.Web.Security;

public static class SecurityExtensions
{
    /// <summary>
    /// Adds API key authentication. The keys come from the <c>ApiKeys</c> config section and
    /// are checked when the app starts.
    /// </summary>
    public static IServiceCollection AddApiKeyAuthentication(this IServiceCollection services)
    {
        services.AddOptions<ApiKeyOptions>()
            .Configure<IConfiguration>((options, configuration) =>
            {
                var entries = configuration.GetSection(ApiKeyDefaults.SectionName).Get<List<ApiKeyEntry>>() ?? [];
                foreach (var entry in entries)
                {
                    options.Keys.Add(entry);
                }
            })
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<ApiKeyOptions>, ApiKeyOptionsValidator>();
        services.AddSingleton<ApiKeyStore>();

        // No default scheme: the key is only checked for endpoints whose policy asks for it,
        // after the rate limiter, and never for pages or public endpoints.
        services.AddAuthentication()
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyDefaults.Scheme, configureOptions: null);
        services.AddAuthorization();

        return services;
    }

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.UseMiddleware<SecurityHeadersMiddleware>();
}
