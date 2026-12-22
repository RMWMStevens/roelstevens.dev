using System.Net;
using System.Net.Sockets;

namespace RoelStevens.Web.Hosting;

/// <summary>
/// Decides which requests share one rate limit.
/// </summary>
public static class RateLimitPartitionKey
{
    // One IPv6 visitor gets a whole /64 network, and can use any address in it.
    private const int Ipv6NetworkBytes = 8;

    /// <summary>
    /// Returns the address for IPv4, also when it is written as IPv6, and the /64 network
    /// for IPv6.
    /// </summary>
    public static string For(IPAddress? address)
    {
        if (address is null)
            return "unknown";

        if (address.IsIPv4MappedToIPv6)
            return address.MapToIPv4().ToString();

        if (address.AddressFamily != AddressFamily.InterNetworkV6)
            return address.ToString();

        var bytes = address.GetAddressBytes();
        Array.Clear(bytes, Ipv6NetworkBytes, bytes.Length - Ipv6NetworkBytes);
        return $"{new IPAddress(bytes)}/64";
    }
}
