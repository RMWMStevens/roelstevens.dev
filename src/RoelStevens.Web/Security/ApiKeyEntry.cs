namespace RoelStevens.Web.Security;

/// <summary>
/// One API key from config. Config holds the SHA-256 hash of the key, never the key itself.
/// </summary>
public sealed class ApiKeyEntry
{
    /// <summary>Slug of the project this key gives access to.</summary>
    public string Project { get; set; } = string.Empty;

    /// <summary>Who or what uses the key, for example <c>roel-laptop</c>. Safe to log.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>SHA-256 hash of the key as 64 hexadecimal characters.</summary>
    public string Sha256 { get; set; } = string.Empty;
}
