namespace RoelStevens.Web.Security;

public static class ApiKeyDefaults
{
    public const string Scheme = "ApiKey";

    /// <summary>
    /// Clients send the key in this header. Never accept it from the query string: query
    /// strings end up in the web server's access log.
    /// </summary>
    public const string HeaderName = "X-Api-Key";

    public const string ProjectClaimType = "project";

    public const string SectionName = "ApiKeys";

    public const int MaxKeyLength = 256;

    /// <summary>
    /// Returns the name of the authorization policy that only accepts keys for this project.
    /// </summary>
    public static string PolicyFor(string slug) => $"project:{slug}";
}
