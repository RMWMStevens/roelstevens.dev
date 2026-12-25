namespace RoelStevens.Web.Content;

/// <summary>
/// A page of text about how I work, with its row on the home page.
/// </summary>
/// <param name="Teaser">The text of its row on the home page.</param>
/// <param name="About">The two blocks at the top. The first sentence of the first one is the page's description.</param>
/// <param name="Groups">The lists below the page's own middle part.</param>
public abstract record StoryPage(
    string Path,
    IconName Icon,
    string Title,
    string Teaser,
    IReadOnlyList<TitledText> About,
    IReadOnlyList<TextGroup> Groups)
{
    public string Description => FirstSentence.Of(About[0].Text);
}

/// <summary>
/// The AI page: between the top and the lists stand some facts and the steps from idea to app.
/// </summary>
public sealed record AiPage(
    string Path,
    IconName Icon,
    string Title,
    string Teaser,
    IReadOnlyList<TitledText> About,
    IReadOnlyList<TitledText> Facts,
    string StepsHeading,
    IReadOnlyList<PipelineStep> Steps,
    IReadOnlyList<TextGroup> Groups)
    : StoryPage(Path, Icon, Title, Teaser, About, Groups);

/// <summary>
/// The principles page: between the top and the lists stands what my apps never have.
/// </summary>
public sealed record PrinciplesPage(
    string Path,
    IconName Icon,
    string Title,
    string Teaser,
    IReadOnlyList<TitledText> About,
    string NeverHeading,
    IReadOnlyList<TitledText> Never,
    string NeverNote,
    IReadOnlyList<TextGroup> Groups)
    : StoryPage(Path, Icon, Title, Teaser, About, Groups);

/// <summary>
/// A step of the pipeline: who does it and what happens.
/// </summary>
public sealed record PipelineStep(string Who, string Title, string Text);

/// <summary>
/// A heading with a list of short texts.
/// </summary>
public sealed record TextGroup(string Title, IReadOnlyList<TitledText> Items);
