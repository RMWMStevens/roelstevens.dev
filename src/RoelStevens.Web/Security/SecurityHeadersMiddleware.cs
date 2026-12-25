using RoelStevens.Web.Content;
using RoelStevens.Web.Hosting;

namespace RoelStevens.Web.Security;

/// <summary>
/// Adds security headers to every response, including error responses.
/// </summary>
/// <remarks>
/// The home page and the app pages send one script of the site's own (the nerd version and the
/// picture navigation), so their policy also allows scripts from the site itself. Every other page
/// sends no JavaScript, and no page sends inline styles or scripts. JSON responses allow nothing at all.
/// </remarks>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public const string PageContentSecurityPolicy =
        "default-src 'none'; style-src 'self'; img-src 'self'; font-src 'self'; " +
        "base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    public const string ScriptContentSecurityPolicy = "script-src 'self'; " + PageContentSecurityPolicy;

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
            : path == "/" || IsAppPage(path)
                ? ScriptContentSecurityPolicy
                : PageContentSecurityPolicy;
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

    // An app page runs one script of the site's own (pictures.js), so its policy allows scripts
    // from the site itself. Every spelling of the page counts: /rsvp, /RSVP and /rsvp/. A longer
    // path is not the page and keeps the strict policy.
    private static bool IsAppPage(PathString path)
    {
        var segments = path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return segments is [var slug] && AppPages.TryGet(slug, out _);
    }
}
