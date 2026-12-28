namespace RoelStevens.Web.Content;

/// <summary>
/// The personal texts of the home page, in one language. The constructor takes them all, so a
/// text cannot be added in one language only. The name, role, e-mail address and home town are
/// the same in both languages and stand as constants in <see cref="Profile"/>.
/// </summary>
public sealed record ProfileTexts(
    string Tagline,
    string Intro1,
    string Intro2,
    string Intro3,
    string Intro4,
    OwnApp App1,
    OwnApp App2,
    OwnApp App3,
    OwnApp App4,
    OwnApp App5,
    OwnApp App6,
    TimelineEntry Job1,
    TimelineEntry Job2,
    TimelineEntry Job3,
    TimelineEntry Job4,
    TimelineEntry School1,
    TimelineEntry School2,
    SelectedWork Work1,
    SelectedWork Work2,
    ExternalLink GitHub,
    ExternalLink LinkedIn)
{
    public IReadOnlyList<string> Introduction => [Intro1, Intro2, Intro3, Intro4];

    public IReadOnlyList<OwnApp> Apps => [App1, App2, App3, App4, App5, App6];

    public IReadOnlyList<TimelineEntry> Experience => [Job1, Job2, Job3, Job4];

    public IReadOnlyList<TimelineEntry> Education => [School1, School2];

    public IReadOnlyList<SelectedWork> SelectedWork => [Work1, Work2];

    public IReadOnlyList<ExternalLink> Links => [GitHub, LinkedIn];
}
