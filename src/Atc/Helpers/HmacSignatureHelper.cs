namespace Atc.Helpers;

/// <summary>
/// Computes and checks HMAC signatures written as hex, such as the signature header of a webhook
/// (for example <c>X-Hub-Signature-256: sha256=5c1f...</c>).
/// </summary>
/// <remarks>
/// Checking compares in constant time, so the time taken does not reveal how much of a forged signature was right.
/// </remarks>
public static class HmacSignatureHelper
{
    /// <summary>
    /// Computes the HMAC of <paramref name="payload"/> with <paramref name="key"/>, as lower-case hex.
    /// </summary>
    /// <param name="algorithm">The hash function.</param>
    /// <param name="payload">The signed bytes, such as the raw request body.</param>
    /// <param name="key">The shared secret.</param>
    /// <returns>The signature as lower-case hex, without a prefix.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> or <paramref name="key"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="algorithm"/> is not a defined value.</exception>
    public static string ComputeHexSignature(
        HmacAlgorithm algorithm,
        byte[] payload,
        byte[] key)
    {
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentNullException.ThrowIfNull(key);

        return ToLowerHex(ComputeHash(algorithm, payload, key));
    }

    /// <summary>
    /// Computes the HMAC of a text payload with a text key, both encoded as UTF-8, as lower-case hex.
    /// </summary>
    /// <param name="algorithm">The hash function.</param>
    /// <param name="payload">The signed text, such as the raw request body.</param>
    /// <param name="key">The shared secret.</param>
    /// <returns>The signature as lower-case hex, without a prefix.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> or <paramref name="key"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="algorithm"/> is not a defined value.</exception>
    public static string ComputeHexSignature(
        HmacAlgorithm algorithm,
        string payload,
        string key)
    {
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentNullException.ThrowIfNull(key);

        return ComputeHexSignature(algorithm, Encoding.UTF8.GetBytes(payload), Encoding.UTF8.GetBytes(key));
    }

    /// <summary>
    /// Checks a hex signature against the HMAC of <paramref name="payload"/> with <paramref name="key"/>.
    /// </summary>
    /// <param name="algorithm">The hash function.</param>
    /// <param name="signature">The received signature, in upper- or lower-case hex, with <paramref name="prefix"/> in front when one is given.</param>
    /// <param name="payload">The signed bytes exactly as received, such as the raw request body.</param>
    /// <param name="key">The shared secret.</param>
    /// <param name="prefix">Text in front of the hex that must be present, such as <c>"sha256="</c>; matched case-insensitively.</param>
    /// <returns>
    /// <see langword="true"/> if the signature matches; otherwise, <see langword="false"/>, also when it is missing,
    /// lacks the prefix, or is not valid hex.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> or <paramref name="key"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="algorithm"/> is not a defined value.</exception>
    public static bool IsValidHexSignature(
        HmacAlgorithm algorithm,
        string? signature,
        byte[] payload,
        byte[] key,
        string? prefix = null)
    {
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentNullException.ThrowIfNull(key);

        var expected = ComputeHash(algorithm, payload, key);

        if (signature is null)
        {
            return false;
        }

        var hex = signature.Trim();

        if (!string.IsNullOrEmpty(prefix))
        {
            if (!hex.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            hex = hex.Substring(prefix!.Length);
        }

        return TryParseHex(hex, out var actual) &&
               FixedTimeEquals(expected, actual);
    }

    /// <summary>
    /// Checks a hex signature against the HMAC of a text payload with a text key, both encoded as UTF-8.
    /// </summary>
    /// <param name="algorithm">The hash function.</param>
    /// <param name="signature">The received signature, in upper- or lower-case hex, with <paramref name="prefix"/> in front when one is given.</param>
    /// <param name="payload">The signed text exactly as received, such as the raw request body.</param>
    /// <param name="key">The shared secret.</param>
    /// <param name="prefix">Text in front of the hex that must be present, such as <c>"sha256="</c>; matched case-insensitively.</param>
    /// <returns>
    /// <see langword="true"/> if the signature matches; otherwise, <see langword="false"/>, also when it is missing,
    /// lacks the prefix, or is not valid hex.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="payload"/> or <paramref name="key"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="algorithm"/> is not a defined value.</exception>
    public static bool IsValidHexSignature(
        HmacAlgorithm algorithm,
        string? signature,
        string payload,
        string key,
        string? prefix = null)
    {
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentNullException.ThrowIfNull(key);

        return IsValidHexSignature(algorithm, signature, Encoding.UTF8.GetBytes(payload), Encoding.UTF8.GetBytes(key), prefix);
    }

#if NET
    [SuppressMessage("Security", "CA5350:Do Not Use Weak Cryptographic Algorithms", Justification = "HMAC-SHA1 is offered only to check signatures from senders that still use it.")]
    [SuppressMessage("Security", "S4790:Use a stronger hashing algorithm", Justification = "HMAC-SHA1 is offered only to check signatures from senders that still use it.")]
    private static byte[] ComputeHash(
        HmacAlgorithm algorithm,
        byte[] payload,
        byte[] key)
        => algorithm switch
        {
            HmacAlgorithm.Sha256 => HMACSHA256.HashData(key, payload),
            HmacAlgorithm.Sha384 => HMACSHA384.HashData(key, payload),
            HmacAlgorithm.Sha512 => HMACSHA512.HashData(key, payload),
            HmacAlgorithm.Sha1 => HMACSHA1.HashData(key, payload),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, message: null),
        };

