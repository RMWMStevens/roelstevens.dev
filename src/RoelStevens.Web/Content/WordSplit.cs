using System.Text.RegularExpressions;

namespace RoelStevens.Web.Content;

/// <summary>
/// Splits a name at the places where it may break over two lines: Windows, Install, Automation.
/// </summary>
internal static partial class WordSplit
{
    public static IReadOnlyList<string> WordsOf(string name) => WordStart().Split(name);

    [GeneratedRegex("(?<=[a-z.])(?=[A-Z])", RegexOptions.CultureInvariant)]
    private static partial Regex WordStart();
}
