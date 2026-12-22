using System.Security.Cryptography;
using System.Text;

namespace RoelStevens.Web.Tests.Support;

/// <summary>
/// Creates API keys at runtime, so no key is ever written in the test code.
/// </summary>
internal static class TestKeys
{
    public static string NewKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    public static string HashOf(string key) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
}
