namespace RoelStevens.Web.Content;

/// <summary>
/// A piece of work that the home page shows as a row.
/// </summary>
/// <param name="Line">A few words for the list of apps in the bar of every page.</param>
/// <param name="Technologies">The technologies of the work, each as a label on the row.</param>
/// <param name="Url">Where the row goes: a page of this site, or another site.</param>
/// <param name="GitHub">The code, for the GitHub icon on the row.</param>
/// <param name="Logo">The file name of its logo in wwwroot/logos. Null when the row shows a line icon instead.</param>
/// <param name="Icon">The line icon of the row. Null when the row shows a logo instead.</param>
public sealed record SelectedWork(string Name, string Line, string Description, IReadOnlyList<string> Technologies, string Url, string GitHub, string? Logo = null, IconName? Icon = null)
{
    /// <summary>
    /// Returns the words of the name, where a long name may break: Windows, Install, Automation.
    /// </summary>
    public IReadOnlyList<string> NameWords => WordSplit.WordsOf(Name);
}
