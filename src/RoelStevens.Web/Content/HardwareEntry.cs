namespace RoelStevens.Web.Content;

/// <summary>
/// One computer in a timeline of the hardware page.
/// </summary>
/// <param name="At">What it is, or where it stood.</param>
/// <param name="Photos">Its photos, in wwwroot/pictures/hardware.</param>
/// <param name="Parts">The kind of each part, with its name.</param>
public sealed record HardwareEntry(
    string Period,
    string Title,
    string At,
    string Text,
    IReadOnlyList<AppPicture> Photos,
    IReadOnlyList<TitledText> Parts);
