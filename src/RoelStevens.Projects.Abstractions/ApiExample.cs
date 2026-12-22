namespace RoelStevens.Projects;

/// <summary>
/// One example request to a public endpoint of a project, shown on the project's page.
/// </summary>
/// <param name="Path">Path and query below the project's API base, for example <c>/greetings/nl</c>.</param>
/// <param name="Response">The JSON answer to that request, as the page shows it.</param>
public sealed record ApiExample(string Path, string Response);
