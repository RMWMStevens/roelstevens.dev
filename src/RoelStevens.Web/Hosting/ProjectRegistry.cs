using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using RoelStevens.Projects;

namespace RoelStevens.Web.Hosting;

/// <summary>
/// Holds every project the site hosts, in registration order. Checks the slugs once, at startup.
/// </summary>
public sealed partial class ProjectRegistry
{
    public const int MaxSlugLength = 40;

    /// <summary>
    /// Returns the slugs that would clash with the site's own routes.
    /// </summary>
    public static IReadOnlySet<string> ReservedSlugs { get; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "ai", "api", "error", "ethos", "hardware", "health", "nl", "not-found", "openapi", "principles" };

    private readonly Dictionary<string, IProjectModule> _modulesBySlug = new(StringComparer.OrdinalIgnoreCase);

    public ProjectRegistry(IEnumerable<IProjectModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);

        var ordered = new List<IProjectModule>();
        foreach (var module in modules)
        {
            ArgumentNullException.ThrowIfNull(module);
            Validate(module.Info);

            if (!_modulesBySlug.TryAdd(module.Info.Slug, module))
                throw new ArgumentException($"Project slug '{module.Info.Slug}' is used more than once.", nameof(modules));

            ordered.Add(module);
        }

        Modules = ordered;
        Projects = ordered.Select(module => module.Info).ToList();
    }

    public IReadOnlyList<IProjectModule> Modules { get; }

    public IReadOnlyList<ProjectInfo> Projects { get; }

    public bool TryGet(string? slug, [NotNullWhen(true)] out ProjectInfo? project)
    {
        project = null;
        if (slug is null || !_modulesBySlug.TryGetValue(slug, out var module))
            return false;

        project = module.Info;
        return true;
    }

    private static void Validate(ProjectInfo info)
    {
        ArgumentNullException.ThrowIfNull(info);

        if (string.IsNullOrEmpty(info.Slug) || info.Slug.Length > MaxSlugLength || !SlugPattern().IsMatch(info.Slug))
            throw new ArgumentException($"Project slug '{info.Slug}' must be 1-{MaxSlugLength} lowercase letters, digits or single hyphens.");

        if (ReservedSlugs.Contains(info.Slug))
            throw new ArgumentException($"Project slug '{info.Slug}' is reserved by the site.");

        if (string.IsNullOrWhiteSpace(info.Name) || string.IsNullOrWhiteSpace(info.Description))
            throw new ArgumentException($"Project '{info.Slug}' needs a name and a description.");
    }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex SlugPattern();
}
