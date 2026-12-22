namespace RoelStevens.Web.Security;

/// <summary>
/// The API keys from the <c>ApiKeys</c> config section. On the server they come from
/// environment variables such as <c>ApiKeys__0__Project</c>.
/// </summary>
public sealed class ApiKeyOptions
{
    public IList<ApiKeyEntry> Keys { get; } = new List<ApiKeyEntry>();
}
