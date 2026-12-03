// ReSharper disable once CheckNamespace
namespace System.Security.Claims;

/// <summary>
/// Provides extension methods for the <see cref="ClaimsPrincipal"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ClaimsPrincipalExtensions
{
    /// <param name="principal">The claims principal to extract the identity from.</param>
    extension(ClaimsPrincipal principal)
    {
        /// <summary>
        /// Retrieves the user's object identifier, typically from a Microsoft Entra ID token: the
        /// <c>http://schemas.microsoft.com/identity/claims/objectidentifier</c> claim, falling back to the
        /// short <c>oid</c> claim that a token keeps when inbound claim mapping is turned off.
        /// </summary>
        /// <returns>The object identifier if found and not empty; otherwise, <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="principal"/> is <see langword="null"/>.</exception>
        [SuppressMessage("Minor Code Smell", "S4834:Controlling permissions is security-sensitive", Justification = "OK.")]
        [SuppressMessage("Encryption of Sensitive Data", "S5332:Using clear-text protocols is security-sensitive", Justification = "OK.")]
        public string? GetIdentity()
        {
            if (principal is null)
            {
                throw new ArgumentNullException(nameof(principal));
            }

            return FirstValue(principal, "http://schemas.microsoft.com/identity/claims/objectidentifier") ??
                   FirstValue(principal, "oid");
        }

        /// <summary>
        /// Retrieves the user's object identifier as a <see cref="Guid"/>, read as <see cref="GetIdentity(ClaimsPrincipal)"/> does.
        /// </summary>
        /// <returns>The object identifier, or <see langword="null"/> when the claim is missing or not a GUID.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="principal"/> is <see langword="null"/>.</exception>
        public Guid? GetObjectId()
            => Guid.TryParse(principal.GetIdentity(), out var objectId)
                ? objectId
                : null;

        /// <summary>
        /// Retrieves the display name of the user from the <c>name</c> claim, e.g. "Jane Doe" in a Microsoft Entra ID token.
        /// </summary>
        /// <returns>The display name if the claim is present and not empty; otherwise, <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="principal"/> is <see langword="null"/>.</exception>
        public string? GetDisplayName()
        {
            if (principal is null)
            {
                throw new ArgumentNullException(nameof(principal));
            }

            return FirstValue(principal, "name");
        }

        /// <summary>
        /// Retrieves the username (sign-in name) of the user from <see cref="ClaimTypes.Name"/>, falling back to the
        /// <c>preferred_username</c> claim that Microsoft Entra ID v2 tokens use when claim types are not mapped.
        /// </summary>
        /// <returns>The username if found; otherwise, <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="principal"/> is <see langword="null"/>.</exception>
        public string? GetUsername()
        {
            if (principal is null)
            {
                throw new ArgumentNullException(nameof(principal));
            }

            return FirstValue(principal, ClaimTypes.Name) ??
                   FirstValue(principal, "preferred_username");
        }

        /// <summary>
        /// Retrieves the email address of the user from <see cref="ClaimTypes.Email"/>, then the <c>email</c> claim,
        /// and finally the username when that is an email address (as it usually is in Microsoft Entra ID).
        /// </summary>
        /// <returns>The email address if found; otherwise, <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="principal"/> is <see langword="null"/>.</exception>
        public string? GetEmail()
        {
            if (principal is null)
            {
                throw new ArgumentNullException(nameof(principal));
            }

            var email = FirstValue(principal, ClaimTypes.Email) ??
                        FirstValue(principal, "email");
            if (email is not null)
            {
                return email;
            }

            var username = principal.GetUsername();
            return username is not null && username.IsEmailAddress()
                ? username
                : null;
        }

        /// <summary>
        /// Retrieves the client (application) id of the app that obtained the token, from the <c>azp</c> claim
        /// (Microsoft Entra ID v2 tokens), falling back to the <c>appid</c> claim (v1 tokens).
        /// </summary>
        /// <returns>The application id if found; otherwise, <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="principal"/> is <see langword="null"/>.</exception>
        public string? GetAppId()
        {
            if (principal is null)
            {
                throw new ArgumentNullException(nameof(principal));
            }

            return FirstValue(principal, "azp") ??
                   FirstValue(principal, "appid");
        }
    }

    private static string? FirstValue(
        ClaimsPrincipal principal,
        string claimType)
    {
        var value = principal.FindFirst(claimType)?.Value;
        return string.IsNullOrEmpty(value)
            ? null
            : value;
    }
}