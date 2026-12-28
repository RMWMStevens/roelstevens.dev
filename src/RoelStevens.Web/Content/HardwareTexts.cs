namespace RoelStevens.Web.Content;

/// <summary>
/// The texts of the hardware page, in one language. The constructor takes them all, so a text
/// cannot be added in one language only.
/// </summary>
/// <param name="Description">The page's description for search engines.</param>
public sealed record HardwareTexts(
    string Title,
    string Description,
    IReadOnlyList<TitledText> About,
    string NowHeading,
    IReadOnlyList<TitledText> Now,
    string PartsHeading,
    IReadOnlyList<HardwareTimeline> Timelines,
    string EfficiencyHeading,
    IReadOnlyList<TitledText> Efficiency);
