namespace RoelStevens.Web.Content;

/// <summary>
/// The page of one of my apps, at <c>/{slug}</c>.
/// </summary>
/// <param name="What">What the app is. Its first sentence is the page's description for search engines.</param>
/// <param name="Why">Why the app was made.</param>
/// <param name="Logo">The file name of its logo in wwwroot/logos. Null when the page shows a line icon instead.</param>
/// <param name="Icon">The line icon of the app. Null when the page shows a logo instead.</param>
/// <param name="PictureNote">The note that the data in the pictures is made up, as a label next to the heading above them.</param>
/// <param name="Example">A command to try the app with. Null when there is none.</param>
public sealed record AppPage(
    string Slug,
    string Name,
    string GitHub,
    string What,
    string Why,
    IReadOnlyList<TitledText> Facts,
    IReadOnlyList<AppFeature> Features,
    IReadOnlyList<TitledText> How,
    string? Logo = null,
    IconName? Icon = null,
    string WhyHeading = "Why I made it",
    string? PictureNote = null,
    AppExample? Example = null)
{
    public string Path => "/" + Slug;

    public string Summary => FirstSentence.Of(What);

    /// <summary>
    /// Returns the words of the name, where a long name may break: Windows, Install, Automation.
    /// </summary>
    public IReadOnlyList<string> NameWords => WordSplit.WordsOf(Name);
}
