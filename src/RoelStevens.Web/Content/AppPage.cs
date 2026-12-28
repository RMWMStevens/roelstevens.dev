namespace RoelStevens.Web.Content;

/// <summary>
/// The page of one of my apps, at <c>/{slug}</c>.
/// </summary>
/// <param name="What">What the app is. Its first sentence is the page's description for search engines.</param>
/// <param name="Why">Why the app was made.</param>
/// <param name="WhyHeading">The heading above <see cref="Why"/>.</param>
/// <param name="PictureNote">The note that the data in the pictures is made up, as a label next to the heading above them. Null when there is none.</param>
/// <param name="Example">A command to try the app with. Null when there is none.</param>
/// <param name="Logo">The file name of its logo in wwwroot/logos. Null when the page shows a line icon instead.</param>
/// <param name="Icon">The line icon of the app. Null when the page shows a logo instead.</param>
/// <param name="Release">The address of the app's latest release, for the link next to the GitHub button. Null when there is none.</param>
public sealed record AppPage(
    string Slug,
    string Name,
    string GitHub,
    string What,
    string Why,
    string WhyHeading,
    IReadOnlyList<TitledText> Facts,
    IReadOnlyList<AppFeature> Features,
    IReadOnlyList<TitledText> How,
    string? PictureNote,
    AppExample? Example,
    string? Logo = null,
    IconName? Icon = null,
    string? Release = null)
{
    public string Path => "/" + Slug;

    public string Summary => FirstSentence.Of(TextMarkup.Plain(What));
}
