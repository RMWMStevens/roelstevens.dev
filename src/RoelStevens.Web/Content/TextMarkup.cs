using System.Text.RegularExpressions;

namespace RoelStevens.Web.Content;

/// <summary>
/// The two marks a text of the site may hold: <c>[label](address)</c> for a link and
/// <c>*words*</c> for emphasis. One mark cannot hold another.
/// </summary>
public static partial class TextMarkup
{
    /// <summary>The pieces of a text, in order.</summary>
    /// <exception cref="InvalidOperationException">A link goes elsewhere than to <c>https://</c> or a page of this site.</exception>
    public static IReadOnlyList<TextPart> Parse(string text)
    {
        var parts = new List<TextPart>();
        var end = 0;
        foreach (Match mark in Marks().Matches(text))
        {
            if (mark.Index > end)
            {
                parts.Add(new(text[end..mark.Index]));
            }

            parts.Add(mark.Groups["emphasis"].Success
                ? new(mark.Groups["emphasis"].Value, Emphasis: true)
                : new(mark.Groups["label"].Value, Checked(mark.Groups["address"].Value)));
            end = mark.Index + mark.Length;
        }

        if (end < text.Length)
        {
            parts.Add(new(text[end..]));
        }

        return parts;
    }

    /// <summary>The words of a text without its marks, for a page's description.</summary>
    public static string Plain(string text) => string.Concat(Parse(text).Select(part => part.Text));

    // "//host" is another site without its scheme, so a page of this site has one slash.
    // A browser reads a backslash as a slash, so no address holds one.
    private static string Checked(string address) =>
        !address.Contains('\\') && (address.StartsWith("https://", StringComparison.Ordinal) || (address.StartsWith('/') && !address.StartsWith("//", StringComparison.Ordinal)))
            ? address
            : throw new InvalidOperationException($"A link in a text goes to https:// or to a page of this site, not to '{address}'.");

    [GeneratedRegex(@"\[(?<label>[^\]]+)\]\((?<address>[^)\s]+)\)|\*(?<emphasis>[^*]+)\*", RegexOptions.ExplicitCapture)]
    private static partial Regex Marks();
}
