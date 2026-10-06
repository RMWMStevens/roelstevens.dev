namespace RoelStevens.Web.Content;

public sealed record TimelineEntry(
    string Period,
    string Title,
    string Organisation,
    string Description,
    IReadOnlyList<string> Skills);
