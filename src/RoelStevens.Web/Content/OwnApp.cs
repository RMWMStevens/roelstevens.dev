namespace RoelStevens.Web.Content;

/// <summary>
/// An app of my own that the home page shows as a card.
/// </summary>
/// <param name="Line">A few words for the list of apps in the bar of every page.</param>
/// <param name="Logo">The file name of its logo in wwwroot/logos.</param>
/// <param name="Url">Where the card goes: a page of this site, or another site.</param>
/// <param name="GitHub">The code, for the GitHub icon on the card.</param>
public sealed record OwnApp(string Name, string Line, string Description, string Logo, string Url, string GitHub);
