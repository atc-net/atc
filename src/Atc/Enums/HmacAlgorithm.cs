// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// The hash function of an HMAC signature, for <see cref="Atc.Helpers.HmacSignatureHelper"/>.
/// </summary>
public enum HmacAlgorithm
{
    /// <summary>
    /// HMAC-SHA256, the most common choice for webhook signatures.
    /// </summary>
    Sha256,

    /// <summary>
    /// HMAC-SHA384.
    /// </summary>
    Sha384,

    /// <summary>
    /// HMAC-SHA512.
    /// </summary>
    Sha512,

    /// <summary>
    /// HMAC-SHA1, still used by some older webhook senders; prefer SHA-256 for anything new.
    /// </summary>
    Sha1,
}