namespace RoelStevens.Web.Content;

/// <summary>
/// An app of my own that the home page shows as a card.
/// </summary>
/// <param name="Logo">The file name of its logo in wwwroot/logos.</param>
/// <param name="Status">The state of an app that is not finished, below its name. Null when there is nothing to say.</param>
public sealed record OwnApp(string Name, string Description, string Logo, string Url, string? Status = null);
