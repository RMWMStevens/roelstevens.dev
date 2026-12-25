namespace RoelStevens.Web.Content;

/// <summary>
/// The first sentence of a text, for a page's description.
/// </summary>
internal static class FirstSentence
{
    public static string Of(string text) =>
        text.IndexOf(". ", StringComparison.Ordinal) is var end and >= 0 ? text[..(end + 1)] : text;
}
