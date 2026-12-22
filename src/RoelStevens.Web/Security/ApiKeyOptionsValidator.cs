using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using RoelStevens.Web.Hosting;

namespace RoelStevens.Web.Security;

/// <summary>
/// Stops the app from starting when an API key entry is invalid, so a typo in the server
/// config cannot silently open or lock an API.
/// </summary>
internal sealed partial class ApiKeyOptionsValidator(ProjectRegistry registry) : IValidateOptions<ApiKeyOptions>
{
    public ValidateOptionsResult Validate(string? name, ApiKeyOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();
        var hashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (var index = 0; index < options.Keys.Count; index++)
        {
            var key = options.Keys[index];
            var prefix = $"{ApiKeyDefaults.SectionName}:{index}";

            // The project policy compares the slug with its capitals, so "Hello" would give 403.
            if (!registry.TryGet(key.Project, out var project) || !string.Equals(project.Slug, key.Project, StringComparison.Ordinal))
            {
                failures.Add($"{prefix}:Project must be the slug of a registered project.");
            }

            if (!KeyNamePattern().IsMatch(key.Name))
            {
                failures.Add($"{prefix}:Name must be 1-50 lowercase letters, digits or hyphens.");
            }

            if (!HashPattern().IsMatch(key.Sha256))
            {
                failures.Add($"{prefix}:Sha256 must be 64 hexadecimal characters.");
            }
            else if (!hashes.Add(key.Sha256))
            {
                failures.Add($"{prefix}:Sha256 is used by another key.");
            }
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    [GeneratedRegex("^[a-z0-9](?:[a-z0-9-]{0,48}[a-z0-9])?$", RegexOptions.CultureInvariant)]
    private static partial Regex KeyNamePattern();

    [GeneratedRegex("^[0-9a-fA-F]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex HashPattern();
}
