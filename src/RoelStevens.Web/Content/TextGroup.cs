namespace RoelStevens.Web.Content;

/// <summary>
/// A heading with a list of short texts.
/// </summary>
public sealed record TextGroup(string Title, IReadOnlyList<TitledText> Items);
