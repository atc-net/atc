// ReSharper disable once CheckNamespace
namespace System.Net;

/// <summary>
/// Extensions for <see cref="IPAddress"/> that tell local addresses from addresses on the internet.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class IPAddressExtensions
{
    /// <param name="address">The address to classify; an IPv4 address mapped to IPv6 is treated as IPv4.</param>
    extension(IPAddress address)
    {
        /// <summary>
        /// Determines whether the address is in a private range: <c>10.0.0.0/8</c>, <c>172.16.0.0/12</c> or
        /// <c>192.168.0.0/16</c> (RFC 1918), or an IPv6 unique local address <c>fc00::/7</c> (RFC 4193).
        /// </summary>
        /// <returns><see langword="true"/> if the address is private; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="address"/> is <see langword="null"/>.</exception>
        public bool IsPrivate()
        {
            ArgumentNullException.ThrowIfNull(address);

            var normalized = Normalize(address);
            if (normalized.AddressFamily == AddressFamily.InterNetwork)
            {
                var bytes = normalized.GetAddressBytes();
                return bytes[0] == 10 ||
                       (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
                       (bytes[0] == 192 && bytes[1] == 168);
            }

            return normalized.AddressFamily == AddressFamily.InterNetworkV6 &&
                   (normalized.GetAddressBytes()[0] & 0xFE) == 0xFC;
        }

        /// <summary>
        /// Determines whether the address belongs to another machine outside the local network: it is not unspecified
        /// (<c>0.0.0.0</c>, <c>::</c>), loopback, link-local (<c>169.254.0.0/16</c>, <c>fe80::/10</c>), private (see
        /// <see cref="IsPrivate"/>) or carrier-grade NAT shared space (<c>100.64.0.0/10</c>).
        /// </summary>
        /// <returns><see langword="true"/> if the address is remote; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="address"/> is <see langword="null"/>.</exception>
        public bool IsRemoteAddress()
        {
            ArgumentNullException.ThrowIfNull(address);

            var normalized = Normalize(address);
            if (IPAddress.IsLoopback(normalized) || normalized.IsPrivate())
            {
                return false;
            }

            if (normalized.AddressFamily == AddressFamily.InterNetwork)
            {
                var bytes = normalized.GetAddressBytes();
                return !normalized.Equals(IPAddress.Any) &&
                       !(bytes[0] == 169 && bytes[1] == 254) &&
                       !(bytes[0] == 100 && (bytes[1] & 0xC0) == 64);
            }

            return !normalized.Equals(IPAddress.IPv6Any) &&
                   !normalized.IsIPv6LinkLocal;
        }
    }

    private static IPAddress Normalize(IPAddress address)
        => address.IsIPv4MappedToIPv6
            ? address.MapToIPv4()
            : address;
}