namespace RoelStevens.Web.Content;

/// <summary>
/// One kind of computer on the hardware page, from the oldest to the newest.
/// </summary>
public sealed record HardwareTimeline(string Heading, IReadOnlyList<HardwareEntry> Entries);
