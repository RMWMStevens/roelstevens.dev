using System.Text.RegularExpressions;

namespace RoelStevens.Web.Tests.Support;

/// <summary>
/// A page without the tags of the links, terms and emphasis in its texts, so a whole text of the
/// content can be looked for in it. Compare with <c>TextMarkup.Plain</c> of that text.
/// </summary>
public static partial class PageText
{
    public static string Unmarked(string html) => Marks().Replace(html, "${words}");

    [GeneratedRegex("<a class=\"credit\"[^>]*>(?<words>[^<]*)</a>|<em>(?<words>[^<]*)</em>|<span class=\"term\"><span role=\"button\"[^>]*>(?<words>[^<]*)</span><span[^>]*>[^<]*</span></span>")]
    private static partial Regex Marks();
}
