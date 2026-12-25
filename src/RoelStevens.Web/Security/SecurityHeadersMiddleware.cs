using RoelStevens.Web.Hosting;

namespace RoelStevens.Web.Security;

/// <summary>
/// Adds security headers to every response, including error responses.
/// </summary>
/// <remarks>
/// Every page runs one script of the site's own (menu.js, which closes the list of the bar), the
/// home page also the nerd version and the app pages also the picture navigation, so every page's
/// policy allows scripts from the site itself. Inline scripts and scripts from elsewhere stay
/// blocked, no page sends inline styles, and JSON responses allow nothing at all. A CSP header on
/// a file response has no effect: a policy applies to documents only.
/// </remarks>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public const string ScriptContentSecurityPolicy =
        "script-src 'self'; default-src 'none'; style-src 'self'; img-src 'self'; font-src 'self'; " +
        "base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    public const string ApiContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";

    public const string PermissionsPolicy =
        "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), " +
        "microphone=(), payment=(), usb=()";

    public const string StrictTransportSecurity = "max-age=31536000";

    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.Response.OnStarting(static state =>
        {
            AddHeaders((HttpContext)state);
            return Task.CompletedTask;
        }, context);

        return next(context);
    }

    private static void AddHeaders(HttpContext context)
    {
        var headers = context.Response.Headers;
        var path = context.Request.Path;
        headers.ContentSecurityPolicy = ApiPaths.IsApi(path)
            ? ApiContentSecurityPolicy
            : ScriptContentSecurityPolicy;
        headers.XContentTypeOptions = "nosniff";
        headers.XFrameOptions = "DENY";
        headers["Referrer-Policy"] = "no-referrer";
        headers["Permissions-Policy"] = PermissionsPolicy;
        headers["Cross-Origin-Opener-Policy"] = "same-origin";
        headers["Cross-Origin-Resource-Policy"] = "same-origin";

        if (context.Request.IsHttps)
        {
            headers.StrictTransportSecurity = StrictTransportSecurity;
        }
    }
}
