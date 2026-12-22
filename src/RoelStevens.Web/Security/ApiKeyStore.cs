using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace RoelStevens.Web.Security;

/// <summary>
/// Looks up a presented API key by comparing its SHA-256 hash with the configured hashes.
/// </summary>
internal sealed class ApiKeyStore
{
    private readonly (ApiKeyEntry Entry, byte[] Hash)[] _keys;

    public ApiKeyStore(IOptions<ApiKeyOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _keys = options.Value.Keys
            .Select(entry => (entry, Convert.FromHexString(entry.Sha256)))
            .ToArray();
    }

    /// <summary>
    /// Returns the entry for the key, or <see langword="null"/> when no key matches.
    /// </summary>
    /// <remarks>
    /// Compares against every configured hash in constant time and does not stop at the first
    /// match, so the response time does not show which key matched.
    /// </remarks>
    public ApiKeyEntry? Find(string presentedKey)
    {
        ArgumentNullException.ThrowIfNull(presentedKey);

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(presentedKey));
        ApiKeyEntry? match = null;
        foreach (var (entry, expected) in _keys)
        {
            if (CryptographicOperations.FixedTimeEquals(hash, expected))
            {
                match = entry;
            }
        }

        return match;
    }
}
