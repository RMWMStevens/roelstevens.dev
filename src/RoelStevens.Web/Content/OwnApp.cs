namespace RoelStevens.Web.Content;

/// <summary>
/// An app of my own that the home page shows as a card.
/// </summary>
/// <param name="Url">Where the card goes. A card without an address is not a link.</param>
/// <param name="Status">The state of an app that is not finished, below its name. Null when there is nothing to say.</param>
public sealed record OwnApp(string Name, string Description, IconName Icon, string? Url, string? Status = null);
