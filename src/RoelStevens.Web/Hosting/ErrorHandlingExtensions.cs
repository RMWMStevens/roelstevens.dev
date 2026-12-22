using Microsoft.AspNetCore.Diagnostics;

namespace RoelStevens.Web.Hosting;

public static class ErrorHandlingExtensions
{
    /// <summary>
    /// Sends HTML error pages for pages and JSON ProblemDetails for API paths. Never shows
    /// exception details outside Development.
    /// </summary>
    /// <remarks>
    /// Keep <c>UseStatusCodePagesWithReExecute</c> in the main pipeline. Inside a <c>UseWhen</c>
    /// branch it cannot re-route the request and returns an empty 404. The API branch runs after
    /// it and writes a response with a content type, so the page handler leaves that response alone.
    /// </remarks>
    public static WebApplication UseSiteErrorHandling(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

        // Blazor reads a POST to the error page as a form post and answers 400. So only GET and
        // HEAD get the page, and other methods keep their bare status.
        app.Use((context, next) =>
        {
            var method = context.Request.Method;
            if (!HttpMethods.IsGet(method) && !HttpMethods.IsHead(method)
                && context.Features.Get<IStatusCodePagesFeature>() is { } statusCodePages)
            {
                statusCodePages.Enabled = false;
            }

            return next(context);
        });

        app.UseWhen(context => ApiPaths.IsApi(context.Request.Path), api =>
        {
            api.UseExceptionHandler();
            api.UseStatusCodePages();
        });

        return app;
    }
}
