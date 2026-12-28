namespace RoelStevens.Web.Content;

/// <summary>
/// A page of text about how I work, with its row on the home page. Between the top and the lists,
/// each page has a part of its own.
/// </summary>
/// <param name="Description">The text of its row on the home page.</param>
/// <param name="About">The two blocks at the top. The first sentence of the first one is the page's description for search engines.</param>
/// <param name="Groups">The lists below the page's own part.</param>
public sealed record StoryPage(
    string Path,
    IconName Icon,
    string Title,
    string Description,
    IReadOnlyList<TitledText> About,
    IReadOnlyList<TextGroup> Groups)
{
    public string Summary => FirstSentence.Of(TextMarkup.Plain(About[0].Text));
}
