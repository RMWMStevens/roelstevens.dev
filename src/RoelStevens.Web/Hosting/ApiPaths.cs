namespace RoelStevens.Web.Hosting;

/// <summary>
/// Tells JSON paths apart from HTML pages, so errors on JSON paths become ProblemDetails
/// instead of the HTML error pages.
/// </summary>
public static class ApiPaths
{
    public const string OpenApiPrefix = "/openapi";

    /// <summary>
    /// Returns <see langword="true"/> for <c>/{slug}/api</c>, <c>/{slug}/api/...</c> and the
    /// OpenAPI documents under <c>/openapi/</c>. <c>/openapi</c> itself is a page, and so is
    /// everything under <c>/nl</c>: those addresses hold the Dutch pages, never an API.
    /// </summary>
    public static bool IsApi(PathString path)
    {
        if (path.StartsWithSegments(OpenApiPrefix, StringComparison.OrdinalIgnoreCase, out var document)
            && document.Value is { Length: > 1 })
        {
            return true;
        }

        var value = path.Value;
        if (string.IsNullOrEmpty(value))
            return false;

        var segments = value.Split('/', 4);
        if (segments.Length >= 2 && string.Equals(segments[1], "nl", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return segments.Length >= 3
            && segments[1].Length > 0
            && string.Equals(segments[2], "api", StringComparison.OrdinalIgnoreCase);
    }
}
