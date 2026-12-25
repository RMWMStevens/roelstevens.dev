namespace RoelStevens.Web.Content;

/// <summary>
/// One thing an app does: a title and a text, with its pictures.
/// </summary>
public sealed record AppFeature(string Title, string Text, IReadOnlyList<AppPicture> Pictures);
