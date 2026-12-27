<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# System

<br />

## AppDomainExtensions
Extensions for the `System.AppDomain` class.

>```csharp
>public static class AppDomainExtensions
>```

### Static Methods

#### GetAllExportedTypes
>```csharp
>Type[] GetAllExportedTypes(this AppDomain appDomain)
>```
><b>Summary:</b> Gets all exported types from non-dynamic assemblies in the application domain.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>
><b>Returns:</b> An array of all exported types from non-dynamic assemblies.
#### GetAssemblyInformations
>```csharp
>AssemblyInformation[] GetAssemblyInformations(this AppDomain appDomain)
>```
><b>Summary:</b> Gets assembly information for all non-dynamic assemblies in the application domain.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>
><b>Returns:</b> An array of `Atc.Data.Models.AssemblyInformation` objects sorted by full name.
#### GetAssemblyInformationsByStartsWith
>```csharp
>AssemblyInformation[] GetAssemblyInformationsByStartsWith(this AppDomain appDomain, string value)
>```
><b>Summary:</b> Gets assembly information for assemblies whose full name starts with the specified value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The prefix to match against assembly full names.<br />
>
><b>Returns:</b> An array of `Atc.Data.Models.AssemblyInformation` for matching assemblies sorted by name.
#### GetAssemblyInformationsBySystem
>```csharp
>AssemblyInformation[] GetAssemblyInformationsBySystem(this AppDomain appDomain)
>```
><b>Summary:</b> Gets assembly information for system assemblies in the application domain.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>
><b>Returns:</b> An array of `Atc.Data.Models.AssemblyInformation` for system assemblies.
#### GetCustomAssemblies
>```csharp
>Assembly[] GetCustomAssemblies(this AppDomain appDomain)
>```
><b>Summary:</b> Gets the custom assemblies - excluding System, Microsoft etc.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>
><b>Returns:</b> The array of `System.Reflection.Assembly`.
#### GetExportedPropertyTypeByName
>```csharp
>Type GetExportedPropertyTypeByName(this AppDomain appDomain, string typeName, string propertyName)
>```
><b>Summary:</b> Gets the type of a specific property from an exported type by name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`typeName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the type containing the property.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`propertyName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the property whose type to retrieve.<br />
>
><b>Returns:</b> The property type if found; otherwise, null.
#### GetExportedTypeByName
>```csharp
>Type GetExportedTypeByName(this AppDomain appDomain, string typeName)
>```
><b>Summary:</b> Searches for an exported type by name across all non-dynamic assemblies in the application domain.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`typeName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the type to find.<br />
>
><b>Returns:</b> The type if found; otherwise, null.
#### TryLoadAssemblyIfNeeded
>```csharp
>bool TryLoadAssemblyIfNeeded(this AppDomain appDomain, string dllFileName)
>```
><b>Summary:</b> Attempts to load the specified assembly file if it is not already loaded in the application domain.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appDomain`&nbsp;&nbsp;-&nbsp;&nbsp;The application domain to search.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dllFileName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the assembly file (DLL) to load.<br />
>
><b>Returns:</b> <see langword="true" /> if the assembly was already loaded or successfully loaded; otherwise, <see langword="false" />.
>
><b>Remarks:</b> The assembly is loaded into memory without holding a direct reference to the file, avoiding file locking issues.

<br />

## ArgumentNullOrDefaultException
The exception that is thrown when an argument is null or contains the default value for its type.
><b>Remarks:</b> This exception is useful when validating method parameters that should not be null or their type's default value (e.g., 0 for int, Guid.Empty for Guid, etc.).

>```csharp
>public class ArgumentNullOrDefaultException : ArgumentException, ISerializable
>```


<br />

## ArgumentNullOrDefaultPropertyException
The exception that is thrown when a property argument is null or contains the default value for its type.
><b>Remarks:</b> This exception is useful when validating property values that should not be null or their type's default value (e.g., 0 for int, Guid.Empty for Guid, etc.).

>```csharp
>public class ArgumentNullOrDefaultPropertyException : ArgumentException, ISerializable
>```


<br />

## ArgumentNullPropertyException
The exception that is thrown when a null argument is passed to a property.
><b>Remarks:</b> This exception is specifically designed for validating property setter arguments rather than method parameters.

>```csharp
>public class ArgumentNullPropertyException : ArgumentException, ISerializable
>```


<br />

## ArgumentPropertyException
The exception that is thrown when a property argument value does not fall within the expected range.
><b>Remarks:</b> This exception is similar to `System.ArgumentException`, but is specifically designed for validating property values rather than method parameters.

>```csharp
>public class ArgumentPropertyException : ArgumentException, ISerializable
>```


<br />

## ArgumentPropertyNullException
The exception that is thrown when a property argument is null.
><b>Remarks:</b> This exception is similar to `System.ArgumentNullException`, but is specifically designed for validating property values rather than method parameters. It inherits from `System.ArgumentException` to maintain consistency with standard .NET exception hierarchy.

>```csharp
>public class ArgumentPropertyNullException : ArgumentException, ISerializable
>```


<br />

## ArrayExtensions
Extensions for the `System.Array` class.

>```csharp
>public static class ArrayExtensions
>```

### Static Methods

#### RemoveDuplicates
>```csharp
>Array RemoveDuplicates(this Array array)
>```
><b>Summary:</b> Removes duplicate elements from the array.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`array`&nbsp;&nbsp;-&nbsp;&nbsp;The array to process.<br />
>
><b>Returns:</b> An array with duplicate elements removed.
#### ToArray
>```csharp
>Array ToArray(this Array array, SortDirectionType sortDirectionType = None, bool removeDuplicates = False)
>```
><b>Summary:</b> Converts the array to a sorted array, optionally removing duplicates.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`array`&nbsp;&nbsp;-&nbsp;&nbsp;The array to process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sortDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The sort direction (None, Ascending, or Descending).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`removeDuplicates`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , removes duplicate elements.<br />
>
><b>Returns:</b> A new array with the specified sorting and duplicate removal applied.
#### ToList
>```csharp
>List<string> ToList(this Array array, SortDirectionType sortDirectionType = None, bool removeDuplicates = False)
>```
><b>Summary:</b> Converts the array to a list of strings, optionally sorting and removing duplicates.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`array`&nbsp;&nbsp;-&nbsp;&nbsp;The array to process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sortDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The sort direction (None, Ascending, or Descending).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`removeDuplicates`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , removes duplicate elements.<br />
>
><b>Returns:</b> A list of strings with the specified sorting and duplicate removal applied.

<br />

## BooleanExtensions
Extensions for the `System.Boolean` class.

>```csharp
>public static class BooleanExtensions
>```

### Static Methods

#### HasNoValue
>```csharp
>bool HasNoValue(this bool? source)
>```
><b>Summary:</b> Determines if the nullable boolean does not have a value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The nullable boolean source.<br />
>
><b>Returns:</b> <see langword="true" /> if the source does not have a value; otherwise, <see langword="false" />.
#### HasNoValueOrFalse
>```csharp
>bool HasNoValueOrFalse(this bool? source)
>```
><b>Summary:</b> Determines if the nullable boolean does not have a value or is false.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The nullable boolean source.<br />
>
><b>Returns:</b> <see langword="true" /> if the source does not have a value or is false; otherwise, <see langword="false" />.
#### HasNoValueOrTrue
>```csharp
>bool HasNoValueOrTrue(this bool? source)
>```
><b>Summary:</b> Determines if the nullable boolean does not have a value or is true.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The nullable boolean source.<br />
>
><b>Returns:</b> <see langword="true" /> if the source does not have a value or is true; otherwise, <see langword="false" />.
#### HasValueAndFalse
>```csharp
>bool HasValueAndFalse(this bool? source)
>```
><b>Summary:</b> Determines if the nullable boolean has a value and it is false.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The nullable boolean source.<br />
>
><b>Returns:</b> <see langword="true" /> if the source has a value and it is false; otherwise, <see langword="false" />.
#### HasValueAndTrue
>```csharp
>bool HasValueAndTrue(this bool? source)
>```
><b>Summary:</b> Determines if the nullable boolean has a value and it is true.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The nullable boolean source.<br />
>
><b>Returns:</b> <see langword="true" /> if the source has a value and it is true; otherwise, <see langword="false" />.
#### IsEqual
>```csharp
>bool IsEqual(this bool? a, bool? b)
>```
><b>Summary:</b> Determines whether the specified nullable booleans are equal.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first nullable boolean.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second nullable boolean.<br />
>
><b>Returns:</b> <see langword="true" /> if both nullable booleans are equal; otherwise, <see langword="false" />.
#### ToInt
>```csharp
>int ToInt(this bool? source)
>```
><b>Summary:</b> Converts the nullable boolean to an integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The nullable boolean source.<br />
>
><b>Returns:</b> 1 if the source is true; otherwise, 0.
#### ToInt
>```csharp
>int ToInt(this bool source)
>```
><b>Summary:</b> Converts the boolean to an integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The boolean source.<br />
>
><b>Returns:</b> 1 if the source is true; otherwise, 0.
#### ToYesNoString
>```csharp
>string ToYesNoString(this bool source)
>```
><b>Summary:</b> Converts the boolean to a "Yes" or "No" string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The boolean source.<br />
>
><b>Returns:</b> "Yes" if the source is true; otherwise, "No".
#### ToYesNoType
>```csharp
>YesNoType ToYesNoType(this bool? source)
>```
><b>Summary:</b> Converts the nullable boolean to a `Atc.YesNoType`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The nullable boolean source.<br />
>
><b>Returns:</b> `Atc.YesNoType.Yes` if the source is true; `Atc.YesNoType.No` if the source is false; `Atc.YesNoType.None` if the source is null.
#### ToYesNoType
>```csharp
>YesNoType ToYesNoType(this bool source)
>```
><b>Summary:</b> Converts the boolean to a `Atc.YesNoType`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The boolean source.<br />
>
><b>Returns:</b> `Atc.YesNoType.Yes` if the source is true; otherwise, `Atc.YesNoType.No`.

<br />

## ByteExtensions
Extensions for the byte class.

>```csharp
>public static class ByteExtensions
>```

### Static Methods

#### Split
>```csharp
>IEnumerable<byte[]> Split(this IEnumerable<byte> source, byte splitByte)
>```
><b>Summary:</b> Splits a byte sequence by a specific byte delimiter into multiple byte arrays.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte sequence to split.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`splitByte`&nbsp;&nbsp;-&nbsp;&nbsp;The delimiter byte to split on.<br />
>
><b>Returns:</b> An enumerable sequence of byte arrays, split at each occurrence of the delimiter byte.
#### TakeBytes
>```csharp
>byte[] TakeBytes(this byte[] value, int startPosition = 0, int length = 0)
>```
><b>Summary:</b> Extracts a subset of bytes from the byte array starting at the specified position.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte array.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startPosition`&nbsp;&nbsp;-&nbsp;&nbsp;The zero-based starting position.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`length`&nbsp;&nbsp;-&nbsp;&nbsp;The number of bytes to extract.<br />
>
><b>Returns:</b> A byte array containing the extracted bytes, or an empty array if the range is invalid.
#### TakeBytesAndConvertToInt
>```csharp
>int TakeBytesAndConvertToInt(this byte[] value, int startPosition = 0, int length = 0)
>```
><b>Summary:</b> Extracts bytes from the array and converts them to a 32-bit integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte array.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startPosition`&nbsp;&nbsp;-&nbsp;&nbsp;The zero-based starting position.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`length`&nbsp;&nbsp;-&nbsp;&nbsp;The number of bytes to extract (must not exceed 4 bytes).<br />
>
><b>Returns:</b> The converted integer value, or -1 if the conversion fails or the length exceeds 4 bytes.
#### TakeBytesAndConvertToLong
>```csharp
>long TakeBytesAndConvertToLong(this byte[] value, int startPosition = 0, int length = 0)
>```
><b>Summary:</b> Extracts bytes from the array and converts them to a 64-bit integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte array.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startPosition`&nbsp;&nbsp;-&nbsp;&nbsp;The zero-based starting position.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`length`&nbsp;&nbsp;-&nbsp;&nbsp;The number of bytes to extract (must not exceed 8 bytes).<br />
>
><b>Returns:</b> The converted long value, or -1 if the conversion fails or the length exceeds 8 bytes.
#### TakeRemainingBytes
>```csharp
>byte[] TakeRemainingBytes(this byte[] value, int startPosition = 0)
>```
><b>Summary:</b> Extracts all remaining bytes from the array starting at the specified position.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte array.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startPosition`&nbsp;&nbsp;-&nbsp;&nbsp;The zero-based starting position.<br />
>
><b>Returns:</b> A byte array containing all bytes from the start position to the end, or an empty array if the position is invalid.
#### ToHex
>```csharp
>string ToHex(this byte[] value, string separator = null, bool showHexSign = False)
>```
><b>Summary:</b> Converts a byte array to its hexadecimal string representation. Examples: <code>{ 0x1A, 0x2B, 0x3C }.ToHex() // Gives: "1A2B3C"</code><code>{ 0x1A, 0x2B, 0x3C }.ToHex("-") // Gives: "1A-2B-3C"</code><code>{ 0x1A, 0x2B, 0x3C }.ToHex("-", true) // Gives: "0x1A-0x2B-0x3C"</code><code>{ 0x1A, 0x2B, 0x3C }.ToHex(", ", true) // Gives: "0x1A, 0x2B, 0x3C"</code>
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte array.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`separator`&nbsp;&nbsp;-&nbsp;&nbsp;An optional character used to separate the hexadecimal values. If not provided, there will be no separator between values.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`showHexSign`&nbsp;&nbsp;-&nbsp;&nbsp;A flag indicating whether to prepend each hexadecimal value with '0x'. Defaults to false.<br />
>
><b>Returns:</b> A string representation of the byte array in hexadecimal format.
>
><b>Code example:</b>
>```csharp
> Here are several examples of using the ToHex method:
> 
> byte[] exampleBytes = { 0x1A, 0x2B, 0x3C };
>
> // Example without separator
> Console.WriteLine(exampleBytes.ToHex()); // Outputs: 1A2B3C
>
> // Example with separator
> Console.WriteLine(exampleBytes.ToHex("-")); // Outputs: 1A-2B-3C
>
> // Example with separator and hex sign
> Console.WriteLine(exampleBytes.ToHex("-", true)); // Outputs: 0x1A-0x2B-0x3C
>
> // Example with separator and hex sign - Note: Same as exampleBytes.ToHexWithPrefix()
> Console.WriteLine(exampleBytes.ToHex(", ", true)); // Outputs: 0x1A, 0x2B, 0x3C
>```
#### ToHexWithPrefix
>```csharp
>string ToHexWithPrefix(this byte[] value)
>```
><b>Summary:</b> Converts a byte array to its hexadecimal string representation with a '0x' prefix for each byte and separated with ', '. Examples: <code>{ 0x1A, 0x2B, 0x3C }.ToHexWithPrefix() // Gives: "0x1A, 0x2B, 0x3C"</code>
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte array.<br />
>
><b>Returns:</b> A string representation of the byte array in hexadecimal format, prefixed with '0x' for each byte and separated with ', '.
>
><b>Code example:</b>
>```csharp
>byte[] exampleBytes = { 0x1A, 0x2B, 0x3C };
>string hex = ToHexWithPrefix(exampleBytes);
>Console.WriteLine(hex); // Outputs: 0x1A, 0x2B, 0x3C
>```
#### ToSha256
>```csharp
>byte[] ToSha256(this byte[] value)
>```
><b>Summary:</b> Computes the SHA-256 hash of the bytes, for example to fingerprint a file or detect a changed payload.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The source byte array.<br />
>
><b>Returns:</b> The 32-byte hash.

<br />

## ByteSizeExtensions

>```csharp
>public static class ByteSizeExtensions
>```

### Static Methods

#### Bytes
>```csharp
>ByteSize Bytes(this decimal value)
>```
><b>Summary:</b> Returns an instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The size in bytes.<br />
>
><b>Returns:</b> An instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
#### Bytes
>```csharp
>ByteSize Bytes(this double value)
>```
><b>Summary:</b> Returns an instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The size in bytes.<br />
>
><b>Returns:</b> An instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
#### Bytes
>```csharp
>ByteSize Bytes(this float value)
>```
><b>Summary:</b> Returns an instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The size in bytes.<br />
>
><b>Returns:</b> An instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
#### Bytes
>```csharp
>ByteSize Bytes(this int value)
>```
><b>Summary:</b> Returns an instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The size in bytes.<br />
>
><b>Returns:</b> An instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
#### Bytes
>```csharp
>ByteSize Bytes(this uint value)
>```
><b>Summary:</b> Returns an instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The size in bytes.<br />
>
><b>Returns:</b> An instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
#### Bytes
>```csharp
>ByteSize Bytes(this long value)
>```
><b>Summary:</b> Returns an instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The size in bytes.<br />
>
><b>Returns:</b> An instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
#### Bytes
>```csharp
>ByteSize Bytes(this ulong value)
>```
><b>Summary:</b> Returns an instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The size in bytes.<br />
>
><b>Returns:</b> An instance of `Atc.Units.DigitalInformation.ByteSize` that represents the specified size.

<br />

## CertificateValidationException
The exception that is thrown when a certificate is not valid or fails validation.

>```csharp
>public class CertificateValidationException : Exception, ISerializable
>```


<br />

## CharExtensions
Extensions for the `System.Char` type.

>```csharp
>public static class CharExtensions
>```

### Static Methods

#### IsAscii
>```csharp
>bool IsAscii(this char value)
>```
><b>Summary:</b> Determines whether the specified character is an ASCII character.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The character to check.<br />
>
><b>Returns:</b> <see langword="true" /> if the character value is less than or equal to 127 (ASCII range); otherwise, <see langword="false" />.
#### IsAsciiDigit
>```csharp
>bool IsAsciiDigit(this char value)
>```
><b>Summary:</b> Determines whether the specified character is an ASCII decimal digit (0–9).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The character to check.<br />
>
><b>Returns:</b> <see langword="true" /> if the character is a digit 0 through 9; otherwise, <see langword="false" />.
#### IsAsciiLetter
>```csharp
>bool IsAsciiLetter(this char value)
>```
><b>Summary:</b> Determines whether the specified character is an ASCII letter (A–Z or a–z).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The character to check.<br />
>
><b>Returns:</b> <see langword="true" /> if the character is an ASCII letter; otherwise, <see langword="false" />.
#### IsHexDigit
>```csharp
>bool IsHexDigit(this char value)
>```
><b>Summary:</b> Determines whether the specified character is a hexadecimal digit (0–9, A–F, a–f).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The character to check.<br />
>
><b>Returns:</b> <see langword="true" /> if the character is a valid hexadecimal digit; otherwise, <see langword="false" />.
#### IsVowel
>```csharp
>bool IsVowel(this char value)
>```
><b>Summary:</b> Determines whether the specified character is an ASCII vowel (A, E, I, O, U — case-insensitive).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The character to check.<br />
>
><b>Returns:</b> <see langword="true" /> if the character is one of A, E, I, O, U (upper or lower case); otherwise, <see langword="false" />.

<br />

## ConfigurationException
The exception that is thrown when a configuration error occurs, such as missing or invalid configuration settings.

>```csharp
>public class ConfigurationException : Exception, ISerializable
>```

### Static Methods

#### ThrowIfInvalid
>```csharp
>void ThrowIfInvalid(bool condition, string section, string key)
>```
><b>Summary:</b> Throws a `System.ConfigurationException` if `condition` is <see langword="true" />.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`condition`&nbsp;&nbsp;-&nbsp;&nbsp;The condition that indicates the configuration value is invalid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`section`&nbsp;&nbsp;-&nbsp;&nbsp;The configuration section name.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The configuration key name.<br />
#### ThrowIfMissing
>```csharp
>void ThrowIfMissing(string value, string section, string key)
>```
><b>Summary:</b> Throws a `System.ConfigurationException` if `value` is <see langword="null" /> or empty.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The configuration value to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`section`&nbsp;&nbsp;-&nbsp;&nbsp;The configuration section name.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The configuration key name.<br />

<br />

## DateOnlyExtensions
Extensions for the `System.DateOnly` struct.

>```csharp
>public static class DateOnlyExtensions
>```

### Static Methods

