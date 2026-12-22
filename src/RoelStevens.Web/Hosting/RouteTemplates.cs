using System.Text.RegularExpressions;

namespace RoelStevens.Web.Hosting;

public static partial class RouteTemplates
{
    /// <summary>
    /// Returns the template without route constraints, defaults or optional markers, so
    /// <c>greetings/{language:alpha:length(2)}</c> becomes <c>greetings/{language}</c>.
    /// </summary>
    public static string WithoutConstraints(string template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return ParameterPattern().Replace(template, "{$1}");
    }

    [GeneratedRegex(@"\{\**([^}:=?*]+)[^}]*\}", RegexOptions.CultureInvariant)]
    private static partial Regex ParameterPattern();
}
