using Microsoft.AspNetCore.Routing.Patterns;

namespace RoelStevens.Web.Hosting;

public static class PageEndpointExtensions
{
    // The exception handler runs the error page with the method of the request that failed,
    // so this page accepts any method.
    private const string ErrorPageRoute = "/Error";

    private static readonly string[] PageMethods = [HttpMethods.Get, HttpMethods.Head];

    /// <summary>
    /// Lets pages answer only GET and HEAD. Blazor adds GET and POST, but the site has no forms.
    /// </summary>
    public static TBuilder AllowOnlyGetAndHead<TBuilder>(this TBuilder pages)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentNullException.ThrowIfNull(pages);

        pages.Add(endpoint =>
        {
            var methods = endpoint.Metadata.OfType<IHttpMethodMetadata>().ToList();
            if (methods.Count == 0)
                return;

            foreach (var metadata in methods)
            {
                endpoint.Metadata.Remove(metadata);
            }

            var route = (endpoint as RouteEndpointBuilder)?.RoutePattern.RawText;
            if (!string.Equals(route, ErrorPageRoute, StringComparison.OrdinalIgnoreCase))
            {
                endpoint.Metadata.Add(new HttpMethodMetadata(PageMethods));
            }
        });

        return pages;
    }
}
