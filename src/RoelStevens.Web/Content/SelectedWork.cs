namespace RoelStevens.Web.Content;

/// <summary>
/// A piece of work that the home page shows as a row.
/// </summary>
/// <param name="Logo">The file name of its logo in wwwroot/logos. Null when the row shows a line icon instead.</param>
/// <param name="Icon">The line icon of the row. Null when the row shows a logo instead.</param>
public sealed record SelectedWork(string Name, string Description, string Technologies, string Url, string? Logo = null, IconName? Icon = null);
