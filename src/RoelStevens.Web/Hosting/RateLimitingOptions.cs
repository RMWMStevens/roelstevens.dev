namespace RoelStevens.Web.Hosting;

/// <summary>
/// Limits for the project APIs and the OpenAPI documents, per client (see <see cref="RateLimitPartitionKey"/>). Bound from <c>RateLimiting</c>.
/// </summary>
public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public int PermitsPerMinute { get; set; } = 60;
}
