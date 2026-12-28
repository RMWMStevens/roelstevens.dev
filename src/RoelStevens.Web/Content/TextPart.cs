namespace RoelStevens.Web.Content;

/// <summary>
/// A piece of a text of the site: plain words, a link, a term or emphasised words.
/// </summary>
/// <param name="Link">The address of a link: <c>https://…</c>, or a page of this site by its English address. Null when the piece is no link.</param>
/// <param name="Meaning">The explanation of a term. Null when the piece is no term.</param>
public sealed record TextPart(string Text, string? Link = null, bool Emphasis = false, string? Meaning = null);
