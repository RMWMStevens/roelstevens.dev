namespace RoelStevens.Web.Hosting;

/// <summary>
/// Sends a page's old address to its new one, for good (301). It knows only the exact old
/// addresses, in the spellings the pages answered to (any case, one slash at the end), so it
/// catches no other path.
/// </summary>
public sealed class MovedPagesMiddleware(RequestDelegate next)
{
    private static readonly Dictionary<string, string> NewAddresses = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/principles"] = "/ethos",
        ["/nl/principes"] = "/nl/ethos",
        ["/hardware/history"] = "/hardware",
        ["/nl/hardware/geschiedenis"] = "/nl/hardware",
        ["/hardware/efficiency"] = "/hardware",
        ["/nl/hardware/efficientie"] = "/nl/hardware",
    };

    public Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var path = request.Path.Value ?? string.Empty;
        if (path.EndsWith('/'))
        {
            path = path[..^1];
        }

        // Only reading moves along; another method gets what an unknown address gets.
        if (!(HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method)) || !NewAddresses.TryGetValue(path, out var address))
            return next(context);

        // The new address is one of the constants above, so a request cannot choose where it goes.
        context.Response.Redirect(address + request.QueryString, permanent: true);
        return Task.CompletedTask;
    }
}