    private static bool FixedTimeEquals(
        byte[] expected,
        byte[] actual)
        => CryptographicOperations.FixedTimeEquals(expected, actual);
#else
    [SuppressMessage("Security", "CA5350:Do Not Use Weak Cryptographic Algorithms", Justification = "HMAC-SHA1 is offered only to check signatures from senders that still use it.")]
    [SuppressMessage("Security", "S4790:Use a stronger hashing algorithm", Justification = "HMAC-SHA1 is offered only to check signatures from senders that still use it.")]
    private static byte[] ComputeHash(
        HmacAlgorithm algorithm,
        byte[] payload,
        byte[] key)
    {
        using HMAC hmac = algorithm switch
        {
            HmacAlgorithm.Sha256 => new HMACSHA256(key),
            HmacAlgorithm.Sha384 => new HMACSHA384(key),
            HmacAlgorithm.Sha512 => new HMACSHA512(key),
            HmacAlgorithm.Sha1 => new HMACSHA1(key),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, message: null),
        };
        return hmac.ComputeHash(payload);
    }

    private static bool FixedTimeEquals(
        byte[] expected,
        byte[] actual)
    {
        if (expected.Length != actual.Length)
        {
            return false;
        }

        var difference = 0;

        for (var i = 0; i < expected.Length; i++)
        {
            difference |= expected[i] ^ actual[i];
        }

        return difference == 0;
    }
#endif

    private static bool TryParseHex(
        string hex,
        out byte[] bytes)
    {
        bytes = Array.Empty<byte>();

        if (hex.Length == 0 || hex.Length % 2 != 0)
        {
            return false;
        }

        var result = new byte[hex.Length / 2];
        for (var i = 0; i < result.Length; i++)
        {
            var high = HexValue(hex[2 * i]);
            var low = HexValue(hex[(2 * i) + 1]);
            if (high < 0 || low < 0)
            {
                return false;
            }

            result[i] = (byte)((high << 4) | low);
        }

        bytes = result;
        return true;
    }

    private static int HexValue(char c)
        => c switch
        {
            >= '0' and <= '9' => c - '0',
            >= 'a' and <= 'f' => c - 'a' + 10,
            >= 'A' and <= 'F' => c - 'A' + 10,
            _ => -1,
        };

    private static string ToLowerHex(byte[] bytes)
    {
        var sb = new StringBuilder(bytes.Length * 2);

        foreach (var b in bytes)
        {
            sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
        }

        return sb.ToString();
    }
}