#### EndOfMonth
>```csharp
>DateOnly EndOfMonth(this DateOnly date)
>```
><b>Summary:</b> Returns the last day of the month that contains the date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date to calculate from.<br />
>
><b>Returns:</b> The last day of the month of `date`.
#### EndOfWeek
>```csharp
>DateOnly EndOfWeek(this DateOnly date, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns the last day of the week that contains the date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date to calculate from.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> The day six days after `System.DateOnlyExtensions.StartOfWeek(System.DateOnly,System.DayOfWeek)`.
#### EndOfYear
>```csharp
>DateOnly EndOfYear(this DateOnly date)
>```
><b>Summary:</b> Returns the last day of the year that contains the date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date to calculate from.<br />
>
><b>Returns:</b> 31 December of the year of `date`.
#### SplitIntoPeriods
>```csharp
>IReadOnlyList<ValueTuple<DateOnly, DateOnly>> SplitIntoPeriods(this DateOnly date, DateOnly to, int maxMonths)
>```
><b>Summary:</b> Splits the range from the date up to `to` into consecutive periods of at most `maxMonths` months, for example to stay within an API's maximum request period.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date to calculate from.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`to`&nbsp;&nbsp;-&nbsp;&nbsp;The end of the range (exclusive).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxMonths`&nbsp;&nbsp;-&nbsp;&nbsp;The longest period, in months.<br />
>
><b>Returns:</b> The periods in order; empty when `to` is not after the date.
>
><b>Remarks:</b> Each period is half-open: it includes its `From` and excludes its `To`, which is the next period's `From`. The last period ends at `to`.<br>Period boundaries are counted from the date itself, so a month-end start keeps landing on month ends: from 31 January in one-month periods, the boundaries are 28 (or 29) February, 31 March, 30 April, and so on.
#### StartOfMonth
>```csharp
>DateOnly StartOfMonth(this DateOnly date)
>```
><b>Summary:</b> Returns the first day of the month that contains the date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date to calculate from.<br />
>
><b>Returns:</b> The 1st of the month of `date`.
#### StartOfWeek
>```csharp
>DateOnly StartOfWeek(this DateOnly date, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns the first day of the week that contains the date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date to calculate from.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> The most recent `firstDayOfWeek` on or before `date`.
#### StartOfYear
>```csharp
>DateOnly StartOfYear(this DateOnly date)
>```
><b>Summary:</b> Returns the first day of the year that contains the date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date to calculate from.<br />
>
><b>Returns:</b> 1 January of the year of `date`.

<br />

## DateTimeExtensions
Extensions for the `System.DateTime` class.

>```csharp
>public static class DateTimeExtensions
>```

### Static Methods

#### CeilingTo
>```csharp
>DateTime CeilingTo(this DateTime dateTime, TimeSpan interval)
>```
><b>Summary:</b> Rounds the date and time up to a whole multiple of `interval`; a value already on a multiple is returned unchanged. The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`interval`&nbsp;&nbsp;-&nbsp;&nbsp;The bucket length.<br />
>
><b>Returns:</b> The end of the bucket that contains `dateTime`, or `dateTime` when it is on a bucket boundary.
>
><b>Remarks:</b> Buckets are counted from `System.DateTime.MinValue`, as in `System.DateTimeExtensions.FloorTo(System.DateTime,System.TimeSpan)`.
#### DateTimeDiff
>```csharp
>double DateTimeDiff(this DateTime startDate, DateTime endDate, DateTimeDiffCompareType howToCompare)
>```
><b>Summary:</b> Find the diff between to DateTimes.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;The start date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endDate`&nbsp;&nbsp;-&nbsp;&nbsp;The end date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`howToCompare`&nbsp;&nbsp;-&nbsp;&nbsp;The how to compare.<br />
>
><b>Returns:</b> The number between start date and end date, depend on the DiffCompareType.
#### EndOfDay
>```csharp
>DateTime EndOfDay(this DateTime dateTime)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to the very end of the same day (23:59:59.9999999). The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> The last representable tick of `dateTime`'s date.
#### EndOfMonth
>```csharp
>DateTime EndOfMonth(this DateTime dateTime)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to the last tick of the last day of the same month.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> The last representable tick of the last day of the month containing `dateTime`.
#### EndOfWeek
>```csharp
>DateTime EndOfWeek(this DateTime dateTime, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to the last tick of the last day of the week that contains the date. The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> The last representable tick of the week containing `dateTime`.
#### EndOfYear
>```csharp
>DateTime EndOfYear(this DateTime dateTime)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to the last tick of 31 December of the same year. The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> The last representable tick of the year containing `dateTime`.
#### FloorTo
>```csharp
>DateTime FloorTo(this DateTime dateTime, TimeSpan interval)
>```
><b>Summary:</b> Rounds the date and time down to a whole multiple of `interval`, for example to the start of its 15-minute or 1-hour bucket. The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`interval`&nbsp;&nbsp;-&nbsp;&nbsp;The bucket length.<br />
>
><b>Returns:</b> The start of the bucket that contains `dateTime`.
>
><b>Remarks:</b> Buckets are counted from `System.DateTime.MinValue`, so an interval that divides a day (such as 15 minutes, 1 hour or 6 hours) aligns with midnight, and a 7-day interval starts on a Monday.
#### GetPrettyTimeDiff
>```csharp
>string GetPrettyTimeDiff(this DateTime startDate, int decimalPrecision = 3)
>```
><b>Summary:</b> Gets the pretty time difference.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;The start date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal precision.<br />
#### GetPrettyTimeDiff
>```csharp
>string GetPrettyTimeDiff(this DateTime startDate, DateTime endDate, int decimalPrecision = 3)
>```
><b>Summary:</b> Gets the pretty time difference.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;The start date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endDate`&nbsp;&nbsp;-&nbsp;&nbsp;The end date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal precision.<br />
#### GetWeekNumber
>```csharp
>int GetWeekNumber(this DateTime date)
>```
><b>Summary:</b> Gets the ISO 8601 week number from a given date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The week number from the given date.
>
><b>Remarks:</b> The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday, so the last days of December can be in week 1, and the first days of January in week 52 or 53. Use `GetWeekYear`, not `System.DateTime.Year`, for the year of the week. Some cultures, such as en-US, number weeks by other rules. For those, call `System.Globalization.Calendar.GetWeekOfYear(System.DateTime,System.Globalization.CalendarWeekRule,System.DayOfWeek)` on the calendar of the culture with its `System.Globalization.DateTimeFormatInfo.CalendarWeekRule` and `System.Globalization.DateTimeFormatInfo.FirstDayOfWeek`. Do not do that for cultures that use `System.Globalization.CalendarWeekRule.FirstFourDayWeek` and Monday, such as da-DK: it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
#### GetWeekNumberUi
>```csharp
>int GetWeekNumberUi(this DateTime date)
>```
><b>Summary:</b> Gets the ISO 8601 week number from a given date. Use this variant when rendering the week number for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The week number from the given date.
>
><b>Remarks:</b> The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday, so the last days of December can be in week 1, and the first days of January in week 52 or 53. Use `GetWeekYear`, not `System.DateTime.Year`, for the year of the week. Some cultures, such as en-US, number weeks by other rules. For those, call `System.Globalization.Calendar.GetWeekOfYear(System.DateTime,System.Globalization.CalendarWeekRule,System.DayOfWeek)` on the calendar of the culture with its `System.Globalization.DateTimeFormatInfo.CalendarWeekRule` and `System.Globalization.DateTimeFormatInfo.FirstDayOfWeek`. Do not do that for cultures that use `System.Globalization.CalendarWeekRule.FirstFourDayWeek` and Monday, such as da-DK: it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
#### GetWeekYear
>```csharp
>int GetWeekYear(this DateTime date)
>```
><b>Summary:</b> Gets the ISO 8601 week-numbering year: the year that the week of a given date belongs to.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The Gregorian year that contains the Thursday of the week.
>
><b>Remarks:</b> This differs from `System.DateTime.Year` for some days around New Year: 30 December 2025 is in week 1 of 2026. Use it together with `GetWeekNumber`, for example to group by week or to find the first day of the week.
#### IsBetween
>```csharp
>bool IsBetween(this DateTime date, DateTime startDate, DateTime endDate)
>```
><b>Summary:</b> Returns true if the date is between or equal to one of the two values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;Start date to check for.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endDate`&nbsp;&nbsp;-&nbsp;&nbsp;End date to check for.<br />
>
><b>Returns:</b> boolean value indicating if the date is between or equal to one of the two values.
#### IsWeekend
>```csharp
>bool IsWeekend(this DateTime dateTime)
>```
><b>Summary:</b> Determines whether the specified date falls on a Saturday or Sunday.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> <see langword="true" /> if the day of the week is `System.DayOfWeek.Saturday` or `System.DayOfWeek.Sunday`; otherwise, <see langword="false" />.
#### StartOfDay
>```csharp
>DateTime StartOfDay(this DateTime dateTime)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to the very start of the same day (00:00:00.000). The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> Midnight at the start of `dateTime`'s date.
#### StartOfMonth
>```csharp
>DateTime StartOfMonth(this DateTime dateTime)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to the first day of the same month at midnight (00:00:00.000).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> The first day of the month containing `dateTime`.
#### StartOfWeek
>```csharp
>DateTime StartOfWeek(this DateTime dateTime, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to midnight on the first day of the week that contains the date. The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> Midnight on the most recent `firstDayOfWeek` on or before `dateTime`'s date.
#### StartOfYear
>```csharp
>DateTime StartOfYear(this DateTime dateTime)
>```
><b>Summary:</b> Returns a new `System.DateTime` set to midnight on 1 January of the same year. The `System.DateTime.Kind` of the result matches the input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> The first day of the year containing `dateTime`.
#### ToIso8601Date
>```csharp
>string ToIso8601Date(this DateTime dateTime)
>```
><b>Summary:</b> To the iso8601 date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Code example:</b>
>```csharp
>string isoDate = DateTime.UtcNow.ToIso8601Date();
>```
#### ToIso8601UtcDate
>```csharp
>string ToIso8601UtcDate(this DateTime dateTime)
>```
><b>Summary:</b> To the iso8601 UTC date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
#### ToLongDateString
>```csharp
>string ToLongDateString(this DateTime dateTime, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the long date pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long date pattern of the provided DateTimeFormatInfo.
#### ToLongDateStringUi
>```csharp
>string ToLongDateStringUi(this DateTime dateTime)
>```
><b>Summary:</b> Converts a DateTime to a string using the long date pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long date pattern of the current UI culture.
#### ToLongDateStringUsingSpecificCulture
>```csharp
>string ToLongDateStringUsingSpecificCulture(this DateTime dateTime, CultureInfo cultureInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the long date pattern of a specific culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture whose date format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long date pattern of the specified culture.
#### ToLongTimeString
>```csharp
>string ToLongTimeString(this DateTime dateTime, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the long time pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long time pattern of the provided DateTimeFormatInfo.
#### ToLongTimeStringUi
>```csharp
>string ToLongTimeStringUi(this DateTime dateTime)
>```
><b>Summary:</b> Converts a DateTime to a string using the long time pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long time pattern of the current UI culture.
#### ToLongTimeStringUsingSpecificCulture
>```csharp
>string ToLongTimeStringUsingSpecificCulture(this DateTime dateTime, CultureInfo cultureInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the long time pattern of a specific culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture whose time format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long time pattern of the specified culture.
#### ToShortDateString
>```csharp
>string ToShortDateString(this DateTime dateTime, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the short date pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short date pattern of the provided DateTimeFormatInfo.
#### ToShortDateStringUi
>```csharp
>string ToShortDateStringUi(this DateTime dateTime)
>```
><b>Summary:</b> Converts a DateTime to a string using the short date pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short date pattern of the current UI culture.
#### ToShortDateStringUsingSpecificCulture
>```csharp
>string ToShortDateStringUsingSpecificCulture(this DateTime dateTime, CultureInfo cultureInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the short date pattern of a specific culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture whose date format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short date pattern of the specified culture.
#### ToShortTimeString
>```csharp
>string ToShortTimeString(this DateTime dateTime, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the short time pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short time pattern of the provided DateTimeFormatInfo.
#### ToShortTimeStringUi
>```csharp
>string ToShortTimeStringUi(this DateTime dateTime)
>```
><b>Summary:</b> Converts a DateTime to a string using the short time pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short time pattern of the current UI culture.
#### ToShortTimeStringUsingSpecificCulture
>```csharp
>string ToShortTimeStringUsingSpecificCulture(this DateTime dateTime, CultureInfo cultureInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the short time pattern of a specific culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The date time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture whose time format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short time pattern of the specified culture.

<br />

## DateTimeOffsetExtensions
Extensions for the `System.DateTimeOffset` class.

>```csharp
>public static class DateTimeOffsetExtensions
>```

### Static Methods

#### Add
>```csharp
>DateTimeOffset Add(this DateTimeOffset dateTimeOffset, Iso8601Duration duration, int count = 1, TimeZoneInfo timeZone = null)
>```
><b>Summary:</b> Adds an ISO 8601 duration, `count` times: the years and months first, then the days, then the time part.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`duration`&nbsp;&nbsp;-&nbsp;&nbsp;The duration to add; a negative duration goes back in time.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`count`&nbsp;&nbsp;-&nbsp;&nbsp;How many times to add the duration; 0 returns the value unchanged and a negative count subtracts.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar days count, or  to use the value's own offset.<br />
>
><b>Returns:</b> The resulting instant.
>
><b>Remarks:</b> The duration is multiplied before it is added, so `start.Add(P1M, 3)` from 31 January gives 30 April (in a leap year or not); adding `P1M` three times in a row would give 28 or 29 April. Use the count to step through a series, such as the start of each interval in a report.<br>Without `timeZone`, days are added in the value's own UTC offset, so a day is always 24 hours. With it, years, months and days move the local date in that zone and keep the local time of day, also across a daylight-saving change; a time that falls in the spring-forward gap moves forward. The time part is then added as elapsed time. The result has the zone's UTC offset.
#### CeilingTo
>```csharp
>DateTimeOffset CeilingTo(this DateTimeOffset dateTimeOffset, TimeSpan interval)
>```
><b>Summary:</b> Rounds the instant up to a whole multiple of `interval`, preserving the original `System.DateTimeOffset.Offset`; an instant already on a multiple is returned unchanged.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`interval`&nbsp;&nbsp;-&nbsp;&nbsp;The bucket length.<br />
>
><b>Returns:</b> The end of the bucket that contains the instant, or the instant itself when it is on a bucket boundary.
>
><b>Remarks:</b> Buckets are counted in UTC from `System.DateTime.MinValue`, as in `System.DateTimeOffsetExtensions.FloorTo(System.DateTimeOffset,System.TimeSpan)`.
#### DateTimeDiff
>```csharp
>double DateTimeDiff(this DateTimeOffset startDate, DateTimeOffset endDate, DateTimeDiffCompareType howToCompare)
>```
><b>Summary:</b> Find the diff between to DateTimes.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;The start date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endDate`&nbsp;&nbsp;-&nbsp;&nbsp;The end date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`howToCompare`&nbsp;&nbsp;-&nbsp;&nbsp;The how to compare.<br />
>
><b>Returns:</b> The number between start date and end date, depend on the DiffCompareType.
#### EndOfDay
>```csharp
>DateTimeOffset EndOfDay(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to the very end of the same day (23:59:59.9999999), preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The last representable tick of the date, with the same UTC offset.
#### EndOfMonth
>```csharp
>DateTimeOffset EndOfMonth(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to the last tick of the last day of the same month, preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The last representable tick of the month, with the same UTC offset.
#### EndOfWeek
>```csharp
>DateTimeOffset EndOfWeek(this DateTimeOffset dateTimeOffset, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to the last tick of the last day of the week that contains the date, preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> The last representable tick of the week, with the same UTC offset.
#### EndOfYear
>```csharp
>DateTimeOffset EndOfYear(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to the last tick of 31 December of the same year, preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The last representable tick of the year, with the same UTC offset.
#### FloorTo
>```csharp
>DateTimeOffset FloorTo(this DateTimeOffset dateTimeOffset, TimeSpan interval)
>```
><b>Summary:</b> Rounds the instant down to a whole multiple of `interval`, for example to the start of its 15-minute or 1-hour bucket, preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`interval`&nbsp;&nbsp;-&nbsp;&nbsp;The bucket length.<br />
>
><b>Returns:</b> The start of the bucket that contains the instant, with the same UTC offset.
>
><b>Remarks:</b> Buckets are counted in UTC from `System.DateTime.MinValue`, so the same instant always lands in the same bucket whatever its offset. An interval that divides a day (such as 15 minutes, 1 hour or 6 hours) aligns with midnight UTC, and a 7-day interval starts on a Monday, UTC.
#### GetPrettyTimeDiff
>```csharp
>string GetPrettyTimeDiff(this DateTimeOffset startDate, int decimalPrecision = 3)
>```
><b>Summary:</b> Gets the pretty time difference.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;The start date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal precision.<br />
#### GetPrettyTimeDiff
>```csharp
>string GetPrettyTimeDiff(this DateTimeOffset startDate, DateTimeOffset endDate, int decimalPrecision = 3)
>```
><b>Summary:</b> Gets the pretty time difference.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;The start date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endDate`&nbsp;&nbsp;-&nbsp;&nbsp;The end date.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal precision.<br />
#### GetWeekNumber
>```csharp
>int GetWeekNumber(this DateTimeOffset date)
>```
><b>Summary:</b> Gets the ISO 8601 week number from a given date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date.<br />
>
><b>Returns:</b> The week number from the given date.
>
><b>Remarks:</b> The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday, so the last days of December can be in week 1, and the first days of January in week 52 or 53. Use `GetWeekYear`, not `System.DateTimeOffset.Year`, for the year of the week. Some cultures, such as en-US, number weeks by other rules. For those, call `System.Globalization.Calendar.GetWeekOfYear(System.DateTime,System.Globalization.CalendarWeekRule,System.DayOfWeek)` on the calendar of the culture with its `System.Globalization.DateTimeFormatInfo.CalendarWeekRule` and `System.Globalization.DateTimeFormatInfo.FirstDayOfWeek`. Do not do that for cultures that use `System.Globalization.CalendarWeekRule.FirstFourDayWeek` and Monday, such as da-DK: it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
#### GetWeekNumberUi
>```csharp
>int GetWeekNumberUi(this DateTimeOffset date)
>```
><b>Summary:</b> Gets the ISO 8601 week number from a given date. Use this variant when rendering the week number for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date.<br />
>
><b>Returns:</b> The week number from the given date.
>
><b>Remarks:</b> The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday, so the last days of December can be in week 1, and the first days of January in week 52 or 53. Use `GetWeekYear`, not `System.DateTimeOffset.Year`, for the year of the week. Some cultures, such as en-US, number weeks by other rules. For those, call `System.Globalization.Calendar.GetWeekOfYear(System.DateTime,System.Globalization.CalendarWeekRule,System.DayOfWeek)` on the calendar of the culture with its `System.Globalization.DateTimeFormatInfo.CalendarWeekRule` and `System.Globalization.DateTimeFormatInfo.FirstDayOfWeek`. Do not do that for cultures that use `System.Globalization.CalendarWeekRule.FirstFourDayWeek` and Monday, such as da-DK: it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
#### GetWeekYear
>```csharp
>int GetWeekYear(this DateTimeOffset date)
>```
><b>Summary:</b> Gets the ISO 8601 week-numbering year: the year that the week of a given date belongs to.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The date.<br />
>
><b>Returns:</b> The Gregorian year that contains the Thursday of the week.
>
><b>Remarks:</b> This differs from `System.DateTimeOffset.Year` for some days around New Year: 30 December 2025 is in week 1 of 2026. Use it together with `GetWeekNumber`, for example to group by week or to find the first day of the week.
#### IsBetween
>```csharp
>bool IsBetween(this DateTimeOffset dateTimeOffset, DateTimeOffset startDate, DateTimeOffset endDate)
>```
><b>Summary:</b> Returns true if the date time offset is between or equal to one of the two values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDate`&nbsp;&nbsp;-&nbsp;&nbsp;Start date to check for.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endDate`&nbsp;&nbsp;-&nbsp;&nbsp;End date to check for.<br />
>
><b>Returns:</b> boolean value indicating if the date is between or equal to one of the two values.
#### IsStartOfPeriod
>```csharp
>bool IsStartOfPeriod(this DateTimeOffset dateTimeOffset, CalendarPeriod period, TimeZoneInfo timeZone, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Determines whether this instant is exactly where a calendar period starts in a time zone, for example local midnight, local midnight on a Monday, or local midnight on the 1st.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`period`&nbsp;&nbsp;-&nbsp;&nbsp;The calendar period.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on, for ; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> <see langword="true" /> if the instant equals `System.DateTimeOffsetExtensions.StartOfPeriod(System.DateTimeOffset,Atc.CalendarPeriod,System.TimeZoneInfo,System.DayOfWeek)`; otherwise, <see langword="false" />.
#### IsWeekend
>```csharp
>bool IsWeekend(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Determines whether the date falls on a Saturday or Sunday.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> <see langword="true" /> if the day of week is `System.DayOfWeek.Saturday` or `System.DayOfWeek.Sunday`; otherwise, <see langword="false" />.
#### ResetToStartOfCurrentHour
>```csharp
>DateTimeOffset ResetToStartOfCurrentHour(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Resets to start of current hour.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The dateTimeOffset with the seconds and milliseconds as 0.
#### SetHourAndMinutes
>```csharp
>DateTimeOffset SetHourAndMinutes(this DateTimeOffset dateTimeOffset, int hour, int minutes)
>```
><b>Summary:</b> Sets the hour and minutes.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`hour`&nbsp;&nbsp;-&nbsp;&nbsp;The hour.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`minutes`&nbsp;&nbsp;-&nbsp;&nbsp;The minutes.<br />
>
><b>Returns:</b> The dateTimeOffset with the specified hour and minutes.
#### SplitIntoPeriods
>```csharp
>IReadOnlyList<ValueTuple<DateTimeOffset, DateTimeOffset>> SplitIntoPeriods(this DateTimeOffset dateTimeOffset, DateTimeOffset to, TimeSpan maxLength)
>```
><b>Summary:</b> Splits the range from this instant up to `to` into consecutive periods no longer than `maxLength`, for example to stay within an API's maximum request period.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`to`&nbsp;&nbsp;-&nbsp;&nbsp;The end of the range (exclusive).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxLength`&nbsp;&nbsp;-&nbsp;&nbsp;The longest period.<br />
>
><b>Returns:</b> The periods in order; empty when `to` is not after this instant.
>
><b>Remarks:</b> Each period is half-open: it includes its `From` and excludes its `To`, which is the next period's `From`. All periods but the last are exactly `maxLength` long, and the last ends at `to`.
#### StartOfDay
>```csharp
>DateTimeOffset StartOfDay(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to the very start of the same day (00:00:00.000), preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> Midnight at the start of the date, with the same UTC offset.
#### StartOfDay
>```csharp
>DateTimeOffset StartOfDay(this DateTimeOffset dateTimeOffset, TimeZoneInfo timeZone)
>```
><b>Summary:</b> Returns the instant the day containing this instant starts, in a time zone.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar to use.<br />
>
><b>Returns:</b> The start of the local day, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> Unlike `System.DateTimeOffsetExtensions.StartOfDay(System.DateTimeOffset)`, this uses the time zone's own offset at midnight, so it is right on days when daylight saving time starts or ends. If the clocks skip midnight, the day starts at the first moment after the gap.
#### StartOfMonth
>```csharp
>DateTimeOffset StartOfMonth(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to the first day of the same month at midnight, preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The first day of the month, with the same UTC offset.
#### StartOfMonth
>```csharp
>DateTimeOffset StartOfMonth(this DateTimeOffset dateTimeOffset, TimeZoneInfo timeZone)
>```
><b>Summary:</b> Returns the instant the month containing this instant starts, in a time zone.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar to use.<br />
>
><b>Returns:</b> The start of the local month, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> Unlike `System.DateTimeOffsetExtensions.StartOfMonth(System.DateTimeOffset)`, this uses the time zone's own offset at the start of the month, so it is right across daylight saving time changes.
#### StartOfPeriod
>```csharp
>DateTimeOffset StartOfPeriod(this DateTimeOffset dateTimeOffset, CalendarPeriod period, TimeZoneInfo timeZone, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns the instant the calendar period containing this instant starts, in a time zone.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`period`&nbsp;&nbsp;-&nbsp;&nbsp;The calendar period.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on, for ; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> The start of the local period, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> The period starts at local midnight on its first day, read with the time zone's own offset at that moment, so the result is right on days when daylight saving time starts or ends. If the clocks skip midnight, the period starts at the first moment after the gap.
#### StartOfWeek
>```csharp
>DateTimeOffset StartOfWeek(this DateTimeOffset dateTimeOffset, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to midnight on the first day of the week that contains the date, preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> Midnight on the most recent `firstDayOfWeek`, with the same UTC offset.
>
><b>Remarks:</b> The offset is kept as is, so on a week where daylight saving time starts or ends the result may not be the true start of the week in a time zone. Use `System.DateTimeOffsetExtensions.StartOfWeek(System.DateTimeOffset,System.TimeZoneInfo,System.DayOfWeek)` for that.
#### StartOfWeek
>```csharp
>DateTimeOffset StartOfWeek(this DateTimeOffset dateTimeOffset, TimeZoneInfo timeZone, DayOfWeek firstDayOfWeek = Monday)
>```
><b>Summary:</b> Returns the instant the week containing this instant starts, in a time zone.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstDayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day a week starts on; Monday by default, as in ISO 8601.<br />
>
><b>Returns:</b> The start of the local week, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> Unlike `System.DateTimeOffsetExtensions.StartOfWeek(System.DateTimeOffset,System.DayOfWeek)`, this uses the time zone's own offset at the start of the week, so it is right across daylight saving time changes.
#### StartOfYear
>```csharp
>DateTimeOffset StartOfYear(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Returns a new `System.DateTimeOffset` set to midnight on 1 January of the same year, preserving the original `System.DateTimeOffset.Offset`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The first day of the year, with the same UTC offset.
#### StartOfYear
>```csharp
>DateTimeOffset StartOfYear(this DateTimeOffset dateTimeOffset, TimeZoneInfo timeZone)
>```
><b>Summary:</b> Returns the instant the year containing this instant starts, in a time zone.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar to use.<br />
>
><b>Returns:</b> The start of the local year, with the time zone's UTC offset at that instant.
#### ToDateOnly
>```csharp
>DateOnly ToDateOnly(this DateTimeOffset dateTimeOffset, TimeZoneInfo timeZone)
>```
><b>Summary:</b> Returns the calendar date of this instant in a time zone, for example the local business day.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar to use.<br />
>
><b>Returns:</b> The local date in `timeZone`.
#### ToIso8601Date
>```csharp
>string ToIso8601Date(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> To the iso8601 date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
#### ToIso8601UtcDate
>```csharp
>string ToIso8601UtcDate(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> To the iso8601 UTC date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
#### ToLongDateString
>```csharp
>string ToLongDateString(this DateTimeOffset dateTimeOffset, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the long date pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long date pattern of the provided DateTimeFormatInfo.
#### ToLongDateStringUi
>```csharp
>string ToLongDateStringUi(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Converts a DateTimeOffset to a string using the long date pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> A string representation of the DateTimeOffset using the long date pattern of the current UI culture.
#### ToLongTimeString
>```csharp
>string ToLongTimeString(this DateTimeOffset dateTimeOffset, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the long time pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the long time pattern of the provided DateTimeFormatInfo.
#### ToLongTimeStringUi
>```csharp
>string ToLongTimeStringUi(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Converts a DateTimeOffset to a string using the long time pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> A string representation of the DateTimeOffset using the long time pattern of the current UI culture.
#### ToShortDateString
>```csharp
>string ToShortDateString(this DateTimeOffset dateTimeOffset, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the short date pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short date pattern of the provided DateTimeFormatInfo.
#### ToShortDateStringUi
>```csharp
>string ToShortDateStringUi(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Converts a DateTimeOffset to a string using the short date pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> A string representation of the DateTimeOffset using the short date pattern of the current UI culture.
#### ToShortDateStringUsingSpecificCulture
>```csharp
>string ToShortDateStringUsingSpecificCulture(this DateTimeOffset dateTimeOffset, CultureInfo cultureInfo)
>```
><b>Summary:</b> Converts a `System.DateTimeOffset` to a string using the short date pattern of the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture whose short date pattern is used.<br />
>
><b>Returns:</b> A string representation of the date using the short date pattern of `cultureInfo`.
#### ToShortTimeString
>```csharp
>string ToShortTimeString(this DateTimeOffset dateTimeOffset, DateTimeFormatInfo dateTimeFormatInfo)
>```
><b>Summary:</b> Converts a DateTime to a string using the short time pattern of the provided DateTimeFormatInfo.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeFormatInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The DateTimeFormatInfo specifying the format to use.<br />
>
><b>Returns:</b> A string representation of the DateTime using the short time pattern of the provided DateTimeFormatInfo.
#### ToShortTimeStringUi
>```csharp
>string ToShortTimeStringUi(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Converts a DateTimeOffset to a string using the short time pattern of the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> A string representation of the DateTimeOffset using the short time pattern of the current UI culture.
#### ToTimeZone
>```csharp
>DateTimeOffset ToTimeZone(this DateTimeOffset dateTimeOffset, TimeZoneInfo timeZone)
>```
><b>Summary:</b> Converts the instant to a time zone: the same moment, shown with the time zone's UTC offset at that moment.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone to convert to.<br />
>
><b>Returns:</b> The same instant, with the local date, time and UTC offset in `timeZone`.
#### ToUnixTime
>```csharp
>long ToUnixTime(this DateTimeOffset dateTimeOffset)
>```
><b>Summary:</b> Converts the DateTimeOffset to a unix time - seconds starting from 1-1-1970.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeOffset`&nbsp;&nbsp;-&nbsp;&nbsp;DateTime Base, from where the calculation will be preformed.<br />
>
><b>Returns:</b> The long value from a DateTimeOffset.
>
><b>Code usage:</b>
>```csharp
>long unixTime = DateTimeOffset.ToUnixTime(value);
>```
>
><b>Code example:</b>
>```csharp
>DateTimeOffset dateTimeOffset = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
>long unixTime = dateTimeOffset.ToUnixTime();
>```

<br />

## DecimalExtensions
Extensions for the `System.Decimal` class.

>```csharp
>public static class DecimalExtensions
>```

### Static Methods

#### CurrencyRounding
>```csharp
>decimal CurrencyRounding(this decimal value)
>```
><b>Summary:</b> Rounds a decimal value using the currency decimal digits of the current culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal value to round.<br />
>
><b>Returns:</b> The rounded decimal value.
#### CurrencyRounding
>```csharp
>decimal CurrencyRounding(this decimal value, int digits)
>```
><b>Summary:</b> Rounds a decimal value to a specified number of decimal digits using midpoint rounding away from zero.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal value to round.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`digits`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal digits to round to (negative values are treated as 0).<br />
>
><b>Returns:</b> The rounded decimal value.
#### CurrencyRoundingAsInteger
>```csharp
>int CurrencyRoundingAsInteger(this decimal value)
>```
><b>Summary:</b> Rounds a decimal value using currency rounding rules and returns it as an integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal value to round.<br />
>
><b>Returns:</b> The rounded value as an integer.
#### CurrencyRoundingUi
>```csharp
>decimal CurrencyRoundingUi(this decimal value)
>```
><b>Summary:</b> Rounds a decimal value using the currency decimal digits of the current UI culture. Use this variant when rounding for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal value to round.<br />
>
><b>Returns:</b> The rounded decimal value.
#### IsEqual
>```csharp
>bool IsEqual(this decimal a, decimal b)
>```
><b>Summary:</b> Compare two values. Return <see langword="true" /> if they are equals.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second value.<br />
>
><b>Returns:</b> <see langword="true" /> if the two values are equals, <see langword="false" /> otherwise.
#### IsEqual
>```csharp
>bool IsEqual(this decimal a, decimal b, int decimalPrecision)
>```
><b>Summary:</b> Compares two decimal values for equality with a specified precision.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second decimal value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to consider for comparison.<br />
>
><b>Returns:</b> <see langword="true" /> if the values are equal up to the specified precision; otherwise, <see langword="false" />.
#### IsEqual
>```csharp
>bool IsEqual(this decimal? a, decimal? b)
>```
><b>Summary:</b> Compare two values. Return <see langword="true" /> if they are equals.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second value.<br />
>
><b>Returns:</b> <see langword="true" /> if the two values are equals, <see langword="false" /> otherwise.
#### IsEqual
>```csharp
>bool IsEqual(this decimal? a, decimal? b, int decimalPrecision)
>```
><b>Summary:</b> Compares two nullable decimal values for equality with a specified precision.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second nullable decimal value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to consider for comparison.<br />
>
><b>Returns:</b> <see langword="true" /> if both values are null or equal up to the specified precision; otherwise, <see langword="false" />.
#### RoundOff
>```csharp
>decimal RoundOff(this decimal value, int numberOfDecimals)
>```
><b>Summary:</b> Rounds a decimal value to a specified number of decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal value to round.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`numberOfDecimals`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to round to.<br />
>
><b>Returns:</b> The rounded decimal value.
#### RoundOff10
>```csharp
>decimal RoundOff10(this decimal value)
>```
><b>Summary:</b> Rounds a decimal value to 10 decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal value to round.<br />
>
><b>Returns:</b> The value rounded to 10 decimal places.
#### RoundOff2
>```csharp
>decimal RoundOff2(this decimal value)
>```
><b>Summary:</b> Rounds a decimal value to 2 decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal value to round.<br />
>
><b>Returns:</b> The value rounded to 2 decimal places.
#### RoundOffPercent
>```csharp
>decimal RoundOffPercent(this decimal percent)
>```
><b>Summary:</b> Rounds a percentage value to 2 decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`percent`&nbsp;&nbsp;-&nbsp;&nbsp;The percentage value to round.<br />
>
><b>Returns:</b> The percentage value rounded to 2 decimal places.

<br />

## DesignTimeUseOnlyException
The exception that is thrown when a method or constructor meant for design-time use only is invoked at runtime.
><b>Remarks:</b> This exception is typically used to prevent runtime execution of design-time-only constructors in ViewModels or other components that are intended for use in visual designers (e.g., WPF/XAML designers, Blazor designers).

>```csharp
>public class DesignTimeUseOnlyException : Exception, ISerializable
>```


<br />

## DoubleExtensions
Extensions for the `System.Double` class.

>```csharp
>public static class DoubleExtensions
>```

### Static Fields

#### DoubleEpsilon
>```csharp
>double DoubleEpsilon
>```
><b>Summary:</b> The tolerance used by `System.DoubleExtensions.IsEqual(System.Double,System.Double)` and `System.DoubleExtensions.IsZero(System.Double)`. Values whose absolute difference is at or below this threshold are considered equal.
### Static Methods

#### AreClose
>```csharp
>bool AreClose(this double value1, double value2)
>```
><b>Summary:</b> Determines whether two double values are approximately equal within a calculated tolerance.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value1`&nbsp;&nbsp;-&nbsp;&nbsp;The first value to compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value2`&nbsp;&nbsp;-&nbsp;&nbsp;The second value to compare.<br />
>
><b>Returns:</b> <see langword="true" /> if the values are within a calculated tolerance of each other; otherwise, <see langword="false" />.
#### AreClose
>```csharp
>bool AreClose(this double value1, double value2, double tolerance)
>```
><b>Summary:</b> Determines whether two double values differ by at most `tolerance`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value1`&nbsp;&nbsp;-&nbsp;&nbsp;The first value to compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value2`&nbsp;&nbsp;-&nbsp;&nbsp;The second value to compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tolerance`&nbsp;&nbsp;-&nbsp;&nbsp;The largest difference still treated as equal, in the values' own unit.<br />
>
><b>Returns:</b> <see langword="true" /> if the values are equal or differ by at most `tolerance`; otherwise, <see langword="false" />.
#### CountDecimalPoints
>```csharp
>int CountDecimalPoints(this double value)
>```
><b>Summary:</b> Counts the number of decimal places in the double value, up to a maximum of 15 (the limit of meaningful precision for a 64-bit floating-point number).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>
><b>Returns:</b> The number of decimal places, capped at 15.
#### CurrencyRounding
>```csharp
>double CurrencyRounding(this double value)
>```
><b>Summary:</b> Rounds a double value using the currency decimal digits of the current culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>
><b>Returns:</b> The rounded double value.
#### CurrencyRounding
>```csharp
>double CurrencyRounding(this double value, int digits)
>```
><b>Summary:</b> Rounds a double value to a specified number of decimal digits using midpoint rounding away from zero.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`digits`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal digits to round to (negative values are treated as 0).<br />
>
><b>Returns:</b> The rounded double value.
#### CurrencyRoundingAsInteger
>```csharp
>int CurrencyRoundingAsInteger(this double value)
>```
><b>Summary:</b> Rounds a double value using currency rounding rules and returns it as an integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>
><b>Returns:</b> The rounded value as an integer.
#### CurrencyRoundingUi
>```csharp
>double CurrencyRoundingUi(this double value)
>```
><b>Summary:</b> Rounds a double value using the currency decimal digits of the current UI culture. Use this variant when rounding for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>
><b>Returns:</b> The rounded double value.
#### GreaterThanOrClose
>```csharp
>bool GreaterThanOrClose(this double value1, double value2)
>```
><b>Summary:</b> Determines whether the first value is greater than or approximately equal to the second value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value1`&nbsp;&nbsp;-&nbsp;&nbsp;The first value to compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value2`&nbsp;&nbsp;-&nbsp;&nbsp;The second value to compare.<br />
>
><b>Returns:</b> <see langword="true" /> if value1 is greater than value2 or approximately equal; otherwise, <see langword="false" />.
#### IsEqual
>```csharp
>bool IsEqual(this double a, double b)
>```
><b>Summary:</b> Determines whether two double values are approximately equal within a tolerance of `System.DoubleExtensions.DoubleEpsilon` (1e-9). This handles common floating-point arithmetic rounding, for example `0.1 + 0.2 == 0.3`. Use `System.DoubleExtensions.IsEqual(System.Double,System.Double,System.Int32)` when an exact decimal-precision comparison is needed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second value.<br />
>
><b>Returns:</b> <see langword="true" /> if the absolute difference between `a` and `b` is at most `System.DoubleExtensions.DoubleEpsilon`; otherwise, <see langword="false" />.
#### IsEqual
>```csharp
>bool IsEqual(this double a, double b, int decimalPrecision)
>```
><b>Summary:</b> Compares two double values for equality with a specified precision.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second double value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to consider for comparison.<br />
>
><b>Returns:</b> <see langword="true" /> if the values are equal up to the specified precision; otherwise, <see langword="false" />.
#### IsEqual
>```csharp
>bool IsEqual(this double? a, double? b)
>```
><b>Summary:</b> Compare two values. Return <see langword="true" /> if they are equals.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second value.<br />
>
><b>Returns:</b> <see langword="true" /> if the two values are equals, <see langword="false" /> otherwise.
#### IsEqual
>```csharp
>bool IsEqual(this double? a, double? b, int decimalPrecision)
>```
><b>Summary:</b> Compares two nullable double values for equality with a specified precision.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The second nullable double value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to consider for comparison.<br />
>
><b>Returns:</b> <see langword="true" /> if both values are null or equal up to the specified precision; otherwise, <see langword="false" />.
#### IsZero
>```csharp
>bool IsZero(this double value)
>```
><b>Summary:</b> Determines whether the specified double value is approximately zero within a tolerance of `System.DoubleExtensions.DoubleEpsilon` (1e-9).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>
><b>Returns:</b> <see langword="true" /> if the absolute value is at most `System.DoubleExtensions.DoubleEpsilon`; otherwise, <see langword="false" />.
#### RoundOff
>```csharp
>double RoundOff(this double value, int numberOfDecimals)
>```
><b>Summary:</b> Rounds a double value to a specified number of decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`numberOfDecimals`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to round to.<br />
>
><b>Returns:</b> The rounded double value.
#### RoundOff10
>```csharp
>double RoundOff10(this double value)
>```
><b>Summary:</b> Rounds a double value to 10 decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>
><b>Returns:</b> The value rounded to 10 decimal places.
#### RoundOff2
>```csharp
>double RoundOff2(this double value)
>```
><b>Summary:</b> Rounds a double value to 2 decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to check.<br />
>
><b>Returns:</b> The value rounded to 2 decimal places.
#### RoundOffPercent
>```csharp
>double RoundOffPercent(this double percent)
>```
><b>Summary:</b> Rounds a percentage value to 2 decimal places.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`percent`&nbsp;&nbsp;-&nbsp;&nbsp;The percentage value to round.<br />
>
><b>Returns:</b> The percentage value rounded to 2 decimal places.

<br />

## EntityStoreException
The exception that is thrown when an entity is not stored.

>```csharp
>public class EntityStoreException : Exception, ISerializable
>```


<br />

## EnumAtcExtensions
Provides extension methods for atc enum types.

>```csharp
>public static class EnumAtcExtensions
>```

### Static Methods

#### Opposite
>```csharp
>ArrowDirectionType Opposite(this ArrowDirectionType arrowDirectionType)
>```
><b>Summary:</b> Gets the opposite direction of the specified ArrowDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arrowDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The ArrowDirectionType to find the opposite for.<br />
>
><b>Returns:</b> The opposite ArrowDirectionType. Returns ArrowDirectionType.None if no opposite is defined.
#### Opposite
>```csharp
>CardinalDirectionType Opposite(this CardinalDirectionType cardinalDirectionType)
>```
><b>Summary:</b> Gets the opposite direction of the specified CardinalDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The CardinalDirectionType to find the opposite for.<br />
>
><b>Returns:</b> The opposite CardinalDirectionType. Returns CardinalDirectionType.None if no opposite is defined.
#### Opposite
>```csharp
>ForwardReverseType Opposite(this ForwardReverseType forwardReverseType)
>```
><b>Summary:</b> Gets the opposite state of the specified ForwardReverseType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`forwardReverseType`&nbsp;&nbsp;-&nbsp;&nbsp;The ForwardReverseType to find the opposite for.<br />
>
><b>Returns:</b> The opposite ForwardReverseType. Returns ForwardReverseType.None if no opposite is defined.
#### Opposite
>```csharp
>InsertRemoveType Opposite(this InsertRemoveType insertRemoveType)
>```
><b>Summary:</b> Gets the opposite state of the specified InsertRemoveType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`insertRemoveType`&nbsp;&nbsp;-&nbsp;&nbsp;The InsertRemoveType to find the opposite for.<br />
>
><b>Returns:</b> The opposite InsertRemoveType. Returns InsertRemoveType.None if no opposite is defined.
#### Opposite
>```csharp
>LeftRightType Opposite(this LeftRightType leftRightType)
>```
><b>Summary:</b> Gets the opposite state of the specified LeftRightType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftRightType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftRightType to find the opposite for.<br />
>
><b>Returns:</b> The opposite LeftRightType. Returns LeftRightType.None if no opposite is defined.
#### Opposite
>```csharp
>LeftTopRightBottomType Opposite(this LeftTopRightBottomType leftTopRightBottomType)
>```
><b>Summary:</b> Gets the opposite state of the specified LeftTopRightBottomType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftTopRightBottomType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftTopRightBottomType to find the opposite for.<br />
>
><b>Returns:</b> The opposite LeftTopRightBottomType. Returns LeftTopRightBottomType.None if no opposite is defined.
#### Opposite
>```csharp
>LeftUpRightDownType Opposite(this LeftUpRightDownType leftUpRightDownType)
>```
><b>Summary:</b> Gets the opposite state of the specified LeftUpRightDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftUpRightDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftUpRightDownType to find the opposite for.<br />
>
><b>Returns:</b> The opposite LeftUpRightDownType. Returns LeftUpRightDownType.None if no opposite is defined.
#### Opposite
>```csharp
>OnOffType Opposite(this OnOffType onOffType)
>```
><b>Summary:</b> Gets the opposite state of the specified OnOffType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`onOffType`&nbsp;&nbsp;-&nbsp;&nbsp;The OnOffType to find the opposite for.<br />
>
><b>Returns:</b> The opposite OnOffType. Returns OnOffType.None if no opposite is defined.
#### Opposite
>```csharp
>SortDirectionType Opposite(this SortDirectionType sortDirectionType)
>```
><b>Summary:</b> Gets the opposite state of the specified SortDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sortDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The SortDirectionType to find the opposite for.<br />
>
><b>Returns:</b> The opposite SortDirectionType. Returns SortDirectionType.None if no opposite is defined.
#### Opposite
>```csharp
>UpDownType Opposite(this UpDownType upDownType)
>```
><b>Summary:</b> Gets the opposite state of the specified UpDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`upDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The UpDownType to find the opposite for.<br />
>
><b>Returns:</b> The opposite UpDownType. Returns UpDownType.None if no opposite is defined.
#### Opposite
>```csharp
>YesNoType Opposite(this YesNoType yesNoType)
>```
><b>Summary:</b> Gets the opposite state of the specified YesNoType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`yesNoType`&nbsp;&nbsp;-&nbsp;&nbsp;The YesNoType to find the opposite for.<br />
>
><b>Returns:</b> The opposite YesNoType. Returns YesNoType.None if no opposite is defined.
#### ToArrowDirectionType
>```csharp
>ArrowDirectionType ToArrowDirectionType(this CardinalDirectionType cardinalDirectionType)
>```
><b>Summary:</b> Converts a CardinalDirectionType to an ArrowDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The CardinalDirectionType to find the opposite for.<br />
>
><b>Returns:</b> ArrowDirectionType corresponding to the given CardinalDirectionType: - West is converted to ArrowDirectionType.Left - North is converted to ArrowDirectionType.Up - East is converted to ArrowDirectionType.Right - South is converted to ArrowDirectionType.Down - If no match, then default is ArrowDirectionType.None.
#### ToArrowDirectionType
>```csharp
>ArrowDirectionType ToArrowDirectionType(this LeftTopRightBottomType leftTopRightBottomType)
>```
><b>Summary:</b> Converts a LeftTopRightBottomType to an ArrowDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftTopRightBottomType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftTopRightBottomType to find the opposite for.<br />
>
><b>Returns:</b> ArrowDirectionType corresponding to the given LeftTopRightBottomType: - Left is converted to ArrowDirectionType.Left - Top is converted to ArrowDirectionType.Up - Right is converted to ArrowDirectionType.Right - Bottom is converted to ArrowDirectionType.Down - If no match, then default is ArrowDirectionType.None
#### ToArrowDirectionType
>```csharp
>ArrowDirectionType ToArrowDirectionType(this LeftUpRightDownType leftUpRightDownType)
>```
><b>Summary:</b> Converts a LeftUpRightDownType to an ArrowDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftUpRightDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftUpRightDownType to find the opposite for.<br />
>
><b>Returns:</b> ArrowDirectionType corresponding to the given LeftUpRightDownType: - Left is converted to ArrowDirectionType.Left - Up is converted to ArrowDirectionType.Up - Right is converted to ArrowDirectionType.Right - Down is converted to ArrowDirectionType.Down - If no match, then default is ArrowDirectionType.None
#### ToCardinalDirectionType
>```csharp
>CardinalDirectionType ToCardinalDirectionType(this ArrowDirectionType arrowDirectionType)
>```
><b>Summary:</b> Converts a ArrowDirectionType to an CardinalDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arrowDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The ArrowDirectionType to find the opposite for.<br />
>
><b>Returns:</b> CardinalDirectionType corresponding to the given ArrowDirectionType: - Left is converted to CardinalDirectionType.West - Up is converted to CardinalDirectionType.North - Right is converted to CardinalDirectionType.East - Down is converted to CardinalDirectionType.South - If no match, then default is CardinalDirectionType.None
#### ToCardinalDirectionType
>```csharp
>CardinalDirectionType ToCardinalDirectionType(this LeftTopRightBottomType leftTopRightBottomType)
>```
><b>Summary:</b> Converts a LeftTopRightBottomType to an CardinalDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftTopRightBottomType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftTopRightBottomType to find the opposite for.<br />
>
><b>Returns:</b> CardinalDirectionType corresponding to the given LeftTopRightBottomType: - Left is converted to CardinalDirectionType.West - Top is converted to CardinalDirectionType.North - Right is converted to CardinalDirectionType.East - Bottom is converted to CardinalDirectionType.South - If no match, then default is CardinalDirectionType.None
#### ToCardinalDirectionType
>```csharp
>CardinalDirectionType ToCardinalDirectionType(this LeftUpRightDownType leftUpRightDownType)
>```
><b>Summary:</b> Converts a LeftUpRightDownType to an CardinalDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftUpRightDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftUpRightDownType to find the opposite for.<br />
>
><b>Returns:</b> CardinalDirectionType corresponding to the given LeftUpRightDownType: - Left is converted to CardinalDirectionType.West - Top is converted to CardinalDirectionType.North - Right is converted to CardinalDirectionType.East - Bottom is converted to CardinalDirectionType.South - If no match, then default is CardinalDirectionType.None
#### ToLeftTopRightBottomType
>```csharp
>LeftTopRightBottomType ToLeftTopRightBottomType(this ArrowDirectionType arrowDirectionType)
>```
><b>Summary:</b> Converts a ArrowDirectionType to an LeftTopRightBottomType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arrowDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The ArrowDirectionType to find the opposite for.<br />
>
><b>Returns:</b> LeftTopRightBottomType corresponding to the given ArrowDirectionType: - Left is converted to LeftTopRightBottomType.Left - Up is converted to LeftTopRightBottomType.Top - Right is converted to LeftTopRightBottomType.Right - Down is converted to LeftTopRightBottomType.Bottom - If no match, then default is LeftTopRightBottomType.None
#### ToLeftTopRightBottomType
>```csharp
>LeftTopRightBottomType ToLeftTopRightBottomType(this CardinalDirectionType cardinalDirectionType)
>```
><b>Summary:</b> Converts a CardinalDirectionType to an LeftTopRightBottomType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The CardinalDirectionType to find the opposite for.<br />
>
><b>Returns:</b> LeftTopRightBottomType corresponding to the given CardinalDirectionType: - West is converted to LeftTopRightBottomType.Left - Up is converted to LeftTopRightBottomType.Top - Right is converted to LeftTopRightBottomType.Right - Down is converted to LeftTopRightBottomType.Bottom - If no match, then default is LeftTopRightBottomType.None
#### ToLeftTopRightBottomType
>```csharp
>LeftTopRightBottomType ToLeftTopRightBottomType(this LeftRightType leftRightType)
>```
><b>Summary:</b> Converts a LeftRightType to an LeftTopRightBottomType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftRightType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftRightType to find the opposite for.<br />
>
><b>Returns:</b> LeftTopRightBottomType corresponding to the given LeftRightType: - Left is converted to LeftTopRightBottomType.Left - Right is converted to LeftTopRightBottomType.Right - If no match, then default is LeftTopRightBottomType.None
#### ToLeftTopRightBottomType
>```csharp
>LeftTopRightBottomType ToLeftTopRightBottomType(this LeftUpRightDownType leftUpRightDownType)
>```
><b>Summary:</b> Converts a LeftUpRightDownType to an LeftTopRightBottomType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftUpRightDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftUpRightDownType to find the opposite for.<br />
>
><b>Returns:</b> LeftTopRightBottomType corresponding to the given LeftUpRightDownType: - Left is converted to LeftTopRightBottomType.Left - Up is converted to LeftTopRightBottomType.Top - Right is converted to LeftTopRightBottomType.Right - Down is converted to LeftTopRightBottomType.Bottom - If no match, then default is LeftTopRightBottomType.None
#### ToLeftTopRightBottomType
>```csharp
>LeftTopRightBottomType ToLeftTopRightBottomType(this UpDownType upDownType)
>```
><b>Summary:</b> Converts a UpDownType to an LeftTopRightBottomType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`upDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The UpDownType to find the opposite for.<br />
>
><b>Returns:</b> LeftTopRightBottomType corresponding to the given UpDownType: - Up is converted to LeftTopRightBottomType.Top - Down is converted to LeftTopRightBottomType.Bottom - If no match, then default is LeftTopRightBottomType.None
#### ToLeftUpRightDownType
>```csharp
>LeftUpRightDownType ToLeftUpRightDownType(this ArrowDirectionType arrowDirectionType)
>```
><b>Summary:</b> Converts a ArrowDirectionType to an LeftUpRightDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arrowDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The ArrowDirectionType to find the opposite for.<br />
>
><b>Returns:</b> LeftUpRightDownType corresponding to the given ArrowDirectionType: - Left is converted to LeftUpRightDownType.Left - Up is converted to LeftUpRightDownType.Up - Right is converted to LeftUpRightDownType.Right - Down is converted to LeftUpRightDownType.Down - If no match, then default is LeftUpRightDownType.None
#### ToLeftUpRightDownType
>```csharp
>LeftUpRightDownType ToLeftUpRightDownType(this CardinalDirectionType cardinalDirectionType)
>```
><b>Summary:</b> Converts a CardinalDirectionType to an LeftUpRightDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The CardinalDirectionType to find the opposite for.<br />
>
><b>Returns:</b> LeftUpRightDownType corresponding to the given CardinalDirectionType: - Left is converted to LeftUpRightDownType.Left - Up is converted to LeftUpRightDownType.Up - Right is converted to LeftUpRightDownType.Right - Down is converted to LeftUpRightDownType.Down - If no match, then default is LeftUpRightDownType.None
#### ToLeftUpRightDownType
>```csharp
>LeftUpRightDownType ToLeftUpRightDownType(this LeftRightType leftRightType)
>```
><b>Summary:</b> Converts a LeftRightType to an LeftUpRightDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftRightType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftRightType to find the opposite for.<br />
>
><b>Returns:</b> LeftUpRightDownType corresponding to the given LeftRightType: - Left is converted to LeftUpRightDownType.Left - Right is converted to LeftUpRightDownType.Right - If no match, then default is LeftUpRightDownType.None
#### ToLeftUpRightDownType
>```csharp
>LeftUpRightDownType ToLeftUpRightDownType(this LeftTopRightBottomType leftTopRightBottomType)
>```
><b>Summary:</b> Converts a LeftTopRightBottomType to an LeftUpRightDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`leftTopRightBottomType`&nbsp;&nbsp;-&nbsp;&nbsp;The LeftTopRightBottomType to find the opposite for.<br />
>
><b>Returns:</b> LeftUpRightDownType corresponding to the given LeftTopRightBottomType: - Left is converted to LeftUpRightDownType.Left - Top is converted to LeftUpRightDownType.Up - Right is converted to LeftUpRightDownType.Right - Bottom is converted to LeftUpRightDownType.Down - If no match, then default is LeftUpRightDownType.None
#### ToLeftUpRightDownType
>```csharp
>LeftUpRightDownType ToLeftUpRightDownType(this UpDownType upDownType)
>```
><b>Summary:</b> Converts a UpDownType to an LeftUpRightDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`upDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The UpDownType to find the opposite for.<br />
>
><b>Returns:</b> LeftUpRightDownType corresponding to the given UpDownType: - Up is converted to LeftUpRightDownType.Up - Down is converted to LeftUpRightDownType.Down - If no match, then default is LeftUpRightDownType.None
#### ToSortDirectionType
>```csharp
>SortDirectionType ToSortDirectionType(this UpDownType upDownType)
>```
><b>Summary:</b> Converts a UpDownType to an SortDirectionType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`upDownType`&nbsp;&nbsp;-&nbsp;&nbsp;The UpDownType to find the opposite for.<br />
>
><b>Returns:</b> SortDirectionType corresponding to the given UpDownType: - Up is converted to SortDirectionType.Ascending - Down is converted to SortDirectionType.Descending - If no match, then default is SortDirectionType.None
#### ToUpDownType
>```csharp
>UpDownType ToUpDownType(this SortDirectionType sortDirectionType)
>```
><b>Summary:</b> Converts a SortDirectionType to an UpDownType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sortDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;The SortDirectionType to find the opposite for.<br />
>
><b>Returns:</b> UpDownType corresponding to the given SortDirectionType: - Ascending is converted to UpDownType.Up - Descending is converted to UpDownType.Down - If no match, then default is UpDownType.None

<br />

## EnumExtensions
Extension methods for enumerations.

>```csharp
>public static class EnumExtensions
>```

### Static Methods

#### AreFlagsSet
>```csharp
>bool AreFlagsSet(this Enum enumeration, Enum flags)
>```
><b>Summary:</b> Determines whether all specified flags of another enumeration are set in the current enumeration.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enum value the extension is called on.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`flags`&nbsp;&nbsp;-&nbsp;&nbsp;The flags to verify within the enumeration.<br />
>
><b>Returns:</b> True if all specified flags are set; otherwise, false.
>
><b>Code example:</b>
>```csharp
>bool areFlagsSet = DayOfWeek.Monday.AreFlagsSet(DayOfWeek.Monday);
>Assert.True(areFlagsSet);
>```
#### GetDescription
>```csharp
>string GetDescription(this Enum enumeration, bool useLocalizedIfPossible = True)
>```
><b>Summary:</b> Gets the description from the enumeration.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enum value the extension is called on.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useLocalizedIfPossible`&nbsp;&nbsp;-&nbsp;&nbsp;true to use attribute for localized/description/display if possible, default is the name; false to just use the name.<br />
>
><b>Returns:</b> The description from the enumeration.
>
><b>Code usage:</b>
>```csharp
>string day = value.GetDescription();
>```
>
><b>Code example:</b>
>```csharp
>Assert.Equal("Monday", DayOfWeek.Monday.GetDescription());
>```
#### GetName
>```csharp
>string GetName(this Enum enumeration)
>```
><b>Summary:</b> Gets the name from the enumeration.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enum value the extension is called on.<br />
>
><b>Returns:</b> The name from the enumeration.
>
><b>Code usage:</b>
>```csharp
>string day = value.GetName();
>```
>
><b>Code example:</b>
>```csharp
>Assert.Equal("Monday", DayOfWeek.Monday.GetName());
>```
#### IsSet
>```csharp
>bool IsSet(this Enum enumeration, Enum matchTo)
>```
><b>Summary:</b> Determines whether all bits of `matchTo` are set in `enumeration`, equivalent to `enumeration.HasFlag(matchTo)`. Works for all underlying numeric types including <see langword="long" />-backed enumerations.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enum value the extension is called on.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`matchTo`&nbsp;&nbsp;-&nbsp;&nbsp;The flags that must all be present in .<br />
>
><b>Returns:</b> <see langword="true" /> if every bit in `matchTo` is also set in `enumeration`; otherwise, <see langword="false" />.
>
><b>Code usage:</b>
>```csharp
>bool match = DayOfWeek.Monday.IsSet(DayOfWeek.Monday);
>```
>
><b>Code example:</b>
>```csharp
>Assert.True(DayOfWeek.Monday.IsSet(DayOfWeek.Monday));
>```
#### IsSet
>```csharp
>bool IsSet(this T enumeration, T flags)
>```
><b>Summary:</b> Determines whether the specified flags are set in the current enumeration value, without boxing.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enum value the extension is called on.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`flags`&nbsp;&nbsp;-&nbsp;&nbsp;The flags to verify.<br />
>
><b>Returns:</b> <see langword="true" /> if the flags are set; otherwise, <see langword="false" />.
#### MapTo
>```csharp
>TTarget MapTo(this Enum source, TTarget? defaultValue = null)
>```
><b>Summary:</b> Maps the current enum value to a target enum type by matching the name (case-insensitive). Returns `defaultValue` if no matching name is found, or throws an `System.InvalidOperationException` when `defaultValue` is <see langword="null" />.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The source enum value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`defaultValue`&nbsp;&nbsp;-&nbsp;&nbsp;The default value if no match is found, or  to throw on mismatch.<br />
>
><b>Returns:</b> The matched target enum value, or `defaultValue`.
>
><b>Remarks:</b> A value that isn't defined in its own enum, such as `(PetType)99`, has no name, so it has no match, even when `TTarget` has a member with that number.<br>When target names differ only in case, such as `Ok` and `OK`, the name written exactly wins, and a name that matches both only when case is ignored, such as `ok`, has no match. The same holds for every `MapTo` and `TryMapTo` overload.<br>To require an exact match, pass `ignoreCase: false` to `System.EnumExtensions.MapTo``1(System.Enum,``0,System.Boolean)` or `System.EnumExtensions.TryMapTo``1(System.Enum,System.Boolean,``0@)`.
#### MapTo
>```csharp
>TTarget MapTo(this Enum source, TTarget defaultValue, bool ignoreCase = True)
>```
><b>Summary:</b> Maps the current enum value to a target enum type by matching the name, or returns `defaultValue` if no matching name is found.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The source enum value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`defaultValue`&nbsp;&nbsp;-&nbsp;&nbsp;The value to return when no matching name is found.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  (the default), names that differ only in case match; set it to  to require an exact match.<br />
>
><b>Returns:</b> The matched target enum value, or `defaultValue`.
>
><b>Remarks:</b> The target type is inferred from `defaultValue`, so `status.MapTo(ApiStatus.Unknown)` needs no type argument. Use `System.EnumExtensions.MapTo``1(System.Enum,System.Nullable{``0})` without a default to throw on a mismatch instead.<br>A value that isn't defined in its own enum, such as `(PetType)99`, has no name, so it has no match, even when `TTarget` has a member with that number. A <see langword="default" /> literal, as in `MapTo&lt;ApiStatus&gt;(default)`, is `default(ApiStatus)` here, not a missing default.
#### MapTo
>```csharp
>List<TTarget> MapTo(this IEnumerable source, IEnumerable<TTarget> excluded = null)
>```
><b>Summary:</b> Maps each enum value in the collection to the target enum type by name (case-insensitive), in source order.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The collection of enum values to map.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`excluded`&nbsp;&nbsp;-&nbsp;&nbsp;
            Target values to leave out of the result, such as Unknown or None.
             or empty leaves nothing out.
            Unlike the defaultValue of the single-value
            , these values are removed, not used as a fallback.
            <br />
>
><b>Returns:</b> A new list with the mapped values, in source order.
>
><b>Remarks:</b> The collection is non-generic so callers give only `TTarget` (`values.MapTo&lt;ApiRoleType&gt;()`); every item must be an enum value. Duplicates in the source are kept. The result is built when the method is called, so a value with no match throws here and not when the result is enumerated. Exclusion applies only to values that map: a value with no match still throws, even when `excluded` is given. A value that isn't defined in its own enum has no name, so it has no match and throws. To require an exact match, use `System.EnumExtensions.MapTo``1(System.Collections.IEnumerable,System.Boolean,System.Collections.Generic.IEnumerable{``0})`.
#### MapTo
>```csharp
>List<TTarget> MapTo(this IEnumerable source, bool ignoreCase, IEnumerable<TTarget> excluded = null)
>```
><b>Summary:</b> Maps each enum value in the collection to the target enum type by name, comparing case as `ignoreCase` says, in source order.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The collection of enum values to map.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , names that differ only in case match; set it to  to require an exact match.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`excluded`&nbsp;&nbsp;-&nbsp;&nbsp;
            Target values to leave out of the result, such as Unknown or None.
             or empty leaves nothing out.
            <br />
>
><b>Returns:</b> A new list with the mapped values, in source order.
>
><b>Remarks:</b> Every item must be an enum value. Duplicates in the source are kept. The result is built when the method is called, so a value with no match throws here and not when the result is enumerated, even when `excluded` is given. A value that isn't defined in its own enum has no name, so it has no match and throws.
#### MapToOrSkip
>```csharp
>List<TTarget> MapToOrSkip(this IEnumerable source, IEnumerable<TTarget> excluded = null)
>```
><b>Summary:</b> Maps each enum value in the collection to the target enum type by name (case-insensitive), in source order, and leaves out values with no matching name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The collection of enum values to map.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`excluded`&nbsp;&nbsp;-&nbsp;&nbsp;
            Target values to leave out of the result, such as Unknown or None.
             or empty leaves nothing out.
            <br />
>
><b>Returns:</b> A new list with the values that matched, in source order.
>
><b>Remarks:</b> The collection is non-generic so callers give only `TTarget` (`values.MapToOrSkip&lt;ApiRoleType&gt;()`); every item must be an enum value. Duplicates in the source are kept. This method never throws for a value with no match. A value that isn't defined in its own enum has no name, so it has no match and is left out. To require an exact match, use `System.EnumExtensions.MapToOrSkip``1(System.Collections.IEnumerable,System.Boolean,System.Collections.Generic.IEnumerable{``0})`.
#### MapToOrSkip
>```csharp
>List<TTarget> MapToOrSkip(this IEnumerable source, bool ignoreCase, IEnumerable<TTarget> excluded = null)
>```
><b>Summary:</b> Maps each enum value in the collection to the target enum type by name, comparing case as `ignoreCase` says, in source order, and leaves out values with no matching name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The collection of enum values to map.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , names that differ only in case match; set it to  to require an exact match.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`excluded`&nbsp;&nbsp;-&nbsp;&nbsp;
            Target values to leave out of the result, such as Unknown or None.
             or empty leaves nothing out.
            <br />
>
><b>Returns:</b> A new list with the values that matched, in source order.
>
><b>Remarks:</b> Every item must be an enum value. Duplicates in the source are kept. This method never throws for a value with no match. A value that isn't defined in its own enum has no name, so it has no match and is left out.
#### ToStringLowerCase
>```csharp
>string ToStringLowerCase(this Enum enumeration)
>```
><b>Summary:</b> Converts the named constant to <see langword="string" /> in lower case.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enum value the extension is called on.<br />
#### ToStringUpperCase
>```csharp
>string ToStringUpperCase(this Enum enumeration)
>```
><b>Summary:</b> Converts the named constant to <see langword="string" /> in upper case.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enum value the extension is called on.<br />
#### TryMapTo
>```csharp
>bool TryMapTo(this Enum source, out TTarget result)
>```
><b>Summary:</b> Tries to map the current enum value to a target enum type by matching the name (case-insensitive). Unlike `System.EnumExtensions.MapTo``1(System.Enum,System.Nullable{``0})`, this method never throws — it returns <see langword="false" /> when no match is found.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The source enum value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns , the matched target value; otherwise, the default value of .
            <br />
>
><b>Returns:</b> <see langword="true" /> if a matching named value was found in `TTarget`; otherwise, <see langword="false" />.
>
><b>Remarks:</b> A value that isn't defined in its own enum, such as `(PetType)99`, has no name, so it has no match, even when `TTarget` has a member with that number. To require an exact match, use `System.EnumExtensions.TryMapTo``1(System.Enum,System.Boolean,``0@)`.
#### TryMapTo
>```csharp
>bool TryMapTo(this Enum source, bool ignoreCase, out TTarget result)
>```
><b>Summary:</b> Tries to map the current enum value to a target enum type by matching the name, comparing case as `ignoreCase` says. It never throws — it returns <see langword="false" /> when no match is found.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The source enum value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , names that differ only in case match; set it to  to require an exact match.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns , the matched target value; otherwise, the default value of .
            <br />
>
><b>Returns:</b> <see langword="true" /> if a matching named value was found in `TTarget`; otherwise, <see langword="false" />.
>
><b>Remarks:</b> A value that isn't defined in its own enum, such as `(PetType)99`, has no name, so it has no match, even when `TTarget` has a member with that number.

<br />

## ExceptionExtensions
Extension methods for the `System.Exception` class.

>```csharp
>public static class ExceptionExtensions
>```

### Static Methods

#### FindInnerException
>```csharp
>TException FindInnerException(this Exception exception)
>```
><b>Summary:</b> Finds the first exception of type `TException` in the exception's chain: the exception itself, its `System.Exception.InnerException`, that exception's inner exception, and so on, including every inner exception of an `System.AggregateException`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to extract the message from.<br />
>
><b>Returns:</b> The first matching exception, searching depth first; or <see langword="null" /> if there is none.
#### Flatten
>```csharp
>string Flatten(this Exception exception, string message = , bool includeStackTrace = False)
>```
><b>Summary:</b> Flattens the specified exception and inner exception data.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to extract the message from.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The message.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeStackTrace`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  include stack trace.<br />
>
><b>Returns:</b> The flatten message.
#### GetLastInnerMessage
>```csharp
>string GetLastInnerMessage(this Exception exception, bool includeExceptionName = False)
>```
><b>Summary:</b> Recursively traverses the inner exception chain and returns the message from the deepest inner exception.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to extract the message from.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeExceptionName`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , prefixes the message with the exception type name.<br />
>
><b>Returns:</b> The message from the deepest inner exception, or the current exception's message if no inner exceptions exist.
#### GetMessage
>```csharp
>string GetMessage(this Exception exception, bool includeInnerMessage = False, bool includeExceptionName = False)
>```
><b>Summary:</b> Gets a formatted message from the exception, optionally including inner exception messages and exception names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to extract the message from.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeInnerMessage`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , recursively includes inner exception messages separated by " # ".<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeExceptionName`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , prefixes the message with the exception type name.<br />
>
><b>Returns:</b> A formatted string containing the exception message(s).
#### HasInnerException
>```csharp
>bool HasInnerException(this Exception exception)
>```
><b>Summary:</b> Determines whether the exception's chain contains an exception of type `TException`, searched as `System.ExceptionExtensions.FindInnerException``1(System.Exception)` does.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to extract the message from.<br />
>
><b>Returns:</b> <see langword="true" /> if the exception or one of its inner exceptions is a `TException`; otherwise, <see langword="false" />.
#### IsTransientNetworkError
>```csharp
>bool IsTransientNetworkError(this Exception exception)
>```
><b>Summary:</b> Determines whether the exception reports a temporary network failure, so the same operation may succeed if it is tried again: a `System.Net.Sockets.SocketException` or a `System.TimeoutException` anywhere in the exception's chain, a response that ended early, or an `System.Net.Http.HttpRequestException` for a failed connection or a transient status code (see `System.Net.HttpStatusCodeExtensions.IsTransient(System.Net.HttpStatusCode)`).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to extract the message from.<br />
>
><b>Returns:</b> <see langword="true" /> if retrying may succeed; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Not transient: a non-transient status code such as 404 or 401, a TLS or certificate failure (an `System.Security.Authentication.AuthenticationException` in the chain), an invalid response, and other I/O errors such as a full disk or `System.IO.FileNotFoundException`. A `System.Threading.Tasks.TaskCanceledException` is not either, because it usually means the caller cancelled; an `System.Net.Http.HttpClient` timeout carries a `System.TimeoutException` as its inner exception.<br>The status code of an `System.Net.Http.HttpRequestException` is read on every runtime that has it, including when this library's .NET Standard build runs on .NET 8 or 9. On .NET Framework, where it does not exist, an `System.Net.Http.HttpRequestException` counts as transient only when it wraps another exception, as a failed connection does and a failed status check does not.
#### ToXml
>```csharp
>XDocument ToXml(this Exception exception)
>```
><b>Summary:</b> Converts the exception and all its inner exceptions to an XML document representation.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to extract the message from.<br />
>
><b>Returns:</b> An `System.Xml.Linq.XDocument` containing the exception's message, stack trace, data, and inner exceptions in XML format.

<br />

## GuidExtensions
Extensions for the `System.Guid` struct.

>```csharp
>public static class GuidExtensions
>```

### Static Methods

#### ToStringLower
>```csharp
>string ToStringLower(this Guid value)
>```
><b>Summary:</b> Converts a GUID to its lowercase string representation in the format "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx".
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The GUID value to convert.<br />
>
><b>Returns:</b> A lowercase string representation of the GUID using the "D" format specifier (32 digits separated by hyphens).
#### ToStringUpper
>```csharp
>string ToStringUpper(this Guid value)
>```
><b>Summary:</b> Converts a GUID to its uppercase string representation in the format "XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX".
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The GUID value to convert.<br />
>
><b>Returns:</b> An uppercase string representation of the GUID using the "D" format specifier (32 digits separated by hyphens).

<br />

## IntegerExtensions
Extensions for the `System.Int32` class.

>```csharp
>public static class IntegerExtensions
>```

### Static Methods

#### GetFirstDayOfWeekNumberByYear
>```csharp
>DateTime GetFirstDayOfWeekNumberByYear(this int year, int weekNumber)
>```
><b>Summary:</b> Gets the date of the first day of an ISO 8601 week in the given year.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`year`&nbsp;&nbsp;-&nbsp;&nbsp;The year.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`weekNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The ISO week number (1–53).<br />
>
><b>Returns:</b> The `System.DateTime` of the Monday that starts the requested week.
>
><b>Remarks:</b> The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use `GetWeekYear`: `System.DateTime.Year` is another year for some days around New Year.
#### GetFirstDayOfWeekNumberByYearUi
>```csharp
>DateTime GetFirstDayOfWeekNumberByYearUi(this int year, int weekNumber)
>```
><b>Summary:</b> Gets the date of the first day of an ISO 8601 week in the given year. Use this variant when rendering dates for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`year`&nbsp;&nbsp;-&nbsp;&nbsp;The year.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`weekNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The ISO week number (1–53).<br />
>
><b>Returns:</b> The `System.DateTime` of the Monday that starts the requested week.
>
><b>Remarks:</b> The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use `GetWeekYear`: `System.DateTime.Year` is another year for some days around New Year.
#### GetLastDayOfWeekNumberByYear
>```csharp
>DateTime GetLastDayOfWeekNumberByYear(this int year, int weekNumber)
>```
><b>Summary:</b> Gets the date of the last day of an ISO 8601 week in the given year.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`year`&nbsp;&nbsp;-&nbsp;&nbsp;The year.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`weekNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The ISO week number (1–53).<br />
>
><b>Returns:</b> The `System.DateTime` of the Sunday that ends the requested week.
>
><b>Remarks:</b> The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use `GetWeekYear`: `System.DateTime.Year` is another year for some days around New Year.
#### GetLastDayOfWeekNumberByYearUi
>```csharp
>DateTime GetLastDayOfWeekNumberByYearUi(this int year, int weekNumber)
>```
><b>Summary:</b> Gets the date of the last day of an ISO 8601 week in the given year. Use this variant when rendering dates for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`year`&nbsp;&nbsp;-&nbsp;&nbsp;The year.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`weekNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The ISO week number (1–53).<br />
>
><b>Returns:</b> The `System.DateTime` of the Sunday that ends the requested week.
>
><b>Remarks:</b> The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use `GetWeekYear`: `System.DateTime.Year` is another year for some days around New Year.
#### GetMonthNameByMonthNumberUi
>```csharp
>string GetMonthNameByMonthNumberUi(this int month, bool pascalCased = False)
>```
><b>Summary:</b> Gets the month name by month number using the current UI culture. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`month`&nbsp;&nbsp;-&nbsp;&nbsp;The month.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pascalCased`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [pascal cased].<br />
>
><b>Returns:</b> The name of the month.
#### GetNumberOfWeeksByYear
>```csharp
>int GetNumberOfWeeksByYear(this int year)
>```
><b>Summary:</b> Gets the number of ISO 8601 weeks in the given year.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`year`&nbsp;&nbsp;-&nbsp;&nbsp;The year.<br />
>
><b>Returns:</b> 52 or 53 depending on the year.
>
><b>Remarks:</b> The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use `GetWeekYear`: `System.DateTime.Year` is another year for some days around New Year.
#### GetNumberOfWeeksByYearUi
>```csharp
>int GetNumberOfWeeksByYearUi(this int year)
>```
><b>Summary:</b> Gets the number of ISO 8601 weeks in the given year. Use this variant when rendering the value for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`year`&nbsp;&nbsp;-&nbsp;&nbsp;The year.<br />
>
><b>Returns:</b> 52 or 53 depending on the year.
>
><b>Remarks:</b> The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use `GetWeekYear`: `System.DateTime.Year` is another year for some days around New Year.
#### IsBinarySequence
>```csharp
>bool IsBinarySequence(this int number)
>```
><b>Summary:</b> Determines whether [is binary sequence] [the specified number].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`number`&nbsp;&nbsp;-&nbsp;&nbsp;The number.<br />
>
><b>Returns:</b> <see langword="true" /> if [is binary sequence] [the specified number]; otherwise, <see langword="false" />.
>
><b>Code usage:</b>
>```csharp
>bool value = number.IsBinarySequence();
>```
>
><b>Code example:</b>
>```csharp
>int number = 8;
>bool value = number.IsBinarySequence();
>```
#### IsEqual
>```csharp
>bool IsEqual(this int? a, int? b)
>```
><b>Summary:</b> Determines whether the specified a is equal.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;a.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The b.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified a is equal; otherwise, <see langword="false" />.
#### IsEven
>```csharp
>bool IsEven(this int number)
>```
><b>Summary:</b> Determines whether the specified number is even.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`number`&nbsp;&nbsp;-&nbsp;&nbsp;The number.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified number is even; otherwise, <see langword="false" />.
#### IsOdd
>```csharp
>bool IsOdd(this int number)
>```
><b>Summary:</b> Determines whether the specified number is odd.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`number`&nbsp;&nbsp;-&nbsp;&nbsp;The number.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified number is odd; otherwise, <see langword="false" />.
#### IsPrime
>```csharp
>bool IsPrime(this int number)
>```
><b>Summary:</b> Determines whether the specified number is prime.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`number`&nbsp;&nbsp;-&nbsp;&nbsp;The number.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified number is prime; otherwise, <see langword="false" />.

<br />

## ItemNotFoundException
The exception that is thrown when an item is not found.

>```csharp
>public class ItemNotFoundException : Exception, ISerializable
>```


<br />

## LongExtensions
Extensions for the `System.Int64` class.

>```csharp
>public static class LongExtensions
>```

### Static Methods

#### FromUnixTime
>```csharp
>DateTimeOffset FromUnixTime(this long valueInSeconds)
>```
><b>Summary:</b> Converts a unix time to a DateTimeOffset.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`valueInSeconds`&nbsp;&nbsp;-&nbsp;&nbsp;A long containing the value (in seconds) to convert.<br />
>
><b>Returns:</b> The DateTimeOffset value from a long in seconds.
>
><b>Code usage:</b>
>```csharp
>DateTimeOffset dateTimeOffset = value.FromUnixTime(value);
>```
>
><b>Code example:</b>
>```csharp
>long unixTime = 0; // Equivalent to 1-1-1970
>DateTimeOffset dateTimeOffset = unixTime.FromUnixTime();
>```
#### FromUnixTimeMs
>```csharp
>DateTimeOffset FromUnixTimeMs(this long valueInMs)
>```
><b>Summary:</b> Converts a unix time to a DateTimeOffset.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`valueInMs`&nbsp;&nbsp;-&nbsp;&nbsp;A long containing the value (in ms) to convert.<br />
>
><b>Returns:</b> The DateTimeOffset value from a long in ms.
>
><b>Code usage:</b>
>```csharp
>DateTimeOffset dateTimeOffset = value.FromUnixTimeMs(value);
>```
>
><b>Code example:</b>
>```csharp
>long unixTime = 0; // Equivalent to 1-1-1970
>DateTimeOffset dateTimeOffset = unixTime.FromUnixTimeMs();
>```
#### IsBinarySequence
>```csharp
>bool IsBinarySequence(this long number)
>```
><b>Summary:</b> Determines whether the value is a binary sequence (a power of two), meaning exactly one bit is set.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`number`&nbsp;&nbsp;-&nbsp;&nbsp;The number to evaluate.<br />
>
><b>Returns:</b> <see langword="true" /> if `number` is a positive power of two; otherwise, <see langword="false" />.

<br />

## NullException
The exception that is thrown when a value is null.

>```csharp
>public class NullException : Exception, ISerializable
>```


<br />

## ObjectExtensions
Extensions for the `System.Object` class.

>```csharp
>public static class ObjectExtensions
>```

### Static Methods

#### Clone
>```csharp
>T Clone(this T source, CloneStrategyType strategy = Json)
>```
><b>Summary:</b> Creates a copy of the object.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The object to clone or compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`strategy`&nbsp;&nbsp;-&nbsp;&nbsp;How to copy;  serializes and deserializes the object.<br />
>
><b>Returns:</b> The copy.
#### GetChangedPropertyNames
>```csharp
>IReadOnlyList<string> GetChangedPropertyNames(this T source, T other, IEnumerable<string> excludePropertyNames = null)
>```
><b>Summary:</b> Gets the paths of the properties whose values differ between two objects, compared as `System.ObjectExtensions.IsEquivalentTo``1(``0,``0,System.Collections.Generic.IEnumerable{System.String})` compares them; for example to log what an update changed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The object to clone or compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The object to compare with, typically the newer version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`excludePropertyNames`&nbsp;&nbsp;-&nbsp;&nbsp;Property names or paths to leave out of the comparison, such as ["ETag", "Address.Modified"];  compares every property.<br />
>
><b>Returns:</b> The paths of the differing properties, in declaration order; empty when the objects are equivalent.
>
><b>Remarks:</b> A nested property is written as a path, such as `Address.City`; a list item by its index, such as `Lines[2].Quantity`; and a dictionary entry by its key, such as `Settings[Theme]`. A list or set whose item count differs, or a set with an item the other lacks, is reported as a whole.
#### GetPropertyValue
>```csharp
>object GetPropertyValue(this object source, string propertyName)
>```
#### GetTypeFullName
>```csharp
>string GetTypeFullName(this object source)
>```
#### GetTypeName
>```csharp
>string GetTypeName(this object source)
>```
#### IsEquivalentTo
>```csharp
>bool IsEquivalentTo(this T source, T other, IEnumerable<string> excludePropertyNames = null)
>```
><b>Summary:</b> Determines whether two objects have the same values, comparing their public properties and fields recursively rather than by reference or by the type's own `System.Object.Equals(System.Object)`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The object to clone or compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The object to compare with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`excludePropertyNames`&nbsp;&nbsp;-&nbsp;&nbsp;Property names or paths to leave out of the comparison, such as ["ETag", "Address.Modified"];  compares every property.<br />
>
><b>Returns:</b> <see langword="true" /> if no compared property differs, or both objects are <see langword="null" />; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Simple values (numbers, strings, enums, dates, `System.Guid` and other `System` value types) are compared with `System.Object.Equals(System.Object)`. Other objects are compared property by property, so an entity whose `Equals` compares only its id still shows a changed name. Lists and arrays are compared item by item in order, sets regardless of order, and dictionaries by key. Files and directories are compared by full path. Objects of different runtime types are not equivalent. Reference cycles are safe; span properties are skipped. A property whose getter throws is a difference only when the other object's getter does not throw the same type of exception.<br>An excluded name skips that property at every depth (e.g. `"ETag"`); a dotted path skips one property (e.g. `"Address.Modified"`).
#### MapViaJson
>```csharp
>TTarget MapViaJson(this object source, JsonSerializerOptions options = null)
>```
><b>Summary:</b> Copies the object into another type with the same shape by serializing it to JSON and reading that back as `TTarget`, for example a DTO defined again in another assembly.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The object to convert. Can be .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`options`&nbsp;&nbsp;-&nbsp;&nbsp;The serializer options for both directions; the defaults when .<br />
>
><b>Returns:</b> The copy.
>
><b>Remarks:</b> Properties are matched by their JSON names; properties the target does not have are dropped, and target properties missing from the source keep their defaults.
#### ToStringNormalized
>```csharp
>string ToStringNormalized(this object value)
>```
><b>Summary:</b> Converts an object to its string representation with normalized line endings.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The object to convert. Can be .<br />
>
><b>Returns:</b> A string representation of the object with environment-specific line endings, or `System.String.Empty` if the value or its string representation is <see langword="null" />.
>
><b>Remarks:</b> This method ensures that all line endings in the resulting string are normalized to `System.Environment.NewLine`.
#### ToStringTrimmed
>```csharp
>string ToStringTrimmed(this object source)
>```
><b>Summary:</b> Converts an object to its string representation with leading and trailing whitespace removed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The object to convert. Can be .<br />
>
><b>Returns:</b> A trimmed string representation of the object, or `System.String.Empty` if the source or its string representation is <see langword="null" />.

<br />

## PermissionException
The exception that is thrown when permission is not fulfilled.

>```csharp
>public class PermissionException : Exception, ISerializable
>```


<br />

## StringExtensions
Extensions for the string class.

>```csharp
>public static class StringExtensions
>```

### Static Methods

#### Alphabetize
>```csharp
>string Alphabetize(this string value)
>```
><b>Summary:</b> Sorts letters in the string alphabetically.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string sorted alphabetically.
#### Base64Decode
>```csharp
>string Base64Decode(this string base64EncodedData)
>```
><b>Summary:</b> Decodes the `base64EncodedData`<see langword="string" /> using UTF8.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`base64EncodedData`&nbsp;&nbsp;-&nbsp;&nbsp;The Base64 encoded data.<br />
#### Base64Decode
>```csharp
>string Base64Decode(this string base64EncodedData, Encoding encoding)
>```
><b>Summary:</b> Decodes the `base64EncodedData` using the specified `encoding`
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`base64EncodedData`&nbsp;&nbsp;-&nbsp;&nbsp;The Base64 encoded data.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`encoding`&nbsp;&nbsp;-&nbsp;&nbsp;The encoding.<br />
#### Base64Encode
>```csharp
>string Base64Encode(this string value)
>```
><b>Summary:</b> Encodes the `value` to Base64 in UTF8.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### Base64Encode
>```csharp
>string Base64Encode(this string value, Encoding encoding)
>```
><b>Summary:</b> Encodes the `value` to Base64 using the specified `encoding`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`encoding`&nbsp;&nbsp;-&nbsp;&nbsp;The encoding.<br />
#### CamelCase
>```csharp
>string CamelCase(this string value)
>```
><b>Summary:</b> Converts the string to camel case format (first letter lowercase, subsequent words capitalized).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string in camel case format (e.g., "helloWorld").
#### Contains
>```csharp
>bool Contains(this string value, string containsValue, bool ignoreCaseSensitive = True)
>```
><b>Summary:</b> Determines whether a string contains a specified value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`containsValue`&nbsp;&nbsp;-&nbsp;&nbsp;The string to compare with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCaseSensitive`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  ignore case sensitive.<br />
>
><b>Returns:</b> <see langword="true" /> if input string contains a value from specified value; otherwise, <see langword="false" />.
#### Contains
>```csharp
>bool Contains(this string value, char[] containsValues, bool ignoreCaseSensitive = True)
>```
><b>Summary:</b> Determines whether a chars contains all specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`containsValues`&nbsp;&nbsp;-&nbsp;&nbsp;The chars to compare with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCaseSensitive`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  ignore case sensitive.<br />
>
><b>Returns:</b> <see langword="true" /> if input string contains a value from specified char-values; otherwise, <see langword="false" />.
#### Contains
>```csharp
>bool Contains(this string value, string[] containsValues, bool ignoreCaseSensitive = True)
>```
><b>Summary:</b> Determines whether a string contains all specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`containsValues`&nbsp;&nbsp;-&nbsp;&nbsp;The strings to compare with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCaseSensitive`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  ignore case sensitive.<br />
>
><b>Returns:</b> <see langword="true" /> if input string contains a value from specified string-values; otherwise, <see langword="false" />.
#### ContainsAll
>```csharp
>bool ContainsAll(this string value, IEnumerable<string> values, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Determines whether the string contains every one of `values`, for example to match a list item against all the words typed in a search box.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The texts to look for;  entries are ignored.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;How to compare; ordinal by default.<br />
>
><b>Returns:</b> <see langword="true" /> if the string contains all of the values, or there are no values; otherwise, <see langword="false" />, always when the string is <see langword="null" />.
#### ContainsAny
>```csharp
>bool ContainsAny(this string value, IEnumerable<string> values, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Determines whether the string contains at least one of `values`, for example to filter a list by the words typed in a search box.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The texts to look for;  entries are ignored.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;How to compare; ordinal by default.<br />
>
><b>Returns:</b> <see langword="true" /> if the string contains any of the values; otherwise, <see langword="false" />, also when the string is <see langword="null" /> or there are no values.
#### ContainsTemplatePattern
>```csharp
>bool ContainsTemplatePattern(this string value, TemplatePatternType templatePatternType = HardBrackets)
>```
><b>Summary:</b> Determines if the provided string contains specific template patterns based on the specified TemplatePatternType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templatePatternType`&nbsp;&nbsp;-&nbsp;&nbsp;The type of template pattern to look for. Defaults to HardBrackets.<br />
>
><b>Returns:</b> True if the string contains the specified template pattern; otherwise, false.
#### Cut
>```csharp
>string Cut(this string value, int maxLength, string appendValue = ...)
>```
><b>Summary:</b> Cuts the specified value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxLength`&nbsp;&nbsp;-&nbsp;&nbsp;Length of the max.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appendValue`&nbsp;&nbsp;-&nbsp;&nbsp;The append value.<br />
>
><b>Returns:</b> The string that is cutoff by the max-length and appended with the appendValue.
#### EnsureEndsWithColon
>```csharp
>string EnsureEndsWithColon(this string value)
>```
><b>Summary:</b> Ensures the string-value ends with a ':'.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### EnsureEndsWithDot
>```csharp
>string EnsureEndsWithDot(this string value)
>```
><b>Summary:</b> Ensures the string-value ends with a '.'.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### EnsureEnvironmentNewLines
>```csharp
>string EnsureEnvironmentNewLines(this string value)
>```
><b>Summary:</b> Ensure the newline characters are the platform dependent System.Environment.Newline.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Remarks:</b> This method transform Windows, Unix, Mac newline characters to the platform dependent System.Environment.Newline. "\r\n" (\u000D\u000A) for Windows "\n" (\u000A) for Unix "\r" (\u000D) for Mac
#### EnsureEnvironmentNewLinesAndSplit
>```csharp
>string[] EnsureEnvironmentNewLinesAndSplit(this string value)
>```
><b>Summary:</b> Normalizes all line endings to the current environment's newline format and splits the string into an array of lines.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> An array of strings where each element represents a line from the original string, split using `System.Environment.NewLine`.
#### EnsureFirstCharacterToLower
>```csharp
>string EnsureFirstCharacterToLower(this string value)
>```
><b>Summary:</b> Ensures the first character to lower.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### EnsureFirstCharacterToUpper
>```csharp
>string EnsureFirstCharacterToUpper(this string value)
>```
><b>Summary:</b> Ensures the first character to upper.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### EnsureFirstCharacterToUpperAndPlural
>```csharp
>string EnsureFirstCharacterToUpperAndPlural(this string value)
>```
><b>Summary:</b> Ensures the first character to upper and plural.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### EnsureFirstCharacterToUpperAndSingular
>```csharp
>string EnsureFirstCharacterToUpperAndSingular(this string value)
>```
><b>Summary:</b> Ensures the first character to upper and singular.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### EnsurePlural
>```csharp
>string EnsurePlural(this string value)
>```
><b>Summary:</b> Ensures the plural.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### EnsureSingular
>```csharp
>string EnsureSingular(this string value)
>```
><b>Summary:</b> Ensures the singular.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### FormatWith
>```csharp
>string FormatWith(this string template, string arg0, string arg1 = null, string arg2 = null, string arg3 = null, string arg4 = null, string arg5 = null, string arg6 = null, string arg7 = null, string arg8 = null, string arg9 = null, StringComparison comparison = OrdinalIgnoreCase, string arg0Name = null, string arg1Name = null, string arg2Name = null, string arg3Name = null, string arg4Name = null, string arg5Name = null, string arg6Name = null, string arg7Name = null, string arg8Name = null, string arg9Name = null)
>```
><b>Summary:</b> Formats a string template by replacing placeholders with corresponding argument values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`template`&nbsp;&nbsp;-&nbsp;&nbsp;The format string containing placeholders.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg0`&nbsp;&nbsp;-&nbsp;&nbsp;The first required argument to replace a placeholder.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg1`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg2`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg3`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg4`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg5`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg6`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg7`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg8`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg9`&nbsp;&nbsp;-&nbsp;&nbsp;Optional argument for placeholder replacement.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;Use comparison with default  for key matching.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg0Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of , provided via .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg1Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg2Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg3Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg4Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg5Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg6Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg7Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg8Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arg9Name`&nbsp;&nbsp;-&nbsp;&nbsp;The name of  (if provided), automatically inferred.<br />
>
><b>Returns:</b> A formatted string where placeholders in `template` are replaced with corresponding argument values.
>
><b>Remarks:</b> - The method extracts placeholders from the template and ensures that the provided arguments match the placeholders.<br /> - Named placeholders (e.g., '{argName}') and indexed placeholders (e.g., '{0}') are supported.<br /> - Argument names are inferred using the `System.Runtime.CompilerServices.CallerArgumentExpressionAttribute` for better debugging.
#### GetAfter
>```csharp
>string GetAfter(this string value, string marker, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Gets the text after the first `marker`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`marker`&nbsp;&nbsp;-&nbsp;&nbsp;The text to look for.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;How to match the marker; ordinal by default.<br />
>
><b>Returns:</b> The text after the marker, which may be empty; or <see langword="null" /> when the marker is missing.
#### GetBefore
>```csharp
>string GetBefore(this string value, string marker, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Gets the text before the first `marker`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`marker`&nbsp;&nbsp;-&nbsp;&nbsp;The text to look for.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;How to match the marker; ordinal by default.<br />
>
><b>Returns:</b> The text before the marker, which may be empty; or <see langword="null" /> when the marker is missing.
#### GetStringFormatParameterLiteralCount
>```csharp
>int GetStringFormatParameterLiteralCount(this string value)
>```
><b>Summary:</b> Counts the unique literal (non-numeric) placeholders in a string format pattern (e.g., {name}, {value}).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The count of unique literal placeholders, or -1 if the string is invalid or placeholders are unbalanced.
#### GetStringFormatParameterNumericCount
>```csharp
>int GetStringFormatParameterNumericCount(this string value)
>```
><b>Summary:</b> Counts the unique numeric placeholders in a string format pattern (e.g., {0}, {1}, {2}).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The count of unique numeric placeholders, or -1 if the string is invalid or placeholders are unbalanced.
#### GetStringFormatParameterTemplatePlaceholders
>```csharp
>List<string> GetStringFormatParameterTemplatePlaceholders(this string value, bool useDoubleBracket = True)
>```
><b>Summary:</b> Extracts all template placeholders from a string format pattern using curly braces notation.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useDoubleBracket`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , matches double-bracket placeholders ({{placeholder}}); otherwise matches single-bracket placeholders ({placeholder}).<br />
>
><b>Returns:</b> A list of all template placeholders found in the string.
#### GetTemplateKeys
>```csharp
>IList<string> GetTemplateKeys(this string value, TemplatePatternType templatePatternType = HardBrackets, bool includeTemplatePattern = False)
>```
><b>Summary:</b> Extracts template keys from the provided string based on the specified TemplatePatternType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templatePatternType`&nbsp;&nbsp;-&nbsp;&nbsp;The type of template pattern to use for extraction. Defaults to HardBrackets.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeTemplatePattern`&nbsp;&nbsp;-&nbsp;&nbsp;Indicates whether to include the template pattern in the returned keys.<br />
>
><b>Returns:</b> A list of extracted template keys. If no keys are found, an empty list is returned.
#### GetUniqueTemplateKeysWithOccurrence
>```csharp
>IDictionary<string, int> GetUniqueTemplateKeysWithOccurrence(this string value, TemplatePatternType templatePatternType = HardBrackets, bool includeTemplatePattern = False)
>```
><b>Summary:</b> Gets unique template keys from the input string and counts their occurrences.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templatePatternType`&nbsp;&nbsp;-&nbsp;&nbsp;The type of template pattern to match.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeTemplatePattern`&nbsp;&nbsp;-&nbsp;&nbsp;Determines whether to include the template pattern itself.<br />
>
><b>Returns:</b> A dictionary where keys are unique template keys, and values are the number of times each key appears in the input string.
#### GetValueBetweenLessAndGreaterThanCharsIfExist
>```csharp
>string GetValueBetweenLessAndGreaterThanCharsIfExist(this string value)
>```
><b>Summary:</b> Extracts the content between the first less-than (&lt;) and greater-than (&gt;) characters if they exist.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The content between &lt; and &gt; characters, or the original string if no such pattern exists.
#### GetValueBetweenLessAndGreaterThanCharsIfExist
>```csharp
>ReadOnlySpan<char> GetValueBetweenLessAndGreaterThanCharsIfExist(this ReadOnlySpan<char> value)
>```
><b>Summary:</b> Gets the content between the first less-than and greater-than characters in a span.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The span to search within.<br />
>
><b>Returns:</b> The content between &lt; and &gt; characters, or the original span.
#### Humanize
>```csharp
>string Humanize(this string value)
>```
><b>Summary:</b> Humanizes (make more human-readable) an identifier-style string in either camel case or snake case. For example, CamelCase will be converted to Camel Case and Snake_Case will be converted to Snake Case.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> A `System.String` humanized.
#### IndexersOf
>```csharp
>int[] IndexersOf(this string value, string pattern, bool ignoreCaseSensitive = True, bool useEndOfPatternToMatch = False)
>```
><b>Summary:</b> Finds all indexes of a pattern within the string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pattern`&nbsp;&nbsp;-&nbsp;&nbsp;The pattern to search for.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCaseSensitive`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , performs case-insensitive matching.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useEndOfPatternToMatch`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , returns the index at the end of each pattern match; otherwise returns the start index.<br />
>
><b>Returns:</b> An array of integers representing all indexes where the pattern was found.
#### IndexersOf
>```csharp
>int[] IndexersOf(this ReadOnlySpan<char> value, ReadOnlySpan<char> pattern, StringComparison comparison = OrdinalIgnoreCase)
>```
><b>Summary:</b> Finds all indexes of a pattern within the span without allocating a new string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The span to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pattern`&nbsp;&nbsp;-&nbsp;&nbsp;The pattern to search for.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;The string comparison type to use.<br />
>
><b>Returns:</b> An array of integers representing all start indexes where the pattern was found.
#### JavaScriptDecode
>```csharp
>string JavaScriptDecode(this string javaScript, bool htmlDecode)
>```
><b>Summary:</b> Decodes a JavaScript string by unescaping special characters.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`javaScript`&nbsp;&nbsp;-&nbsp;&nbsp;The JavaScript string to encode.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`htmlDecode`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , also performs HTML decoding before unescaping JavaScript characters.<br />
>
><b>Returns:</b> The decoded JavaScript string.
#### JavaScriptEncode
>```csharp
>string JavaScriptEncode(this string javaScript, bool htmlEncode)
>```
><b>Summary:</b> Encodes a JavaScript string by escaping special characters.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`javaScript`&nbsp;&nbsp;-&nbsp;&nbsp;The JavaScript string to encode.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`htmlEncode`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , also performs HTML encoding on the result.<br />
>
><b>Returns:</b> The encoded JavaScript string.
#### NormalizeAccents
>```csharp
>string NormalizeAccents(this string value)
>```
><b>Summary:</b> Normalizes the accents.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string that is normalize for accent-letter.
#### NormalizeAccents
>```csharp
>string NormalizeAccents(this string value, LetterAccentType letterAccentType, bool decode, bool forLower, bool forUpper)
>```
><b>Summary:</b> Normalizes the accents.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`letterAccentType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the letter accent.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decode`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [decode].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`forLower`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [for lower].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`forUpper`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [for upper].<br />
>
><b>Returns:</b> The string that is normalize for accent-letter.
#### NormalizePascalCase
>```csharp
>string NormalizePascalCase(this string value)
>```
><b>Summary:</b> Converts a string from camel case to a string where space is inserted before each capital letter.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string with space inserted before each capital letter.
#### ParseDateFromIso8601
>```csharp
>DateTime ParseDateFromIso8601(this string value)
>```
><b>Summary:</b> Parses a string in ISO 8601 format to a `System.DateTime` object.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> A `System.DateTime` object representing the parsed date.
#### PascalCase
>```csharp
>string PascalCase(this string value, bool removeSeparators = False)
>```
><b>Summary:</b> Converts the string to Pascal case format (each word capitalized) using default separators (space, hyphen, underscore).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`removeSeparators`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , removes all separator characters from the result.<br />
>
><b>Returns:</b> The string in Pascal case format (e.g., "HelloWorld" or "Hello World").
#### PascalCase
>```csharp
>string PascalCase(this string value, char[] separators, bool removeSeparators = False)
>```
><b>Summary:</b> Converts the string to Pascal case format (each word capitalized) using custom separator characters.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`separators`&nbsp;&nbsp;-&nbsp;&nbsp;An array of characters to use as word separators.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`removeSeparators`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , removes all separator characters from the result.<br />
>
><b>Returns:</b> The string in Pascal case format.
#### RemoveAnsiEscapeSequences
>```csharp
>string RemoveAnsiEscapeSequences(this string value)
>```
><b>Summary:</b> Removes ANSI escape sequences, such as colour codes, from text captured from a terminal, a process or an SSH session.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The text without escape sequences.
>
><b>Remarks:</b> Removes control sequences (`ESC [` … such as `ESC [32m`), operating-system commands (`ESC ]` … ended by `BEL` or `ESC \`, such as a window title) and other escapes such as `ESC ( B` (character set) and `ESC 7` / `ESC 8` (save and restore the cursor).
#### RemoveDataCrap
>```csharp
>string RemoveDataCrap(this string value)
>```
><b>Summary:</b> Removes the data crap.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string without non-printable character.
#### RemoveEnd
>```csharp
>string RemoveEnd(this string value, string endValue, bool ignoreCaseSensitive = True)
>```
><b>Summary:</b> Remove a specified string from the string if occure in the end of the string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endValue`&nbsp;&nbsp;-&nbsp;&nbsp;The string to compare with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCaseSensitive`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  ignore case sensitive.<br />
>
><b>Returns:</b> The string that remains after a specified string are removed from the end of the current string.
#### RemoveEndingSlashIfExist
>```csharp
>string RemoveEndingSlashIfExist(this string value)
>```
><b>Summary:</b> Removes the ending slash if exist.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### RemoveNewLines
>```csharp
>string RemoveNewLines(this string value)
>```
><b>Summary:</b> Remove the newline characters with the string.Empty.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Remarks:</b> This method don't use the platform dependent System.Environment.Newline but instead works for all platforms as Windows, Unix and Mac. "\r\n" (\u000D\u000A) for Windows "\n" (\u000A) for Unix "\r" (\u000D) for Mac
#### RemoveNonPrintableCharacter
>```csharp
>string RemoveNonPrintableCharacter(this string value)
>```
><b>Summary:</b> Removes the non-printable character.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string without non-printable character.
#### RemoveStart
>```csharp
>string RemoveStart(this string value, string startValue, bool ignoreCaseSensitive = True)
>```
><b>Summary:</b> Remove a specified string from the string if occurs in the start of the string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startValue`&nbsp;&nbsp;-&nbsp;&nbsp;The string to compare with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCaseSensitive`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  ignore case sensitive.<br />
>
><b>Returns:</b> The string that remains after a specified string are removed from the start of the current string.
#### Replace
>```csharp
>string Replace(this string source, IEnumerable<string> oldValues, string newValue, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Replaces multiple old string values with a single new value using the specified string comparison type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The source string to perform replacements on.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`oldValues`&nbsp;&nbsp;-&nbsp;&nbsp;An enumerable collection of strings to be replaced. Null or empty values in the collection are ignored.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`newValue`&nbsp;&nbsp;-&nbsp;&nbsp;The string to replace all occurrences of the old values with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;The string comparison type to use when finding matches. Defaults to .<br />
>
><b>Returns:</b> A string with all occurrences of the old values replaced with the new value, or the original source if it is null/empty or oldValues is null.
#### ReplaceAt
>```csharp
>string ReplaceAt(this string value, int index, char newChar)
>```
><b>Summary:</b> Replaces at.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`index`&nbsp;&nbsp;-&nbsp;&nbsp;The index.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`newChar`&nbsp;&nbsp;-&nbsp;&nbsp;The new character.<br />
#### ReplaceMany
>```csharp
>string ReplaceMany(this string value, IDictionary<string, string> replacements)
>```
><b>Summary:</b> Returns a new string in which all occurrences of specified strings are replaced by other specified strings.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`replacements`&nbsp;&nbsp;-&nbsp;&nbsp;The replacements definition.<br />
>
><b>Returns:</b> The filtered string.
#### ReplaceMany
>```csharp
>string ReplaceMany(this string value, char[] chars, char replacement)
>```
><b>Summary:</b> Returns a new string in which all occurrences of specified characters are replaced by a specified character.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`chars`&nbsp;&nbsp;-&nbsp;&nbsp;The characters to replace.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`replacement`&nbsp;&nbsp;-&nbsp;&nbsp;The replacement character.<br />
>
><b>Returns:</b> The filtered string.
#### ReplaceNewLines
>```csharp
>string ReplaceNewLines(this string value, string newValue)
>```
><b>Summary:</b> Replace the newline characters with the newValue.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`newValue`&nbsp;&nbsp;-&nbsp;&nbsp;The new value for NewLine.<br />
>
><b>Remarks:</b> This method don't use the platform dependent System.Environment.Newline but instead works for all platforms as Windows, Unix and Mac. "\r\n" (\u000D\u000A) for Windows "\n" (\u000A) for Unix "\r" (\u000D) for Mac
#### ReplaceTemplateKeyWithValue
>```csharp
>string ReplaceTemplateKeyWithValue(this string value, string templateKey, string templateValue, TemplatePatternType templatePatternType = HardBrackets)
>```
><b>Summary:</b> Replaces a template key in the input string with a specified template value based on the given template pattern type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templateKey`&nbsp;&nbsp;-&nbsp;&nbsp;The template key to be replaced.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templateValue`&nbsp;&nbsp;-&nbsp;&nbsp;The value to replace the template key with.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templatePatternType`&nbsp;&nbsp;-&nbsp;&nbsp;The type of template pattern to match in the input string.<br />
>
><b>Returns:</b> The modified input string with the template key replaced by the template value.
#### ReplaceTemplateKeysWithValues
>```csharp
>string ReplaceTemplateKeysWithValues(this string value, IDictionary<string, string> templateKeyValues, TemplatePatternType templatePatternType = HardBrackets)
>```
><b>Summary:</b> Replaces multiple template keys in the input string with their corresponding template values based on the given template pattern type and a dictionary of key-value pairs.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templateKeyValues`&nbsp;&nbsp;-&nbsp;&nbsp;A dictionary of key-value pairs where keys are template keys
            and values are the replacements for those keys.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`templatePatternType`&nbsp;&nbsp;-&nbsp;&nbsp;The type of template pattern to match in the input string.<br />
>
><b>Returns:</b> The modified input string with template keys replaced by their corresponding template values.
#### SetStringFormatParameterTemplatePlaceholders
>```csharp
>string SetStringFormatParameterTemplatePlaceholders(this string value, IDictionary<string, string> replacements, bool useDoubleBracket = True, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Replaces template placeholders in a string with their corresponding values from a dictionary.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`replacements`&nbsp;&nbsp;-&nbsp;&nbsp;A dictionary mapping placeholder names to their replacement values.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useDoubleBracket`&nbsp;&nbsp;-&nbsp;&nbsp;If set to , replaces double-bracket placeholders ({{placeholder}}); otherwise replaces single-bracket placeholders ({placeholder}).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;The string comparison method used for key matching. Defaults to .<br />
>
><b>Returns:</b> The string with all matched placeholders replaced by their corresponding values.
#### SplitIntoWords
>```csharp
>IReadOnlyList<string> SplitIntoWords(this string value)
>```
><b>Summary:</b> Splits an identifier-like text into its words. A word ends at any character that is not a letter or a digit (which is dropped), where a lower-case letter or a digit is followed by an upper-case letter ("myPet" gives "my", "Pet"), and before the last upper-case letter of an acronym that is followed by a lower-case letter ("XMLParser" gives "XML", "Parser").
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The words in order, as written; an empty list for <see langword="null" /> or empty text.
>
><b>Code example:</b>
>```csharp
>"getPetById".SplitIntoWords();   // ["get", "Pet", "By", "Id"]
>"XMLParser.v2".SplitIntoWords(); // ["XML", "Parser", "v2"]
>```
#### ToCasingStyle
>```csharp
>string ToCasingStyle(this string value, CasingStyle casingStyle)
>```
><b>Summary:</b> Converts an identifier-like text to the given casing style. The text is split into words with `System.StringExtensions.SplitIntoWords(System.String)`, so any input style works ("myPetStore", "my-pet-store", "MY_PET_STORE", "my.pet store").
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`casingStyle`&nbsp;&nbsp;-&nbsp;&nbsp;The casing style to produce.  returns the text unchanged.<br />
>
><b>Returns:</b> The converted text; <see langword="null" /> or empty text is returned as it is.
>
><b>Remarks:</b> Each word is re-cased as a whole, so acronyms lose their capitals: "XMLParser" becomes "XmlParser" in PascalCase. Casing uses `Atc.Helpers.InvariantCasingHelper`, so the result is the same on every platform.<br>Unlike `System.StringExtensions.PascalCase(System.String,System.Boolean)` and `System.StringExtensions.CamelCase(System.String)`, which only split at separators, this method also splits at case changes, digits followed by capitals and any other non-alphanumeric character.
>
><b>Code example:</b>
>```csharp
>"getPetById".ToCasingStyle(CasingStyle.PascalCase);       // "GetPetById"
>"XMLParser".ToCasingStyle(CasingStyle.CamelCase);         // "xmlParser"
>"MyPetStore".ToCasingStyle(CasingStyle.KebabCase);        // "my-pet-store"
>"my-pet-store".ToCasingStyle(CasingStyle.SnakeCase);      // "my_pet_store"
>"myPetStore".ToCasingStyle(CasingStyle.UpperSnakeCase);   // "MY_PET_STORE"
>```
#### ToEnumByNameOrDefault
>```csharp
>TEnum ToEnumByNameOrDefault(this string value, TEnum defaultValue = null, bool ignoreCase = True)
>```
><b>Summary:</b> Converts the string to the enum value with that name, accepting names only, or returns `defaultValue` when the string is <see langword="null" />, blank, a number, or not a name of `TEnum`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`defaultValue`&nbsp;&nbsp;-&nbsp;&nbsp;The value to return when  is not a name of .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  (the default), the name is matched case-insensitively; set it to  to require an exact match.<br />
>
><b>Returns:</b> The enum value with that name, or `defaultValue`.
>
><b>Remarks:</b> Use it to map a name from another system, such as a string value from an API, onto your own enum. Unlike `System.StringExtensions.ToEnumOrDefault``1(System.String,``0,System.Boolean)`, a number such as "3" gives `defaultValue` even when it is a defined value, so the result never depends on the order or the numeric values of the enum members.<br>The trimmed string must equal one of the names of `TEnum`, compared with `System.StringComparison.Ordinal`, or `System.StringComparison.OrdinalIgnoreCase` when `ignoreCase` is set, as it is by default: an API often writes `online` for a member named `Online`. Pass <see langword="false" /> to require an exact match. For a `System.FlagsAttribute` enum, a comma-separated combination such as "Read, Write" is accepted when every part is a name; for any other enum, a comma-separated list gives `defaultValue`.<br>When names differ only in case, such as `Ok` and `OK`, the name written exactly wins, and a name that matches both only when case is ignored, such as "ok", gives `defaultValue` instead of picking one of them.
#### ToEnumByWireValueOrDefault
>```csharp
>TEnum ToEnumByWireValueOrDefault(this string value, TEnum defaultValue = null, bool ignoreCase = True)
>```
><b>Summary:</b> Converts the string to the enum value with that value on the wire, as set by `System.Text.Json.Serialization.JsonStringEnumMemberNameAttribute` or `System.Runtime.Serialization.EnumMemberAttribute`, or returns `defaultValue` when the string is <see langword="null" />, blank or no such value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`defaultValue`&nbsp;&nbsp;-&nbsp;&nbsp;The value to return when  is not a value of  on the wire.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  (the default), the value is matched case-insensitively; set it to  to require an exact match.<br />
>
><b>Returns:</b> The enum value with that value on the wire, or `defaultValue`.
>
><b>Remarks:</b> Use it to map a value from an API, such as "in-maintenance", onto a member that carries it, such as `[EnumMember(Value = "in-maintenance")] InMaintenance`. It accepts the names Atc's `Atc.Serialization.JsonConverters.StringEnumMemberJsonConverter`1` reads: the `System.Text.Json.Serialization.JsonStringEnumMemberNameAttribute` name, else the `System.Runtime.Serialization.EnumMemberAttribute` value, and also the member name, so it suits a member without an attribute too.<br>The string is trimmed and matched case-insensitively unless `ignoreCase` is <see langword="false" />. An exact match wins, and a string that matches members with different values only when case is ignored, such as "ACTIVE" for "active" and "Active", gives `defaultValue`. A value on the wire written exactly also wins over another member's name. A number gives `defaultValue` unless it is a member's value on the wire, such as `[EnumMember(Value = "3")]`. Unlike `System.StringExtensions.ToEnumByNameOrDefault``1(System.String,``0,System.Boolean)`, a comma-separated list is never split, also not for a `System.FlagsAttribute` enum, because a value on the wire may contain a comma.
#### ToEnumOrDefault
>```csharp
>TEnum ToEnumOrDefault(this string value, TEnum defaultValue = null, bool ignoreCase = True)
>```
><b>Summary:</b> Converts the string to the enum value with that name, or returns `defaultValue` when the string is <see langword="null" />, blank, or not a defined value of `TEnum`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`defaultValue`&nbsp;&nbsp;-&nbsp;&nbsp;The value to return when  cannot be converted.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , the name is matched case-insensitively.<br />
>
><b>Returns:</b> The matching enum value, or `defaultValue`.
>
><b>Remarks:</b> Unlike `System.Enum.TryParse``1(System.String,System.Boolean,``0@)`, a number that is not a defined value (e.g. "42") gives `defaultValue` rather than an undefined enum value. A number that is a defined value (e.g. "1") gives that value. Named combinations of a `System.FlagsAttribute` enum, such as "Read, Write", are accepted; a comma-separated list for any other enum gives `defaultValue`. Leading and trailing white space is ignored.<br>To accept names only, for example when mapping a string from an API onto your own enum, use `System.StringExtensions.ToEnumByNameOrDefault``1(System.String,``0,System.Boolean)`.
#### ToLines
>```csharp
>string[] ToLines(this string value)
>```
><b>Summary:</b> Splits the specified text into r, n or rn separated lines.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> An array whose elements contain the substrings from this instance that are delimited by one or more characters in separator.
#### ToSha256Hex
>```csharp
>string ToSha256Hex(this string value, Encoding encoding = null, bool lowerCase = True)
>```
><b>Summary:</b> Computes the SHA-256 hash of the text as hex, for example as a cache key or to detect a changed value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`encoding`&nbsp;&nbsp;-&nbsp;&nbsp;How to turn the text into bytes; UTF-8 by default.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`lowerCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , the hex is lower case (the default); otherwise upper case.<br />
>
><b>Returns:</b> The 64-character hex hash.
>
><b>Remarks:</b> Not for passwords: use a slow, salted password hash for those.
#### ToStream
>```csharp
>Stream ToStream(this string value)
>```
><b>Summary:</b> Converts to stream.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
#### ToStreamFromBase64
>```csharp
>Stream ToStreamFromBase64(this string base64Data)
>```
><b>Summary:</b> Converts to stream from base64.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`base64Data`&nbsp;&nbsp;-&nbsp;&nbsp;The base64 data.<br />
#### TrimExtended
>```csharp
>string TrimExtended(this string value)
>```
><b>Summary:</b> TrimExtended removes all leading and trailing white-space. and multi-space characters from the current System.String object.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string that remains after all white-space characters. are removed from the start and end and multi-space characters of the current string. If no characters can be trimmed from the current instance, the method returns the current instance unchanged.
#### TrimSpecial
>```csharp
>string TrimSpecial(this string value)
>```
><b>Summary:</b> TrimSpecial removes some doubles chars and none readable chars.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The string without none readable chars etc.
#### TrimToNull
>```csharp
>string TrimToNull(this string value)
>```
><b>Summary:</b> Removes all leading and trailing white-space characters, and returns <see langword="null" /> when nothing is left. Use it for user input such as a search or a filter, so a value of only spaces is treated as not set rather than sent on.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The trimmed value, or <see langword="null" /> when `value` is <see langword="null" />, empty or consists only of white-space characters.
#### Truncate
>```csharp
>string Truncate(this string value, int maxLength, string appendValue = ...)
>```
><b>Summary:</b> Truncates the specified maximum length.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxLength`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum length.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`appendValue`&nbsp;&nbsp;-&nbsp;&nbsp;The append value.<br />
#### Truncate
>```csharp
>ReadOnlySpan<char> Truncate(this ReadOnlySpan<char> value, int maxLength)
>```
><b>Summary:</b> Truncates the span to the specified maximum length.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The span to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxLength`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum length.<br />
>
><b>Returns:</b> The truncated span, or the original if shorter than `maxLength`.
#### TruncateAt
>```csharp
>string TruncateAt(this string value, string marker, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Cuts the string off at the first `marker`, for example to drop a signature or a footer; the string is returned whole when the marker is missing.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`marker`&nbsp;&nbsp;-&nbsp;&nbsp;The text to cut at; it is not part of the result.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;How to match the marker; ordinal by default.<br />
>
><b>Returns:</b> The text before the marker, or `value` when the marker is missing.
#### TryGetBetween
>```csharp
>bool TryGetBetween(this string value, string startMarker, string endMarker, out string result, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Gets the text between the first `startMarker` and the first `endMarker` after it, for example a value in the output of a command or a log line.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startMarker`&nbsp;&nbsp;-&nbsp;&nbsp;The text just before the wanted text.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endMarker`&nbsp;&nbsp;-&nbsp;&nbsp;The text just after the wanted text.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;The text between the markers, which may be empty;  when a marker is missing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;How to match the markers; ordinal by default.<br />
>
><b>Returns:</b> <see langword="true" /> if both markers were found; otherwise, <see langword="false" />.
#### TryParseDate
>```csharp
>bool TryParseDate(this string value, out DateTime dateTime)
>```
><b>Summary:</b> Attempts to parse a string to a `System.DateTime` object using the English culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the  object if parsing succeeded; otherwise, .<br />
>
><b>Returns:</b> <see langword="true" /> if the string was successfully parsed; otherwise, <see langword="false" />.
#### TryParseDate
>```csharp
>bool TryParseDate(this string value, out DateTime dateTime, CultureInfo cultureInfo, DateTimeStyles dateTimeStyles = None)
>```
><b>Summary:</b> Attempts to parse a string to a `System.DateTime` object using the specified culture and styles.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the  object if parsing succeeded; otherwise, .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture-specific format information.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTimeStyles`&nbsp;&nbsp;-&nbsp;&nbsp;The style elements that can be present in the input string. Defaults to .<br />
>
><b>Returns:</b> <see langword="true" /> if the string was successfully parsed; otherwise, <see langword="false" />.
#### TryParseDateFromIso8601
>```csharp
>bool TryParseDateFromIso8601(this string value, out DateTime dateTime)
>```
><b>Summary:</b> Attempts to parse a string in ISO 8601 format to a `System.DateTime` object.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dateTime`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the  object if parsing succeeded; otherwise, the default value.<br />
>
><b>Returns:</b> <see langword="true" /> if the string was successfully parsed; otherwise, <see langword="false" />.
#### TryParseEnumByName
>```csharp
>bool TryParseEnumByName(this string value, out TEnum result)
>```
><b>Summary:</b> Tries to convert the string to the enum value with that name, accepting names only.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the enum value with that name; otherwise, the default value of .<br />
>
><b>Returns:</b> <see langword="true" /> if `value` is a name of `TEnum`; otherwise, <see langword="false" />.
>
><b>Remarks:</b> It follows the rules of `System.StringExtensions.ToEnumByNameOrDefault``1(System.String,``0,System.Boolean)`, ignoring case, but tells a string that is not a name apart from one that names the default member. Use it to validate input where every member is a valid choice, or for an enum with no `Unknown` member to fall back to.<br>A number such as "3", a <see langword="null" /> or blank string, and a comma-separated list for an enum without `System.FlagsAttribute` give <see langword="false" />. Use `System.StringExtensions.TryParseEnumByName``1(System.String,System.Boolean,``0@)` with `ignoreCase: false` to require an exact match.
#### TryParseEnumByName
>```csharp
>bool TryParseEnumByName(this string value, bool ignoreCase, out TEnum result)
>```
><b>Summary:</b> Tries to convert the string to the enum value with that name, accepting names only and comparing case as `ignoreCase` says.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , the name is matched case-insensitively; set it to  to require an exact match.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the enum value with that name; otherwise, the default value of .<br />
>
><b>Returns:</b> <see langword="true" /> if `value` is a name of `TEnum`; otherwise, <see langword="false" />.
>
><b>Remarks:</b> It follows the rules of `System.StringExtensions.ToEnumByNameOrDefault``1(System.String,``0,System.Boolean)`, but tells a string that is not a name apart from one that names the default member. A number such as "3", a <see langword="null" /> or blank string, and a comma-separated list for an enum without `System.FlagsAttribute` give <see langword="false" />.
#### TryParseEnumByWireValue
>```csharp
>bool TryParseEnumByWireValue(this string value, out TEnum result)
>```
><b>Summary:</b> Tries to convert the string to the enum value with that value on the wire, as set by `System.Text.Json.Serialization.JsonStringEnumMemberNameAttribute` or `System.Runtime.Serialization.EnumMemberAttribute`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the enum value with that value on the wire; otherwise, the default value of .<br />
>
><b>Returns:</b> <see langword="true" /> if `value` is a value of `TEnum` on the wire; otherwise, <see langword="false" />.
>
><b>Remarks:</b> It follows the rules of `System.StringExtensions.ToEnumByWireValueOrDefault``1(System.String,``0,System.Boolean)`, ignoring case, but tells a string that is no value on the wire apart from one that is the default member's. Use `System.StringExtensions.TryParseEnumByWireValue``1(System.String,System.Boolean,``0@)` with `ignoreCase: false` to require an exact match.
#### TryParseEnumByWireValue
>```csharp
>bool TryParseEnumByWireValue(this string value, bool ignoreCase, out TEnum result)
>```
><b>Summary:</b> Tries to convert the string to the enum value with that value on the wire, as set by `System.Text.Json.Serialization.JsonStringEnumMemberNameAttribute` or `System.Runtime.Serialization.EnumMemberAttribute`, comparing case as `ignoreCase` says.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , the value is matched case-insensitively; set it to  to require an exact match.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the enum value with that value on the wire; otherwise, the default value of .<br />
>
><b>Returns:</b> <see langword="true" /> if `value` is a value of `TEnum` on the wire; otherwise, <see langword="false" />.
>
><b>Remarks:</b> It follows the rules of `System.StringExtensions.ToEnumByWireValueOrDefault``1(System.String,``0,System.Boolean)`, but tells a string that is no value on the wire apart from one that is the default member's.
#### TryParseKeyValue
>```csharp
>bool TryParseKeyValue(this string value, char separator, out string key, out string itemValue, bool allowEmptyValue = False)
>```
><b>Summary:</b> Splits `key:value` style text on the first `separator` only, so the value may contain the separator too, as in `updated:2025-01-01T10:00`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`separator`&nbsp;&nbsp;-&nbsp;&nbsp;The character between the key and the value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The text before the separator;  when parsing fails.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`itemValue`&nbsp;&nbsp;-&nbsp;&nbsp;The text after the separator;  when parsing fails.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`allowEmptyValue`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , text that ends with the separator gives an empty value instead of failing.<br />
>
><b>Returns:</b> <see langword="true" /> if the text has a separator with a non-empty key before it (and a non-empty value after it, unless `allowEmptyValue` is set); otherwise, <see langword="false" />, also for <see langword="null" />.
#### TryParseToHttpStatusCode
>```csharp
>bool TryParseToHttpStatusCode(this string value, out HttpStatusCode httpStatusCode)
>```
#### TryParseVersion
>```csharp
>bool TryParseVersion(this string value, out Version version)
>```
><b>Summary:</b> Attempts to parse a string into a `System.Version` object. Handles input with brackets or braces and varying number of version components.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`version`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the  object if parsing succeeded, or a default version if parsing failed.<br />
>
><b>Returns:</b> <see langword="true" /> if the string was successfully parsed; otherwise, <see langword="false" />.
#### WordCount
>```csharp
>int WordCount(this string value)
>```
><b>Summary:</b> Counts the number of words in the string, excluding special characters.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to search within.<br />
>
><b>Returns:</b> The count of words in the string, or -1 if the string is <see langword="null" /> or empty.
#### XmlDecode
>```csharp
>string XmlDecode(this string xml)
>```
><b>Summary:</b> Decodes an XML string by unescaping special character entities (&amp;amp;, &amp;#39;, &amp;lt;, &amp;gt;, &amp;quot;).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`xml`&nbsp;&nbsp;-&nbsp;&nbsp;The XML string to encode.<br />
>
><b>Returns:</b> The decoded XML string with special character entities replaced.
>
><b>Remarks:</b> The ampersand entity (`&amp;amp;`) is decoded last so that already-decoded content is not re-interpreted, keeping `System.StringExtensions.XmlEncode(System.String)`/`System.StringExtensions.XmlDecode(System.String)` a faithful round-trip.
#### XmlEncode
>```csharp
>string XmlEncode(this string xml)
>```
><b>Summary:</b> Encodes an XML string by escaping special characters (&amp;, ', &lt;, &gt;, ").
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`xml`&nbsp;&nbsp;-&nbsp;&nbsp;The XML string to encode.<br />
>
><b>Returns:</b> The encoded XML string with special characters escaped.

<br />

## StringHasIsExtensions
StringHasIsExtensions.

>```csharp
>public static class StringHasIsExtensions
>```

### Static Methods

#### HasHtmlTags
>```csharp
>bool HasHtmlTags(this string value)
>```
><b>Summary:</b> Determines whether [has HTML tags] [the specified value].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if [has HTML tags] [the specified value]; otherwise, <see langword="false" />.
#### IsAlphaNumericOnly
>```csharp
>bool IsAlphaNumericOnly(this string value)
>```
><b>Summary:</b> Determines whether the specified value is alpha-numeric [a- z, A-Z, 0-9].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is alpha-numeric [a- z, A-Z, 0-9]; otherwise, <see langword="false" />.
#### IsAlphaOnly
>```csharp
>bool IsAlphaOnly(this string value)
>```
><b>Summary:</b> Determines whether the specified value is alpha [a-zA-Z].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is alpha [a-zA-Z]; otherwise, <see langword="false" />.
#### IsCasingStyleValid
>```csharp
>bool IsCasingStyleValid(this string value, CasingStyle casingStyle)
>```
><b>Summary:</b> Determines whether [is casing style valid] [the specified casing style].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`casingStyle`&nbsp;&nbsp;-&nbsp;&nbsp;The casing style.<br />
>
><b>Returns:</b> <see langword="true" /> if [is casing style valid] [the specified casing style]; otherwise, <see langword="false" />.
#### IsCompanyCvrNumber
>```csharp
>bool IsCompanyCvrNumber(this string cvrNumber)
>```
><b>Summary:</b> Determines whether the specified company CVR number is a valid number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cvrNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The CVR number.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified company CVR number is a valid number; otherwise, <see langword="false" />.
>
><b>Remarks:</b> This works only for Danish companies.
#### IsCompanyPNumber
>```csharp
>bool IsCompanyPNumber(this string pNumber)
>```
><b>Summary:</b> Determines whether the specified company P number is a valid number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The p number.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified company P number is a valid number; otherwise, <see langword="false" />.
#### IsDate
>```csharp
>bool IsDate(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is a date; otherwise, <see langword="false" />.
#### IsDate
>```csharp
>bool IsDate(this string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Determines whether the specified culture information is date.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture information.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified culture information is date; otherwise, <see langword="false" />.
#### IsDigitOnly
>```csharp
>bool IsDigitOnly(this string value)
>```
><b>Summary:</b> Determines whether the specified value is digit [0-9].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is digit [0-9]; otherwise, <see langword="false" />.
#### IsEmailAddress
>```csharp
>bool IsEmailAddress(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid email address.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is a valid email address; otherwise, <see langword="false" />.
#### IsEqual
>```csharp
>bool IsEqual(this string a, string b, StringComparison comparison = Ordinal, bool treatNullAsEmpty = True, bool useNormalizeAccents = False)
>```
><b>Summary:</b> Determines whether the specified b is equal.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`a`&nbsp;&nbsp;-&nbsp;&nbsp;a.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`b`&nbsp;&nbsp;-&nbsp;&nbsp;The b.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;The string comparison - default is 'Ordinal'.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`treatNullAsEmpty`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [treat null as empty].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useNormalizeAccents`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use normalize accents].<br />
>
><b>Returns:</b> <see langword="true" /> if the specified b is equal; otherwise, <see langword="false" />.
#### IsFalse
>```csharp
>bool IsFalse(this string value)
>```
><b>Summary:</b> Determines whether the specified value is false.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### IsFirstCharacterLowerCase
>```csharp
>bool IsFirstCharacterLowerCase(this string value)
>```
><b>Summary:</b> Determines whether [is first character lower case].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if [is first character lower case] [the specified value]; otherwise, <see langword="false" />.
#### IsFirstCharacterUpperCase
>```csharp
>bool IsFirstCharacterUpperCase(this string value)
>```
><b>Summary:</b> Determines whether [is first character upper case].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if [is first character upper case] [the specified value]; otherwise, <see langword="false" />.
#### IsFormatJson
>```csharp
>bool IsFormatJson(this string value)
>```
><b>Summary:</b> Determines whether [is format json].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if [is format json] [the specified value]; otherwise, <see langword="false" />.
#### IsFormatXml
>```csharp
>bool IsFormatXml(this string value)
>```
><b>Summary:</b> Determines whether [is format XML].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if [is format XML] [the specified value]; otherwise, <see langword="false" />.
#### IsGuid
>```csharp
>bool IsGuid(this string value)
>```
><b>Summary:</b> Determines whether the specified string is a System.Guid.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified string is a System.Guid; otherwise, <see langword="false" />.
#### IsGuid
>```csharp
>bool IsGuid(this string value, out Guid output)
>```
><b>Summary:</b> Determines whether the specified string is a System.Guid.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`output`&nbsp;&nbsp;-&nbsp;&nbsp;If value is valid, output will be System.Guid passed from value; otherwise output will be System.Guid.Empty.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified string is a System.Guid; otherwise, <see langword="false" />.
#### IsHostName
>```csharp
>bool IsHostName(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a syntactically valid DNS host name (RFC 1123).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid host name; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Accepts single-label names (e.g. `localhost`) and an optional trailing dot (e.g. `example.com.`). Each label is 1-63 ASCII alphanumeric/hyphen characters and may not start or end with a hyphen; the total length is limited to 253 characters. Underscores and raw Unicode (non-punycode IDN) are not allowed. Per RFC 1123 §2.1 the top-level (right-most) label must not be all-numeric, which also disambiguates host names from IPv4 addresses (e.g. `192.168.0.27` is rejected). This is a purely syntactic check and does not perform any DNS resolution.
#### IsIPAddress
>```csharp
>bool IsIPAddress(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid IPv4 or IPv6 address.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid IP address; otherwise, <see langword="false" />.
#### IsIPv4Address
>```csharp
>bool IsIPv4Address(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid IPv4 address.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid IPv4 address; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Only the strict dotted-decimal notation with four octets in the range 0-255 is accepted (e.g. `192.168.0.27`). Octets with leading zeros or a hexadecimal prefix (e.g. `192.168.0.027`, `0xC0.168.0.27`) are rejected, since they are interpreted as octal/hexadecimal by `System.Net.IPAddress.TryParse(System.String,System.Net.IPAddress@)` and thereby silently resolve to a different address than the one written.
#### IsIPv6Address
>```csharp
>bool IsIPv6Address(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid IPv6 address.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid IPv6 address; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Accepts an optional zone identifier (e.g. `fe80::1%eth0`) and an embedded IPv4 address (e.g. `::ffff:192.168.0.27`). The URI notations with brackets and port (e.g. `[::1]`, `[::1]:80`), an empty zone identifier (e.g. `fe80::1%`) and an embedded IPv4 address that is not valid according to `System.StringHasIsExtensions.IsIPv4Address(System.String)` are rejected, although they are accepted by `System.Net.IPAddress.TryParse(System.String,System.Net.IPAddress@)`.
#### IsKey
>```csharp
>bool IsKey(this string value)
>```
><b>Summary:</b> Determines whether the specified value is key.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is key; otherwise, <see langword="false" />.
#### IsLengthEven
>```csharp
>bool IsLengthEven(this string value)
>```
><b>Summary:</b> Determines whether the specified string length is even.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified string length is even; otherwise, <see langword="false" />.
#### IsMacAddress
>```csharp
>bool IsMacAddress(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid MAC address.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid 48-bit MAC address; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Accepts the three most common notations: colon-separated (`AA:BB:CC:DD:EE:FF`), hyphen-separated (`AA-BB-CC-DD-EE-FF`), and dot-separated Cisco style (`AABB.CCDD.EEFF`), as well as the compact twelve-hex-digit form (`AABBCCDDEEFF`). The check is case-insensitive.
#### IsNumericOnly
>```csharp
>bool IsNumericOnly(this string value)
>```
><b>Summary:</b> Determines whether the specified value is numeric [0-9].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is numeric [0-9]; otherwise, <see langword="false" />.
#### IsPersonCprNumber
>```csharp
>bool IsPersonCprNumber(this string cprNumber)
>```
><b>Summary:</b> Determines whether the specified person CPR number is a valid number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cprNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The CPR number.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified person CPR number is a valid number; otherwise, <see langword="false" />.
#### IsPort
>```csharp
>bool IsPort(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid TCP/UDP port number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value parses to an integer in the range 1–65535; otherwise, <see langword="false" />.
#### IsRemoteHost
>```csharp
>bool IsRemoteHost(this string value)
>```
><b>Summary:</b> Determines whether the value names another machine: an IP address that is remote (see `System.Net.IPAddressExtensions`), or a host name other than `localhost`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a remote IP address or a host name other than `localhost`; otherwise, <see langword="false" />, also when it is empty or not a valid address or host name.
>
><b>Remarks:</b> No DNS lookup is made, so any valid host name other than `localhost` (or a name under `.localhost`) counts as remote. IPv6 addresses may be written in square brackets.
#### IsSentence
>```csharp
>bool IsSentence(this string value)
>```
><b>Summary:</b> Determines whether the specified value is sentence.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is sentence; otherwise, <see langword="false" />.
#### IsStringFormatParametersBalanced
>```csharp
>bool IsStringFormatParametersBalanced(this string value, bool isNumeric = True)
>```
><b>Summary:</b> Determines whether [is string format parameters balanced] [the specified value].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`isNumeric`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [is numeric].<br />
>
><b>Returns:</b> <see langword="true" /> if [is string format parameters balanced] [the specified value]; otherwise, <see langword="false" />.
#### IsTrue
>```csharp
>bool IsTrue(this string value)
>```
><b>Summary:</b> Determines whether the specified value is true.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### IsUri
>```csharp
>bool IsUri(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid URI with any supported scheme.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid URI; otherwise, <see langword="false" />.
#### IsUriHttpOrHttps
>```csharp
>bool IsUriHttpOrHttps(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid HTTP or HTTPS URI.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid http:// or https:// URI; otherwise, <see langword="false" />.
#### IsUriOpcTcp
>```csharp
>bool IsUriOpcTcp(this string value)
>```
><b>Summary:</b> Determines whether the specified value is a valid OPC TCP URI.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the value is a valid opc.tcp:// URI; otherwise, <see langword="false" />.
#### IsWord
>```csharp
>bool IsWord(this string value)
>```
><b>Summary:</b> Determines whether the specified value is word.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value is word; otherwise, <see langword="false" />.

<br />

## StringNullOrEmptyException
The exception that is thrown when a string value is null or empty.

>```csharp
>public class StringNullOrEmptyException : Exception, ISerializable
>```


<br />

## SwitchCaseDefaultException
The exception that is thrown when an unexpected value is encountered in a switch statement's default case.
><b>Remarks:</b> This exception is typically used to handle unexpected enum values or cases that should not occur in a switch statement. It provides specialized constructors for enum values that automatically format detailed error messages.

>```csharp
>public class SwitchCaseDefaultException : Exception, ISerializable
>```

### Static Methods

#### Throw
>```csharp
>void Throw(Enum value)
>```
><b>Summary:</b> Throws a `System.SwitchCaseDefaultException` for the given enum value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The unexpected enum value encountered in the switch default case.<br />
#### Throw
>```csharp
>void Throw(object value)
>```
><b>Summary:</b> Throws a `System.SwitchCaseDefaultException` for the given value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The unexpected value encountered in the switch default case.<br />

<br />

## TaskExtensions
Extensions for the `System.Threading.Tasks.Task` class.

>```csharp
>public static class TaskExtensions
>```

### Static Methods

#### Forget
>```csharp
>void Forget(this Task task)
>```
><b>Summary:</b> Marks the provided task as 'forgotten', meaning its completion is intentionally unobserved. This method is used to explicitly denote that a task's result or exception is to be ignored. It should be used with caution, primarily in fire-and-forget scenarios where task exceptions are handled separately.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`task`&nbsp;&nbsp;-&nbsp;&nbsp;The task to be forgotten.<br />
#### StartAndWaitAllThrottled
>```csharp
>void StartAndWaitAllThrottled(this IEnumerable<Task> tasksToRun, int maxTasksToRunInParallel, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Starts the given tasks and waits for them to complete. This will run, at most, the specified number of tasks in parallel. NOTE: If one of the given tasks has already been started, an exception will be thrown.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tasksToRun`&nbsp;&nbsp;-&nbsp;&nbsp;The tasks to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxTasksToRunInParallel`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum number of tasks to run in parallel.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;The cancellation token.<br />
#### StartAndWaitAllThrottled
>```csharp
>void StartAndWaitAllThrottled(this IEnumerable<Task> tasksToRun, int maxTasksToRunInParallel, int timeoutInMilliseconds, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Starts the given tasks and waits for them to complete. This will run, at most, the specified number of tasks in parallel. NOTE: If one of the given tasks has already been started, an exception will be thrown.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tasksToRun`&nbsp;&nbsp;-&nbsp;&nbsp;The tasks to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxTasksToRunInParallel`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum number of tasks to run in parallel.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInMilliseconds`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum milliseconds we should allow the max tasks to run in parallel before allowing another task to start. Specify -1 to wait indefinitely.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;The cancellation token.<br />

<br />

## TcpException
The exception that is thrown when a TCP error occurred.

>```csharp
>public class TcpException : Exception, ISerializable
>```


<br />

## TimeProviderExtensions
Extensions for the `System.TimeProvider` class.

>```csharp
>public static class TimeProviderExtensions
>```

### Static Methods

#### GetToday
>```csharp
>DateOnly GetToday(this TimeProvider timeProvider, TimeZoneInfo timeZone)
>```
><b>Summary:</b> Returns today's date in a time zone, for example the business day a job runs for.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeProvider`&nbsp;&nbsp;-&nbsp;&nbsp;The time provider to read the current time from.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone whose calendar date to return.<br />
>
><b>Returns:</b> The calendar date in `timeZone` at the provider's current time.

<br />

## TimeSpanExtensions
Extensions for the `System.TimeSpan` class.

>```csharp
>public static class TimeSpanExtensions
>```

### Static Methods

#### GetPrettyTime
>```csharp
>string GetPrettyTime(this TimeSpan timeSpan, int decimalPrecision = 3)
>```
><b>Summary:</b> Converts a TimeSpan to a human-readable string representation with appropriate time units.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeSpan`&nbsp;&nbsp;-&nbsp;&nbsp;The TimeSpan to modify.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to display (default is 3).<br />
>
><b>Returns:</b> A formatted string representing the time in the most appropriate unit (days, hours, minutes, seconds, or milliseconds).
#### GetPrettyTimeUi
>```csharp
>string GetPrettyTimeUi(this TimeSpan timeSpan, int decimalPrecision = 3)
>```
><b>Summary:</b> Converts a TimeSpan to a human-readable string representation with appropriate time units, using the current UI culture for number formatting and unit label casing. Use this variant when rendering output for display in a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeSpan`&nbsp;&nbsp;-&nbsp;&nbsp;The TimeSpan to modify.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimal places to display (default is 3).<br />
>
><b>Returns:</b> A formatted string representing the time in the most appropriate unit (days, hours, minutes, seconds, or milliseconds).
#### Max
>```csharp
>TimeSpan Max(this TimeSpan t1, TimeSpan t2)
>```
><b>Summary:</b> Returns the larger of two TimeSpan values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t1`&nbsp;&nbsp;-&nbsp;&nbsp;The first TimeSpan to compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t2`&nbsp;&nbsp;-&nbsp;&nbsp;The second TimeSpan to compare.<br />
>
><b>Returns:</b> The larger of the two TimeSpan values.
#### Min
>```csharp
>TimeSpan Min(this TimeSpan t1, TimeSpan t2)
>```
><b>Summary:</b> Returns the smaller of two TimeSpan values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t1`&nbsp;&nbsp;-&nbsp;&nbsp;The first TimeSpan to compare.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t2`&nbsp;&nbsp;-&nbsp;&nbsp;The second TimeSpan to compare.<br />
>
><b>Returns:</b> The smaller of the two TimeSpan values.
#### RemoveMilliseconds
>```csharp
>TimeSpan RemoveMilliseconds(this TimeSpan timeSpan)
>```
><b>Summary:</b> Removes the millisecond component from the TimeSpan.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeSpan`&nbsp;&nbsp;-&nbsp;&nbsp;The TimeSpan to modify.<br />
>
><b>Returns:</b> A TimeSpan with the milliseconds set to zero.
#### SecondsNotZero
>```csharp
>bool SecondsNotZero(this TimeSpan timeSpan)
>```
><b>Summary:</b> Determines whether the total seconds of the TimeSpan is greater than zero.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeSpan`&nbsp;&nbsp;-&nbsp;&nbsp;The TimeSpan to modify.<br />
>
><b>Returns:</b> <see langword="true" /> if the total seconds is greater than zero; otherwise, <see langword="false" />.

<br />

## TimeZoneInfoExtensions
Extensions for the `System.TimeZoneInfo` class.

>```csharp
>public static class TimeZoneInfoExtensions
>```

### Static Methods

#### StartOfDay
>```csharp
>DateTimeOffset StartOfDay(this TimeZoneInfo timeZone, DateOnly date)
>```
><b>Summary:</b> Returns the instant a local date starts in the time zone, also on days when daylight saving time starts or ends.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone the local date and time belongs to.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The local date in the time zone.<br />
>
><b>Returns:</b> The start of the local date, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> The day starts at local midnight, or at the first moment after the gap when the clocks skip midnight. When midnight occurs twice, the day starts at the first one. The day ends where the next one starts: `timeZone.StartOfDay(date.AddDays(1))`. Call `System.DateTimeOffset.ToUniversalTime` on the result when the instant is needed in UTC.
#### StartOfMonth
>```csharp
>DateTimeOffset StartOfMonth(this TimeZoneInfo timeZone, int year, int month)
>```
><b>Summary:</b> Returns the instant a local month starts in the time zone, also when daylight saving time starts or ends on its first day.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone the local date and time belongs to.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`year`&nbsp;&nbsp;-&nbsp;&nbsp;The year, from 1 to 9999.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`month`&nbsp;&nbsp;-&nbsp;&nbsp;The month, from 1 to 12.<br />
>
><b>Returns:</b> The start of the local month, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> The month starts at local midnight on its first day, or at the first moment after the gap when the clocks skip that midnight. Call `System.DateTimeOffset.ToUniversalTime` on the result when the instant is needed in UTC.
#### ToDateTimeOffset
>```csharp
>DateTimeOffset ToDateTimeOffset(this TimeZoneInfo timeZone, DateTime localDateTime)
>```
><b>Summary:</b> Converts a local date and time in the time zone to the instant it names, also on days when daylight saving time starts or ends.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone the local date and time belongs to.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`localDateTime`&nbsp;&nbsp;-&nbsp;&nbsp;The wall-clock date and time in the time zone.<br />
>
><b>Returns:</b> The instant, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> The `System.DateTime.Kind` of `localDateTime` is ignored: its date and time are always read as a wall-clock time in the time zone.<br>A time that does not exist, because the clocks moved forward over it, moves forward by the length of the gap (02:30 on a day the clocks jump from 02:00 to 03:00 becomes 03:30). A time that occurs twice, because the clocks moved back, resolves to its first occurrence.
#### ToDateTimeOffset
>```csharp
>DateTimeOffset ToDateTimeOffset(this TimeZoneInfo timeZone, DateOnly date, TimeOnly time)
>```
><b>Summary:</b> Converts a local date and time in the time zone to the instant it names, also on days when daylight saving time starts or ends.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeZone`&nbsp;&nbsp;-&nbsp;&nbsp;The time zone the local date and time belongs to.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`date`&nbsp;&nbsp;-&nbsp;&nbsp;The local date in the time zone.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`time`&nbsp;&nbsp;-&nbsp;&nbsp;The local time of day in the time zone.<br />
>
><b>Returns:</b> The instant, with the time zone's UTC offset at that instant.
>
><b>Remarks:</b> A time that does not exist, because the clocks moved forward over it, moves forward by the length of the gap. A time that occurs twice, because the clocks moved back, resolves to its first occurrence.

<br />

## TypeExtensions
Extensions for the `System.Type` class.

>```csharp
>public static class TypeExtensions
>```

### Static Methods

#### BeautifyName
>```csharp
>string BeautifyName(this Type type, bool useFullName = False, bool useHtmlFormat = False, bool useGenericParameterNamesAsT = False, bool useSuffixQuestionMarkForGeneric = False)
>```
><b>Summary:</b> Beautifies the name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useFullName`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use full name].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useHtmlFormat`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use HTML format].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useGenericParameterNamesAsT`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use generic parameter names as t].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useSuffixQuestionMarkForGeneric`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use suffix question mark for generic].<br />
#### BeautifyTypeName
>```csharp
>string BeautifyTypeName(this Type type, bool useFullName = False)
>```
><b>Summary:</b> Beautifies the name of the type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useFullName`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use full name].<br />
#### BeautifyTypeOfName
>```csharp
>string BeautifyTypeOfName(this Type type, bool useFullName = False, bool useHtmlFormat = False)
>```
><b>Summary:</b> Beautifies the name of the type of.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useFullName`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use full name].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useHtmlFormat`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use HTML format].<br />
#### GetAttribute
>```csharp
>T GetAttribute(this Type type)
>```
><b>Summary:</b> Gets the attribute.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetAttributes
>```csharp
>IEnumerable<T> GetAttributes(this Type type)
>```
><b>Summary:</b> Gets the attributes.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetBaseTypeGenericArgumentType
>```csharp
>Type GetBaseTypeGenericArgumentType(this Type type)
>```
><b>Summary:</b> Gets the type of the base type generic argument.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetBaseTypeGenericArgumentTypes
>```csharp
>Type[] GetBaseTypeGenericArgumentTypes(this Type type)
>```
><b>Summary:</b> Gets the base type generic argument types.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetMethodByName
>```csharp
>MethodInfo GetMethodByName(this Type type, string methodName, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Gets a method from the type by its name using the specified string comparison.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`methodName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the method to find.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;The string comparison type to use when matching the method name. Defaults to .<br />
>
><b>Returns:</b> The `System.Reflection.MethodInfo` representing the first method with the specified name.
#### GetNameWithoutGenericType
>```csharp
>string GetNameWithoutGenericType(this Type type, bool useFullName = False)
>```
><b>Summary:</b> Get the name of the type without generic part.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useFullName`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use full name].<br />
#### GetNonNullableType
>```csharp
>Type GetNonNullableType(this Type type)
>```
#### GetPrivateDeclaredOnlyMethod
>```csharp
>MethodInfo GetPrivateDeclaredOnlyMethod(this Type type, string name)
>```
><b>Summary:</b> Gets the private declared only method.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The name.<br />
#### GetPrivateDeclaredOnlyMethods
>```csharp
>MethodInfo[] GetPrivateDeclaredOnlyMethods(this Type type)
>```
><b>Summary:</b> Gets the private declared only methods.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetPrivateDeclaredOnlyProperties
>```csharp
>PropertyInfo[] GetPrivateDeclaredOnlyProperties(this Type type)
>```
><b>Summary:</b> Gets the private declared only properties.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetPrivateDeclaredOnlyProperty
>```csharp
>PropertyInfo GetPrivateDeclaredOnlyProperty(this Type type, string name)
>```
><b>Summary:</b> Gets the private declared only property.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The name.<br />
#### GetPublicDeclaredOnlyMethods
>```csharp
>MethodInfo[] GetPublicDeclaredOnlyMethods(this Type type)
>```
><b>Summary:</b> Gets the public declared only methods.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>
><b>Remarks:</b> Uses: BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly.
#### GetPublicDeclaredOnlyProperties
>```csharp
>PropertyInfo[] GetPublicDeclaredOnlyProperties(this Type type)
>```
><b>Summary:</b> Gets the public declared only properties.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>
><b>Remarks:</b> Uses: BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly.
#### GetPublicDeclaredOnlyPropertyValue
>```csharp
>object GetPublicDeclaredOnlyPropertyValue(this Type type, string name)
>```
><b>Summary:</b> Gets the public declared only property value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The name.<br />
#### GetPublicProperties
>```csharp
>PropertyInfo[] GetPublicProperties(this Type type)
>```
><b>Summary:</b> Gets the public properties.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>
><b>Remarks:</b> Uses: BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static.
#### HasValidationAttributes
>```csharp
>bool HasValidationAttributes(this Type type)
>```
><b>Summary:</b> Determines whether [has validation attributes].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>
><b>Returns:</b> <see langword="true" /> if [has validation attributes] [the specified type]; otherwise, <see langword="false" />.
#### IsDelegate
>```csharp
>bool IsDelegate(this Type type)
>```
><b>Summary:</b> Determines whether this instance is delegate.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified type is delegate; otherwise, <see langword="false" />.
#### IsInheritedFrom
>```csharp
>bool IsInheritedFrom(this Type type, Type inheritType)
>```
><b>Summary:</b> Determines whether [is inherited from] [the specified inherit type].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`inheritType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the inherit.<br />
>
><b>Returns:</b> <see langword="true" /> if [is inherited from] [the specified inherit type]; otherwise, <see langword="false" />.
#### IsInheritedFromGenericWithArgumentType
>```csharp
>bool IsInheritedFromGenericWithArgumentType(this Type type, Type inheritType, Type argumentType, bool matchAlsoOnArgumentTypeInterface = True)
>```
><b>Summary:</b> Determines whether [is inherited from generic with argument type] [the specified inherit type].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`inheritType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the inherit.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`argumentType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the argument.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`matchAlsoOnArgumentTypeInterface`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [match also on argument type interface].<br />
>
><b>Returns:</b> <see langword="true" /> if [is inherited from generic with argument type] [the specified inherit type]; otherwise, <see langword="false" />.
#### IsNullable
>```csharp
>bool IsNullable(this Type type)
>```
><b>Summary:</b> Determines whether this instance is nullable.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified type is nullable; otherwise, <see langword="false" />.
#### IsSimple
>```csharp
>bool IsSimple(this Type type)
>```
><b>Summary:</b> Determines whether this instance is simple.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified type is simple; otherwise, <see langword="false" />.
#### IsSubClassOfRawGeneric
>```csharp
>bool IsSubClassOfRawGeneric(this Type baseType, Type derivedType)
>```
><b>Summary:</b> Determines whether [is sub class of raw generic] [the specified derived type].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`baseType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the base.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`derivedType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the derived.<br />
>
><b>Returns:</b> <see langword="true" /> if [is sub class of raw generic] [the specified derived type]; otherwise, <see langword="false" />.
#### TryGetAttribute
>```csharp
>T TryGetAttribute(this Type type)
>```
><b>Summary:</b> Tries the get attribute.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### TryGetEnumType
>```csharp
>bool TryGetEnumType(this Type type, out Type enumType)
>```
><b>Summary:</b> Try to extract the enum-type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the enum.<br />

<br />

## UnexpectedTypeException
The exception that is thrown when actual type differs from expected type.

>```csharp
>public class UnexpectedTypeException : Exception, ISerializable
>```


<br />

## UriExtensions
Extensions for the `System.Uri` class.

>```csharp
>public static class UriExtensions
>```

### Static Methods

#### WithQueryString
>```csharp
>Uri WithQueryString(this Uri uri, string name, string value)
>```
><b>Summary:</b> Returns a copy of the URI with a query parameter added, keeping any query and fragment it already has.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`uri`&nbsp;&nbsp;-&nbsp;&nbsp;The URI to add query parameters to; absolute or relative.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The parameter name.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The parameter value; when , nothing is added.<br />
>
><b>Returns:</b> The URI with the parameter added, absolute or relative like `uri`.
#### WithQueryString
>```csharp
>Uri WithQueryString(this Uri uri, IEnumerable<KeyValuePair<string, string>> parameters)
>```
><b>Summary:</b> Returns a copy of the URI with query parameters added, keeping any query and fragment it already has. Names and values are URI-escaped.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`uri`&nbsp;&nbsp;-&nbsp;&nbsp;The URI to add query parameters to; absolute or relative.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`parameters`&nbsp;&nbsp;-&nbsp;&nbsp;The parameters to add, in order; those with a  value are skipped.<br />
>
><b>Returns:</b> The URI with the parameters added, absolute or relative like `uri`.

<br />

## UserNotFoundException
The exception that is thrown when a user is not found.

>```csharp
>public class UserNotFoundException : Exception, ISerializable
>```


<br />

## VersionExtensions
Extensions for the `System.Version` class.

>```csharp
>public static class VersionExtensions
>```

### Static Methods

#### CompareTo
>```csharp
>int CompareTo(this Version version, Version otherVersion, int significantParts = 4, int startingPart = 1)
>```
><b>Summary:</b> Is 'version' greater than the 'otherVersion', where the significantParts is the stop part. Example significantParts=2, then only Major and Minor wil be taken into consideration.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`version`&nbsp;&nbsp;-&nbsp;&nbsp;The version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`otherVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The other version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`significantParts`&nbsp;&nbsp;-&nbsp;&nbsp;The significant parts (default is 4 which means [major.minor.build.revision] ).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startingPart`&nbsp;&nbsp;-&nbsp;&nbsp;The starting parts (default is 1 which means all 4 significant parts).<br />
>
><b>Returns:</b> -1, 0 or 1.
>
><b>Code example:</b>
>```csharp
>- Set significantParts = 4 and startingPart 1 => [major.minor.build.revision]
>- Set significantParts = 4 and startingPart 2 => major.[minor.build.revision]
>- Set significantParts = 3 and startingPart 1 => [major.minor.build]
>- Set significantParts = 3 and startingPart 2 => major.[minor.build]
>```
#### GreaterThan
>```csharp
>bool GreaterThan(this Version version, Version otherVersion, int significantParts = 4, int startingPart = 1)
>```
><b>Summary:</b> Is 'version' greater than the 'otherVersion'.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`version`&nbsp;&nbsp;-&nbsp;&nbsp;The version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`otherVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The other version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`significantParts`&nbsp;&nbsp;-&nbsp;&nbsp;The significant parts.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startingPart`&nbsp;&nbsp;-&nbsp;&nbsp;The starting parts.<br />
>
><b>Returns:</b> <see langword="true" /> if 'otherVersion' is greater than the current 'version'; otherwise, <see langword="false" />.
#### GreaterThanOrEqualTo
>```csharp
>bool GreaterThanOrEqualTo(this Version version, Version otherVersion, int significantParts = 4, int startingPart = 1)
>```
><b>Summary:</b> Is 'version' greater than or equal to the 'otherVersion'.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`version`&nbsp;&nbsp;-&nbsp;&nbsp;The version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`otherVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The other version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`significantParts`&nbsp;&nbsp;-&nbsp;&nbsp;The significant parts.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startingPart`&nbsp;&nbsp;-&nbsp;&nbsp;The starting parts.<br />
>
><b>Returns:</b> <see langword="true" /> if 'otherVersion' is greater than or equal to the current 'version'; otherwise, <see langword="false" />.
#### IsNewerThan
>```csharp
>bool IsNewerThan(this Version version, Version otherVersion, bool withinMinorReleaseOnly = False)
>```
><b>Summary:</b> Determines whether 'version' is newer than the 'otherVersion'.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`version`&nbsp;&nbsp;-&nbsp;&nbsp;The version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`otherVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The other version.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`withinMinorReleaseOnly`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  Than major has to be the same or smaller.<br />
>
><b>Returns:</b> <see langword="true" /> if 'otherVersion' is newer than the 'version'; otherwise, <see langword="false" />.
>
><b>Code example:</b>
>```csharp
>   For withinMinorReleaseOnly = true:
>     4.8.8.0 is newer than 4.5.3.3
>     4.5.8.0 is newer than 4.5.3.3
>     4.8.3.0 is newer than 4.5.3.3
>     4.5.4.0 is newer than 4.5.3.3
>     4.5.3.0 is NOT newer than 4.5.3.3
>     5.8.8.0 is NOT newer than 4.5.3.3
>
>   For withinMinorReleaseOnly = false:
>     4.8.8.0 is newer than 4.5.3.3
>     4.5.8.0 is newer than 4.5.3.3
>     4.8.3.0 is newer than 4.5.3.3
>     4.5.4.0 is newer than 4.5.3.3
>     4.5.3.0 is NOT newer than 4.5.3.3
>     5.8.8.0 is newer than 4.5.3.3
>```

<br />

## ViewModelException
The exception that is thrown when a ViewModel is not as expected or is in an invalid state.

>```csharp
>public class ViewModelException : Exception, ISerializable
>```

<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
