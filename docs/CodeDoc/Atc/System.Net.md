<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# System.Net

<br />

## HttpStatusCodeExtensions
Provides extension methods for the `System.Net.HttpStatusCode` enumeration.

>```csharp
>public static class HttpStatusCodeExtensions
>```

### Static Methods

#### IsClientError
>```csharp
>bool IsClientError(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Determines whether the HTTP status code indicates a client error (4xx range).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> <see langword="true" /> if the status code is between 400-499; otherwise, <see langword="false" />.
#### IsClientOrServerError
>```csharp
>bool IsClientOrServerError(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Determines whether the HTTP status code indicates either a client error or a server error (4xx or 5xx range).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> <see langword="true" /> if the status code is between 400-599; otherwise, <see langword="false" />.
#### IsInformational
>```csharp
>bool IsInformational(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Determines whether the HTTP status code is informational (1xx range).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> <see langword="true" /> if the status code is between 100-199; otherwise, <see langword="false" />.
#### IsRedirect
>```csharp
>bool IsRedirect(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Determines whether the HTTP status code indicates a redirect (3xx range).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> <see langword="true" /> if the status code is between 300-399; otherwise, <see langword="false" />.
#### IsServerError
>```csharp
>bool IsServerError(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Determines whether the HTTP status code indicates a server error (5xx range).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> <see langword="true" /> if the status code is between 500-599; otherwise, <see langword="false" />.
#### IsSuccessful
>```csharp
>bool IsSuccessful(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Determines whether the HTTP status code indicates success (2xx range).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> <see langword="true" /> if the status code is between 200-299; otherwise, <see langword="false" />.
#### IsTransient
>```csharp
>bool IsTransient(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Determines whether the HTTP status code reports a temporary failure, so the same request may succeed if it is sent again later: 408 Request Timeout, 429 Too Many Requests, 500 Internal Server Error, 502 Bad Gateway, 503 Service Unavailable or 504 Gateway Timeout.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> <see langword="true" /> if retrying the request may succeed; otherwise, <see langword="false" />.
#### ToEnumName
>```csharp
>string ToEnumName(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Gets a stable C# identifier for the HTTP status code: the `System.Net.HttpStatusCode` member name, with one fixed name for the codes that have aliases, and `Status{code}` for a code that is not a member.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> An identifier such as `OK`, `NotFound`, `Found` or `Status499`.
>
><b>Remarks:</b> `System.Enum.ToString` picks any one of the aliases for 300, 301, 302, 303, 307 and 422; this method always gives `MultipleChoices`, `MovedPermanently`, `Found`, `SeeOther`, `TemporaryRedirect` and `UnprocessableEntity`. A code the running framework does not define (e.g. 499, or 429 on .NET Standard 2.0) becomes `Status499`.
#### ToNormalizedString
>```csharp
>string ToNormalizedString(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Converts the HTTP status code to a normalized string representation.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> A normalized string representation of the HTTP status code (e.g., "Ok" instead of "OK").
#### ToStatusCodesConstant
>```csharp
>string ToStatusCodesConstant(this HttpStatusCode httpStatusCode)
>```
><b>Summary:</b> Converts the HTTP status code to a status codes constant name format.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`httpStatusCode`&nbsp;&nbsp;-&nbsp;&nbsp;The HTTP status code to convert.<br />
>
><b>Returns:</b> A string in the format "Status{code}{name}" (e.g., "Status200OK").

<br />

## IPAddressExtensions
Extensions for `System.Net.IPAddress` that tell local addresses from addresses on the internet.

>```csharp
>public static class IPAddressExtensions
>```

### Static Methods

#### IsPrivate
>```csharp
>bool IsPrivate(this IPAddress address)
>```
><b>Summary:</b> Determines whether the address is in a private range: `10.0.0.0/8`, `172.16.0.0/12` or `192.168.0.0/16` (RFC 1918), or an IPv6 unique local address `fc00::/7` (RFC 4193).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`address`&nbsp;&nbsp;-&nbsp;&nbsp;The address to classify; an IPv4 address mapped to IPv6 is treated as IPv4.<br />
>
><b>Returns:</b> <see langword="true" /> if the address is private; otherwise, <see langword="false" />.
#### IsRemoteAddress
>```csharp
>bool IsRemoteAddress(this IPAddress address)
>```
><b>Summary:</b> Determines whether the address belongs to a single machine outside the local network.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`address`&nbsp;&nbsp;-&nbsp;&nbsp;The address to classify; an IPv4 address mapped to IPv6 is treated as IPv4.<br />
>
><b>Returns:</b> <see langword="true" /> if the address is remote; otherwise, <see langword="false" />.
>
><b>Remarks:</b> These are not remote: the "this network" range `0.0.0.0/8` and `::`, loopback, link-local (`169.254.0.0/16`, `fe80::/10`), private (see `System.Net.IPAddressExtensions.IsPrivate(System.Net.IPAddress)`), carrier-grade NAT shared space (`100.64.0.0/10`), multicast (`224.0.0.0/4`, `ff00::/8`), the reserved range `240.0.0.0/4` including the broadcast address `255.255.255.255`, and IPv6 site-local `fec0::/10`.
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
