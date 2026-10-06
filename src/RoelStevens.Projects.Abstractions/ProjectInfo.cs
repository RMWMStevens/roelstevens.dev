namespace RoelStevens.Projects;

/// <summary>
/// Describes a project that the site hosts at <c>/{Slug}/api</c>.
/// </summary>
/// <param name="Slug">Lowercase URL segment, for example <c>hello</c>. Must be unique.</param>
/// <param name="Name">Display name on the site and in the OpenAPI document.</param>
/// <param name="Description">One sentence about what the project does.</param>
/// <param name="SourceUrl">Optional link to the source code.</param>
public sealed record ProjectInfo(string Slug, string Name, string Description, string? SourceUrl = null)
{
    /// <summary>
    /// Returns the base path of the project's API, for example <c>/hello/api</c>.
    /// </summary>
    public string ApiPath => $"/{Slug}/api";
}
