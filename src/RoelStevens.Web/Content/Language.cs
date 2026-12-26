using Microsoft.AspNetCore.Diagnostics;

namespace RoelStevens.Web.Content;

/// <summary>
/// The languages of the site. Every page exists in English, and the pages of the site itself also
/// in Dutch, under <c>/nl</c>. The API pages stay English.
/// </summary>
public enum Language
{
    English,
    Dutch,
}

/// <summary>
/// The addresses of the two languages. A page keeps one English address in the content; this
/// class turns it into the address of the language the visitor reads.
/// </summary>
public static class Languages
{
    /// <summary>The site's own address, for the links that search engines read.</summary>
    public const string SiteAddress = "https://roelstevens.dev";

    private const string DutchPrefix = "/nl";

    public static string Code(Language language) => language == Language.Dutch ? "nl" : "en";

    public static Language Other(Language language) => language == Language.Dutch ? Language.English : Language.Dutch;

    /// <summary>Whether an address belongs to the Dutch pages: <c>/nl</c> itself or under it.</summary>
    public static bool IsDutchPath(PathString path) =>
        path.StartsWithSegments(DutchPrefix, StringComparison.OrdinalIgnoreCase);

    public static Language OfPath(PathString path) => IsDutchPath(path) ? Language.Dutch : Language.English;

    /// <summary>
    /// The address of a page in a language, from its English address. The principles page reads
    /// better in Dutch with its own word, so it is the one address that is not just <c>/nl</c> in front.
    /// </summary>
    public static string PathIn(Language language, string englishPath)
    {
        if (language == Language.English)
            return englishPath;

        return englishPath switch
        {
            "/" => DutchPrefix,
            "/principles" => DutchPrefix + "/principes",
            _ when englishPath.StartsWith("/#", StringComparison.Ordinal) => DutchPrefix + englishPath[1..],
            _ => DutchPrefix + englishPath,
        };
    }

    /// <summary>
    /// The language of a request. The error pages are re-executed at their own address, so their
    /// original address says the language; a page that calls <c>Navigation.NotFound()</c> keeps its own.
    /// </summary>
    public static Language OfHttpContext(HttpContext? context)
    {
        if (context is null)
            return Language.English;

        var path = context.Request.Path;
        if (path.Equals("/not-found", StringComparison.OrdinalIgnoreCase))
        {
            path = context.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath ?? path;
        }
        else if (path.Equals("/Error", StringComparison.OrdinalIgnoreCase))
        {
            path = context.Features.Get<IExceptionHandlerPathFeature>()?.Path ?? path;
        }

        return OfPath(path);
    }
}
