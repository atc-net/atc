<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Helpers

<br />

## ArticleNumberHelper
BarcodeHelper.
><b>Remarks:</b> https://en.wikipedia.org/wiki/International_Article_Number.

>```csharp
>public static class ArticleNumberHelper
>```

### Static Methods

#### GetArticleNumberType
>```csharp
>ArticleNumberType GetArticleNumberType(string articleNumber)
>```
><b>Summary:</b> Get ArticleNumberType.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`articleNumber`&nbsp;&nbsp;-&nbsp;&nbsp;ASIN, EAN8, EAN13, GTIN, ISBN10, ISBN13, UPC.<br />
#### IsValidAsin
>```csharp
>bool IsValidAsin(string asin)
>```
><b>Summary:</b> Validate ASIN.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`asin`&nbsp;&nbsp;-&nbsp;&nbsp;The asin.<br />
>
><b>Returns:</b> <see langword="true" /> if [is valid asin] [the specified asin]; otherwise, <see langword="false" />.
#### IsValidEan
>```csharp
>bool IsValidEan(string code)
>```
><b>Summary:</b> Validate European Article Number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`code`&nbsp;&nbsp;-&nbsp;&nbsp;The code.<br />
>
><b>Returns:</b> <see langword="true" /> if [is valid ean] [the specified code]; otherwise, <see langword="false" />.
#### IsValidGtin
>```csharp
>bool IsValidGtin(string code)
>```
><b>Summary:</b> Validate Global Trade Item Number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`code`&nbsp;&nbsp;-&nbsp;&nbsp;The code.<br />
>
><b>Returns:</b> <see langword="true" /> if [is valid gtin] [the specified code]; otherwise, <see langword="false" />.
#### IsValidIsbn10
>```csharp
>bool IsValidIsbn10(string isbn10)
>```
><b>Summary:</b> Validate ISBN10.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`isbn10`&nbsp;&nbsp;-&nbsp;&nbsp;The isbn10.<br />
>
><b>Returns:</b> <see langword="true" /> if [is valid isbn10] [the specified isbn10]; otherwise, <see langword="false" />.
#### IsValidIsbn13
>```csharp
>bool IsValidIsbn13(string isbn13)
>```
><b>Summary:</b> Validate ISBN13.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`isbn13`&nbsp;&nbsp;-&nbsp;&nbsp;The isbn13.<br />
>
><b>Returns:</b> <see langword="true" /> if [is valid isbn13] [the specified isbn13]; otherwise, <see langword="false" />.
#### IsValidIssn
>```csharp
>bool IsValidIssn(string code)
>```
><b>Summary:</b> Validate ISSN.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`code`&nbsp;&nbsp;-&nbsp;&nbsp;The code.<br />
>
><b>Returns:</b> <see langword="true" /> if [is valid issn] [the specified code]; otherwise, <see langword="false" />.
#### IsValidUpc
>```csharp
>bool IsValidUpc(string code)
>```
><b>Summary:</b> Validate a UPC.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`code`&nbsp;&nbsp;-&nbsp;&nbsp;The code.<br />
>
><b>Returns:</b> <see langword="true" /> if [is valid upc] [the specified code]; otherwise, <see langword="false" />.
#### TryConvertToGtin
>```csharp
>bool TryConvertToGtin(string code, out string gtin)
>```
><b>Summary:</b> Attempts to convert a UPC or EAN13 to a GTIN.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`code`&nbsp;&nbsp;-&nbsp;&nbsp;The code.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`gtin`&nbsp;&nbsp;-&nbsp;&nbsp;The gtin.<br />

<br />

## AssemblyHelper
The AssemblyHelper module contains procedures used to preform assembly operations.

>```csharp
>public static class AssemblyHelper
>```

### Static Methods

#### GetAssemblyInformations
>```csharp
>AssemblyInformation[] GetAssemblyInformations()
>```
><b>Summary:</b> Gets the assembly informations.
>
><b>Returns:</b> The array of `Atc.Data.Models.AssemblyInformation`.
#### GetAssemblyInformationsByStartsWith
>```csharp
>AssemblyInformation[] GetAssemblyInformationsByStartsWith(string value)
>```
><b>Summary:</b> Gets the assembly informations by assembly fullname should start with value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> The array of `Atc.Data.Models.AssemblyInformation`.
#### GetAssemblyInformationsBySystem
>```csharp
>AssemblyInformation[] GetAssemblyInformationsBySystem()
>```
><b>Summary:</b> Gets the assembly informations by system.
>
><b>Returns:</b> The array of `Atc.Data.Models.AssemblyInformation`.
#### GetProjectRootDirectory
>```csharp
>DirectoryInfo GetProjectRootDirectory()
>```
><b>Summary:</b> Retrieves the project root directory by searching upwards from the current assembly's base directory. The method looks for a directory containing a .csproj or .sln file, which is commonly found in the root of a C# project.
>
><b>Returns:</b> A `System.IO.DirectoryInfo` object representing the project root directory, or the assembly's base directory if the project root cannot be determined.
>
><b>Remarks:</b> This method starts at the current assembly's base directory and moves up the directory tree until it finds a directory containing at least one .csproj or .sln file. This directory is considered the project root. If no such directory is found, the method defaults to returning the base directory of the application domain. This approach allows the method to be more adaptable to various project structures without relying on a fixed directory depth. However, it assumes that the project root will contain at least one .csproj or .sln file.
#### GetSystemLocation
>```csharp
>string GetSystemLocation()
>```
><b>Summary:</b> Gets the system location.
>
><b>Returns:</b> System location.
#### GetSystemLocationPath
>```csharp
>string GetSystemLocationPath()
>```
><b>Summary:</b> Gets the system location path.
>
><b>Returns:</b> System location path.
#### GetSystemName
>```csharp
>string GetSystemName()
>```
><b>Summary:</b> Gets the system name.
>
><b>Returns:</b> System name.
#### GetSystemNameAsKebabCasing
>```csharp
>string GetSystemNameAsKebabCasing()
>```
><b>Summary:</b> Gets the system name as kebab casing.
>
><b>Returns:</b> System name as kebab casing.
#### GetSystemVersion
>```csharp
>Version GetSystemVersion()
>```
><b>Summary:</b> Gets the system version.
>
><b>Returns:</b> System version.
#### GetSystemVersion
>```csharp
>string GetSystemVersion(int fieldCount)
>```
><b>Summary:</b> Gets the system version formatted as a string with the specified number of components.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fieldCount`&nbsp;&nbsp;-&nbsp;&nbsp;
            The number of version components to include (1-4). Pass 3 for SemVer-style
            "Major.Minor.Patch" formatting, which discards build-height/revision components added
            by tools like Nerdbank.GitVersioning.
            <br />
>
><b>Returns:</b> The system version as a string (e.g., "1.0.6").
#### Load
>```csharp
>Assembly Load(FileInfo assemblyFile)
>```
><b>Summary:</b> Load the specified assembly file, with a reference to memory and not the specified file.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`assemblyFile`&nbsp;&nbsp;-&nbsp;&nbsp;The assembly file.<br />
>
><b>Returns:</b> The Assembly that is loaded.
>
><b>Remarks:</b> The assembly is never directly loaded, to avoid holding a instance as "assembly = Assembly.Load(file)" do.
#### ReadAsBytes
>```csharp
>byte[] ReadAsBytes(FileInfo assemblyFile)
>```
><b>Summary:</b> Read the specified assembly file into a byte array.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`assemblyFile`&nbsp;&nbsp;-&nbsp;&nbsp;The assembly file.<br />
>
><b>Returns:</b> The Assembly in a byte array.

<br />

## BooleanExpressionEvaluator
Evaluates boolean expressions over named true/false values, such as `(DoorOpen AND NOT Armed) OR Alarm XOR Test`, for rules that users or configuration write.
><b>Remarks:</b> The operators are `NOT`, `AND`, `XOR` and `OR`, in that order of precedence (so `A OR B AND C` means `A OR (B AND C)`), written in any case and grouped with parentheses. Operators of the same precedence are applied left to right.<br>An identifier is a run of letters, digits and the characters `_ - . :`, so names such as `door_1`, `sensor.temperature` and GUIDs work as they are. An identifier cannot be one of the operator words.<br>A malformed expression never throws: it gives `Atc.BooleanExpressionResult.Invalid`. So does an identifier the resolver does not know, wherever it is in the expression, so a misspelt name is always caught.

>```csharp
>public static class BooleanExpressionEvaluator
>```

### Static Fields

#### DefaultMaxDepth
>```csharp
>int DefaultMaxDepth
>```
><b>Summary:</b> The parenthesis nesting depth allowed by default.
#### MaxAllowedDepth
>```csharp
>int MaxAllowedDepth
>```
><b>Summary:</b> The largest nesting depth a caller may allow; deeper nesting could exhaust the stack.
### Static Methods

#### Evaluate
>```csharp
>BooleanExpressionResult Evaluate(string expression, Func<string, bool?> resolveIdentifier, int maxDepth = 32)
>```
><b>Summary:</b> Evaluates the expression, asking `resolveIdentifier` for the value of each identifier.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`expression`&nbsp;&nbsp;-&nbsp;&nbsp;The expression, such as A AND (B OR NOT C).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`resolveIdentifier`&nbsp;&nbsp;-&nbsp;&nbsp;
            Returns the value of an identifier, or  when the identifier is unknown.
            It is called once for each distinct identifier, in order of first appearance.
            <br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxDepth`&nbsp;&nbsp;-&nbsp;&nbsp;The deepest nesting of parentheses allowed, from 0 to .<br />
>
><b>Returns:</b> `Atc.BooleanExpressionResult.True` or `Atc.BooleanExpressionResult.False`; or `Atc.BooleanExpressionResult.Invalid` when the expression is malformed or names an unknown identifier.
#### Evaluate
>```csharp
>BooleanExpressionResult Evaluate(string expression, IEnumerable<string> trueIdentifiers, IEqualityComparer<string> comparer = null)
>```
><b>Summary:</b> Evaluates the expression with the identifiers in `trueIdentifiers` as true and every other identifier as false; for example the conditions that are currently breached.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`expression`&nbsp;&nbsp;-&nbsp;&nbsp;The expression, such as A AND (B OR NOT C).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`trueIdentifiers`&nbsp;&nbsp;-&nbsp;&nbsp;The identifiers that are true.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparer`&nbsp;&nbsp;-&nbsp;&nbsp;How to match identifiers;  by default.<br />
>
><b>Returns:</b> `Atc.BooleanExpressionResult.True` or `Atc.BooleanExpressionResult.False`; or `Atc.BooleanExpressionResult.Invalid` when the expression is malformed.
#### IsValid
>```csharp
>bool IsValid(string expression, int maxDepth = 32)
>```
><b>Summary:</b> Determines whether the expression is well formed, without evaluating it.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`expression`&nbsp;&nbsp;-&nbsp;&nbsp;The expression to check.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxDepth`&nbsp;&nbsp;-&nbsp;&nbsp;The deepest nesting of parentheses allowed, from 0 to .<br />
>
><b>Returns:</b> <see langword="true" /> if the expression can be evaluated; otherwise, <see langword="false" />, also for <see langword="null" /> or blank text.
#### TryGetIdentifiers
>```csharp
>bool TryGetIdentifiers(string expression, out IReadOnlyList`1 identifiers, int maxDepth = 32)
>```
><b>Summary:</b> Gets the distinct identifiers in a well-formed expression, in order of first appearance; for example to check that every condition a rule names exists.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`expression`&nbsp;&nbsp;-&nbsp;&nbsp;The expression.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`identifiers`&nbsp;&nbsp;-&nbsp;&nbsp;The identifiers; empty when the expression is not well formed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxDepth`&nbsp;&nbsp;-&nbsp;&nbsp;The deepest nesting of parentheses allowed, from 0 to .<br />
>
><b>Returns:</b> <see langword="true" /> if the expression is well formed; otherwise, <see langword="false" />.

<br />

## ByteHelper
ByteHelper.

>```csharp
>public static class ByteHelper
>```

### Static Methods

#### ConvertToFourBytes
>```csharp
>byte[] ConvertToFourBytes(int value)
>```
><b>Summary:</b> Convert the `System.Int32` value to four bytes.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### ConvertToTwoBytes
>```csharp
>byte[] ConvertToTwoBytes(int value)
>```
><b>Summary:</b> Convert the `System.Int32` value to two bytes.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### CreateZeroArray
>```csharp
>byte[] CreateZeroArray(int size)
>```
><b>Summary:</b> Create a array with the given size that only contains zeros.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`size`&nbsp;&nbsp;-&nbsp;&nbsp;The size.<br />
#### HasBit
>```csharp
>bool HasBit(byte value, byte checkValue)
>```
><b>Summary:</b> Determines whether the specified value has the bit set compared with the check-value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`checkValue`&nbsp;&nbsp;-&nbsp;&nbsp;The check value.<br />
#### HasBit
>```csharp
>bool HasBit(byte value, int checkValue)
>```
><b>Summary:</b> Determines whether the specified value has the bit set compared with the check-value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`checkValue`&nbsp;&nbsp;-&nbsp;&nbsp;The check value.<br />
#### ToStringWithPrefix
>```csharp
>string ToStringWithPrefix(byte[] bytes)
>```
><b>Summary:</b> Converts a byte array to its hexadecimal string representation with a '0x' prefix for each byte and separated with ', '. <code>{ 0x1A, 0x2B, 0x3C }.ToStringWithPrefix() // Gives: "0x1A, 0x2B, 0x3C"</code>
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`bytes`&nbsp;&nbsp;-&nbsp;&nbsp;The byte array to be converted.<br />
>
><b>Returns:</b> A string representation of the byte array in hexadecimal format, prefixed with '0x' for each byte and separated with ', '.
>
><b>Code example:</b>
>```csharp
>byte[] exampleBytes = { 0x1A, 0x2B, 0x3C };
>string hex = ByteHelper.ToStringWithPrefix(exampleBytes);
>Console.WriteLine(hex); // Outputs: 0x1A, 0x2B, 0x3C
>```

<br />

## CSharpKeywordHelper
Helpers for the reserved C# keywords, for code generators that turn arbitrary names into C# identifiers.
><b>Remarks:</b> Only the reserved keywords are covered (including the undocumented `__arglist`, `__makeref`, `__reftype` and `__refvalue`). Contextual keywords such as `var`, `async` or `record` are valid identifiers and are not reported.

>```csharp
>public static class CSharpKeywordHelper
>```

### Static Properties

#### ReservedKeywords
>```csharp
>ReservedKeywords
>```
><b>Summary:</b> Gets the reserved C# keywords, in no particular order.
### Static Methods

#### EnsureIdentifierStart
>```csharp
>string EnsureIdentifierStart(string name, string prefix)
>```
><b>Summary:</b> Puts `prefix` in front of a name that does not start as an identifier does (with a letter or `_`): `2fa` becomes `Header2fa` with the prefix `Header`. An empty name becomes the prefix.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The name.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`prefix`&nbsp;&nbsp;-&nbsp;&nbsp;The prefix to add when needed.<br />
>
><b>Returns:</b> The name, starting as an identifier does.
#### EscapeIfReservedKeyword
>```csharp
>string EscapeIfReservedKeyword(string name)
>```
><b>Summary:</b> Prefixes a name with `@` when it is a reserved C# keyword, so it can be emitted as an identifier (`event` becomes `@event`); any other name is returned unchanged.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The candidate identifier.<br />
>
><b>Returns:</b> An identifier that does not collide with a reserved keyword.
#### IsReservedKeyword
>```csharp
>bool IsReservedKeyword(string name)
>```
><b>Summary:</b> Determines whether a name is a reserved C# keyword (case-sensitive: `Class` is not a keyword).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The name to check.<br />
>
><b>Returns:</b> <see langword="true" /> when `name` is a reserved keyword; otherwise <see langword="false" />.
#### IsValidIdentifier
>```csharp
>bool IsValidIdentifier(string name)
>```
><b>Summary:</b> Determines whether a name is a valid C# identifier without an `@` prefix: it starts with a letter or `_`, has only letters, digits and `_` after that, and is not a reserved keyword.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The name to check.<br />
>
><b>Returns:</b> <see langword="true" /> when `name` can be used as an identifier as it is.
>
><b>Remarks:</b> The check is deliberately conservative: C# also allows some Unicode combining and formatting characters, which this method rejects, so a name it accepts is always valid.

<br />

## CSharpTypeHelper
Helper methods for C# type classification and checking.

>```csharp
>public static class CSharpTypeHelper
>```

### Static Methods

#### GetBaseType
>```csharp
>string GetBaseType(string typeName)
>```
><b>Summary:</b> Gets the base type by removing the nullable marker (?).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`typeName`&nbsp;&nbsp;-&nbsp;&nbsp;The C# type name (e.g., "int?").<br />
>
><b>Returns:</b> The base type (e.g., "int").
#### IsBasicValueType
>```csharp
>bool IsBasicValueType(string typeName)
>```
><b>Summary:</b> Determines if a type is a basic value type (numeric + bool). Handles nullable types by checking the base type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`typeName`&nbsp;&nbsp;-&nbsp;&nbsp;The C# type name (e.g., "int", "bool?").<br />
>
><b>Returns:</b> True if the type is a basic value type.
#### IsExtendedValueType
>```csharp
>bool IsExtendedValueType(string typeName)
>```
><b>Summary:</b> Determines if a type is an extended value type (includes Guid, DateTime, DateTimeOffset, DateOnly, TimeOnly, TimeSpan). Handles nullable types by checking the base type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`typeName`&nbsp;&nbsp;-&nbsp;&nbsp;The C# type name (e.g., "Guid", "DateTimeOffset?").<br />
>
><b>Returns:</b> True if the type is an extended value type.
#### IsNullable
>```csharp
>bool IsNullable(string typeName)
>```
><b>Summary:</b> Determines if a type is nullable (ends with ?).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`typeName`&nbsp;&nbsp;-&nbsp;&nbsp;The C# type name.<br />
>
><b>Returns:</b> True if the type is nullable.
#### IsNumericType
>```csharp
>bool IsNumericType(string typeName)
>```
><b>Summary:</b> Determines if a type is a numeric type (int, long, short, byte, float, double, decimal, Half). Handles nullable types by checking the base type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`typeName`&nbsp;&nbsp;-&nbsp;&nbsp;The C# type name (e.g., "int", "long?").<br />
>
><b>Returns:</b> True if the type is numeric.

<br />

## CardinalDirectionTypeHelper
Enumeration Helper: CardinalDirectionTypeHelper.

>```csharp
>public static class CardinalDirectionTypeHelper
>```

### Static Methods

#### GetByRotationNumberClockwiseUsingMedium
>```csharp
>CardinalDirectionType GetByRotationNumberClockwiseUsingMedium(int rotationNumber)
>```
><b>Summary:</b> Gets the by rotation number clockwise using medium.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`rotationNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The rotation number.<br />
>
><b>Remarks:</b> 0 =&gt; North 1 =&gt; NorthEast 2 =&gt; East 3 =&gt; SouthEast 4 =&gt; South 5 =&gt; SouthWest 6 =&gt; West 7 =&gt; NorthWest.
#### GetTargetCardinalDirectionByGridCells
>```csharp
>CardinalDirectionType GetTargetCardinalDirectionByGridCells(GridCell sourceGridCell, GridCell targetGridCell)
>```
><b>Summary:</b> Gets the target cardinal direction by grid cells.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sourceGridCell`&nbsp;&nbsp;-&nbsp;&nbsp;The source grid cell.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`targetGridCell`&nbsp;&nbsp;-&nbsp;&nbsp;The target grid cell.<br />
#### GetTargetCardinalDirectionByPoint2Ds
>```csharp
>CardinalDirectionType GetTargetCardinalDirectionByPoint2Ds(Point2D sourceGridCell, Point2D targetGridCell)
>```
><b>Summary:</b> Gets the target cardinal direction by point2 ds.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sourceGridCell`&nbsp;&nbsp;-&nbsp;&nbsp;The source grid cell.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`targetGridCell`&nbsp;&nbsp;-&nbsp;&nbsp;The target grid cell.<br />
#### GetTheClosestByAngle
>```csharp
>CardinalDirectionType GetTheClosestByAngle(CardinalDirectionType combinedCardinalDirectionType, double angle)
>```
><b>Summary:</b> Gets the closest by angle.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`combinedCardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the combined cardinal direction.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angle`&nbsp;&nbsp;-&nbsp;&nbsp;The angle.<br />
#### GetWhenRotate180
>```csharp
>CardinalDirectionType GetWhenRotate180(CardinalDirectionType cardinalDirectionTypeToInclude, CardinalDirectionType cardinalDirectionType)
>```
><b>Summary:</b> Gets the when rotate180.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionTypeToInclude`&nbsp;&nbsp;-&nbsp;&nbsp;The cardinal direction type to include.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the cardinal direction.<br />
#### GetWhenRotateLeft
>```csharp
>CardinalDirectionType GetWhenRotateLeft(CardinalDirectionType cardinalDirectionTypeToInclude, CardinalDirectionType cardinalDirectionType, int rotationNumber)
>```
><b>Summary:</b> Gets the when rotate left.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionTypeToInclude`&nbsp;&nbsp;-&nbsp;&nbsp;The cardinal direction type to include.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the cardinal direction.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`rotationNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The rotation number.<br />
#### GetWhenRotateLeft
>```csharp
>CardinalDirectionType GetWhenRotateLeft(CardinalDirectionType cardinalDirectionTypeToInclude, CardinalDirectionType cardinalDirectionType)
>```
><b>Summary:</b> Gets the when rotate left.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionTypeToInclude`&nbsp;&nbsp;-&nbsp;&nbsp;The cardinal direction type to include.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the cardinal direction.<br />
#### GetWhenRotateRight
>```csharp
>CardinalDirectionType GetWhenRotateRight(CardinalDirectionType cardinalDirectionTypeToInclude, CardinalDirectionType cardinalDirectionType, int rotationNumber)
>```
><b>Summary:</b> Gets the when rotate right.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionTypeToInclude`&nbsp;&nbsp;-&nbsp;&nbsp;The cardinal direction type to include.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the cardinal direction.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`rotationNumber`&nbsp;&nbsp;-&nbsp;&nbsp;The rotation number.<br />
#### GetWhenRotateRight
>```csharp
>CardinalDirectionType GetWhenRotateRight(CardinalDirectionType cardinalDirectionTypeToInclude, CardinalDirectionType cardinalDirectionType)
>```
><b>Summary:</b> Gets the when rotate right.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionTypeToInclude`&nbsp;&nbsp;-&nbsp;&nbsp;The cardinal direction type to include.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cardinalDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the cardinal direction.<br />

<br />

## CliHelper
CliHelper.

>```csharp
>public static class CliHelper
>```

### Static Methods

#### GetCurrentVersion
>```csharp
>Version GetCurrentVersion()
>```
><b>Summary:</b> Gets the current version from the executing assembly.
>
><b>Returns:</b> Return the `System.Version` of the CLI tool.

<br />

## CultureHelper
CultureHelper.

>```csharp
>public static class CultureHelper
>```

### Static Methods

#### GetCountryNames
>```csharp
>Dictionary<int, string> GetCountryNames(DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the country names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetCountryNames
>```csharp
>Dictionary<int, string> GetCountryNames(int displayLanguageLcid, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the country names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetCountryNames
>```csharp
>Dictionary<int, string> GetCountryNames(List<int> includeOnlyLcids, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the country names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetCountryNames
>```csharp
>Dictionary<int, string> GetCountryNames(int displayLanguageLcid, List<int> includeOnlyLcids, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the country names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetCountryNames
>```csharp
>Dictionary<int, string> GetCountryNames(List<string> includeOnlyCultureNames, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the country names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyCultureNames`&nbsp;&nbsp;-&nbsp;&nbsp;The include only culture names.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetCountryNames
>```csharp
>Dictionary<int, string> GetCountryNames(int displayLanguageLcid, List<string> includeOnlyCultureNames, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the country names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyCultureNames`&nbsp;&nbsp;-&nbsp;&nbsp;The include only culture names.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetCultureByCountryCodeA2
>```csharp
>Culture GetCultureByCountryCodeA2(string value)
>```
><b>Summary:</b> Gets the culture by country code a2.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCultureByCountryCodeA2
>```csharp
>Culture GetCultureByCountryCodeA2(int displayLanguageLcid, string value)
>```
><b>Summary:</b> Gets the culture by country code a2.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCultureByLcid
>```csharp
>Culture GetCultureByLcid(int lcid)
>```
><b>Summary:</b> Gets the culture by lcid.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`lcid`&nbsp;&nbsp;-&nbsp;&nbsp;The lcid.<br />
#### GetCultureByLcid
>```csharp
>Culture GetCultureByLcid(int displayLanguageLcid, int lcid)
>```
><b>Summary:</b> Gets the culture by lcid.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`lcid`&nbsp;&nbsp;-&nbsp;&nbsp;The lcid.<br />
#### GetCultureFromValue
>```csharp
>Culture GetCultureFromValue(string value)
>```
><b>Summary:</b> Gets the culture from value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCultureFromValue
>```csharp
>Culture GetCultureFromValue(int displayLanguageLcid, string value)
>```
><b>Summary:</b> Gets the culture from value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCultureFromValue
>```csharp
>Culture GetCultureFromValue(int displayLanguageLcid, List<int> includeLcids, string value)
>```
><b>Summary:</b> Gets the culture from value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include lcids.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCultureLcidsWhereCountryIsNotTranslated
>```csharp
>List<int> GetCultureLcidsWhereCountryIsNotTranslated(int displayLanguageLcid, List<int> includeOnlyLcids)
>```
><b>Summary:</b> Gets the culture lcids where country is not translated.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
#### GetCultureLcidsWhereLanguageIsNotTranslated
>```csharp
>List<int> GetCultureLcidsWhereLanguageIsNotTranslated(int displayLanguageLcid, List<int> includeOnlyLcids)
>```
><b>Summary:</b> Gets the culture lcids where language is not translated.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
#### GetCultures
>```csharp
>List<Culture> GetCultures()
>```
><b>Summary:</b> Gets cultures.
#### GetCultures
>```csharp
>List<Culture> GetCultures(List<int> includeOnlyLcids)
>```
><b>Summary:</b> Gets the cultures.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
#### GetCultures
>```csharp
>List<Culture> GetCultures(List<string> includeOnlyCultureNames)
>```
><b>Summary:</b> Gets the cultures.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyCultureNames`&nbsp;&nbsp;-&nbsp;&nbsp;The include only culture names.<br />
#### GetCultures
>```csharp
>List<Culture> GetCultures(int displayLanguageLcid)
>```
><b>Summary:</b> Gets the cultures.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
#### GetCultures
>```csharp
>List<Culture> GetCultures(int displayLanguageLcid, List<int> includeOnlyLcids)
>```
><b>Summary:</b> Gets the cultures.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
#### GetCultures
>```csharp
>List<Culture> GetCultures(int displayLanguageLcid, List<string> includeOnlyCultureNames)
>```
><b>Summary:</b> Gets the cultures.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyCultureNames`&nbsp;&nbsp;-&nbsp;&nbsp;The include only culture names.<br />
#### GetCulturesByCountryCodeA2
>```csharp
>List<Culture> GetCulturesByCountryCodeA2(string value)
>```
><b>Summary:</b> Gets the cultures by country code a2.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCulturesByCountryCodeA2
>```csharp
>List<Culture> GetCulturesByCountryCodeA2(int displayLanguageLcid, string value)
>```
><b>Summary:</b> Gets the cultures by country code a2.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCulturesByLanguageCodeA2
>```csharp
>List<Culture> GetCulturesByLanguageCodeA2(string value)
>```
><b>Summary:</b> Gets the cultures by language code a2.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCulturesByLanguageCodeA2
>```csharp
>List<Culture> GetCulturesByLanguageCodeA2(int displayLanguageLcid, string value)
>```
><b>Summary:</b> Gets the cultures by language code a2.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
#### GetCulturesForCountries
>```csharp
>List<Culture> GetCulturesForCountries()
>```
><b>Summary:</b> Gets the cultures for countries.
#### GetCulturesForLanguages
>```csharp
>List<Culture> GetCulturesForLanguages()
>```
><b>Summary:</b> Gets the cultures for languages.
#### GetLanguageNames
>```csharp
>Dictionary<int, string> GetLanguageNames(DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the language names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetLanguageNames
>```csharp
>Dictionary<int, string> GetLanguageNames(int displayLanguageLcid, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the language names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetLanguageNames
>```csharp
>Dictionary<int, string> GetLanguageNames(List<int> includeOnlyLcids, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the language names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetLanguageNames
>```csharp
>Dictionary<int, string> GetLanguageNames(int displayLanguageLcid, List<int> includeOnlyLcids, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the language names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyLcids`&nbsp;&nbsp;-&nbsp;&nbsp;The include only lcids.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetLanguageNames
>```csharp
>Dictionary<int, string> GetLanguageNames(List<string> includeOnlyCultureNames, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the language names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyCultureNames`&nbsp;&nbsp;-&nbsp;&nbsp;The include only culture names.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetLanguageNames
>```csharp
>Dictionary<int, string> GetLanguageNames(int displayLanguageLcid, List<string> includeOnlyCultureNames, DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Gets the language names.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`displayLanguageLcid`&nbsp;&nbsp;-&nbsp;&nbsp;The display language lcid.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeOnlyCultureNames`&nbsp;&nbsp;-&nbsp;&nbsp;The include only culture names.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetSupportedCultures
>```csharp
>IList<Culture> GetSupportedCultures(int displayLanguageLcid = 1033)
>```

<br />

## CultureInfoHelper
Provides utility methods for working with `System.Globalization.CultureInfo` objects.

>```csharp
>public static class CultureInfoHelper
>```

### Static Methods

#### GetCulturesFromNames
>```csharp
>IList<CultureInfo> GetCulturesFromNames(IEnumerable<string> cultureNames)
>```
><b>Summary:</b> Creates a list of `System.Globalization.CultureInfo` objects from culture names or locale IDs (LCIDs).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureNames`&nbsp;&nbsp;-&nbsp;&nbsp;An enumerable collection of culture names (e.g., "en-US") or LCID strings (e.g., "1033").<br />
>
><b>Returns:</b> A list of `System.Globalization.CultureInfo` objects corresponding to the provided names or LCIDs.

<br />

## DataAnnotationHelper
Provides utility methods for validating objects using Data Annotations validation attributes.

>```csharp
>public static class DataAnnotationHelper
>```

### Static Methods

#### TryValidate
>```csharp
>bool TryValidate(T data, out IList`1 validationResults, bool validateAllProperties = True)
>```
><b>Summary:</b> Attempts to validate an object using Data Annotations and returns the validation results.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`data`&nbsp;&nbsp;-&nbsp;&nbsp;The object to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`validationResults`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the validation results if validation failed; otherwise, an empty list.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`validateAllProperties`&nbsp;&nbsp;-&nbsp;&nbsp;If , validates all properties; otherwise, validates only required properties.<br />
>
><b>Returns:</b> <see langword="true" /> if validation succeeded; otherwise, <see langword="false" />.
#### TryValidateOutToString
>```csharp
>bool TryValidateOutToString(T data, out string validationMessage, bool validateAllProperties = True)
>```
><b>Summary:</b> Attempts to validate an object and returns a formatted string of validation error messages.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`data`&nbsp;&nbsp;-&nbsp;&nbsp;The object to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`validationMessage`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains a formatted string of error messages if validation failed; otherwise, an empty string.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`validateAllProperties`&nbsp;&nbsp;-&nbsp;&nbsp;If , validates all properties; otherwise, validates only required properties.<br />
>
><b>Returns:</b> <see langword="true" /> if validation succeeded; otherwise, <see langword="false" />.
#### TryValidateOutToValidationException
>```csharp
>bool TryValidateOutToValidationException(T data, out ValidationException validationException, bool validateAllProperties = True)
>```
><b>Summary:</b> Attempts to validate an object and returns a `System.ComponentModel.DataAnnotations.ValidationException` containing error messages if validation fails.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`data`&nbsp;&nbsp;-&nbsp;&nbsp;The object to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`validationException`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains a  with error messages if validation failed; otherwise, an empty exception.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`validateAllProperties`&nbsp;&nbsp;-&nbsp;&nbsp;If , validates all properties; otherwise, validates only required properties.<br />
>
><b>Returns:</b> <see langword="true" /> if validation succeeded; otherwise, <see langword="false" />.

<br />

## DateTimeHelper
DateTimeHelper.

>```csharp
>public static class DateTimeHelper
>```

### Static Methods

#### TryParseShortDateUi
>```csharp
>bool TryParseShortDateUi(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short date using the current UI culture's date format. Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortDateUsingSpecificCulture
>```csharp
>bool TryParseShortDateUsingSpecificCulture(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short date using a specific culture's date format.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUi
>```csharp
>bool TryParseShortTimeUi(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short time using the current UI culture's time format (12-hour or 24-hour). Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUiUtc
>```csharp
>bool TryParseShortTimeUiUtc(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short UTC time using the current UI culture's time format (12-hour or 24-hour). Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUsingSpecificCulture
>```csharp
>bool TryParseShortTimeUsingSpecificCulture(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short time using a specific culture's time format (12-hour or 24-hour).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUsingSpecificCultureUtc
>```csharp
>bool TryParseShortTimeUsingSpecificCultureUtc(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short UTC time using a specific culture's time format (12-hour or 24-hour).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime in UTC,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseUi
>```csharp
>bool TryParseUi(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a `DateTime` using the current UI culture's date and time format. Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseUsingSpecificCulture
>```csharp
>bool TryParseUsingSpecificCulture(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a DateTime using a specific culture's date and time format.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTime,
            if the parse operation was successful; otherwise, contains the default DateTime.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryValidateRange
>```csharp
>bool TryValidateRange(DateTime? from, DateTime? to, TimeSpan? maxWindow, out string errorMessage)
>```
><b>Summary:</b> Checks an optional `from`/`to` pair, such as the query parameters of a search: both or neither must be given, `from` must not be after `to`, and the span between them must not be longer than `maxWindow`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`from`&nbsp;&nbsp;-&nbsp;&nbsp;The start of the range, or .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`to`&nbsp;&nbsp;-&nbsp;&nbsp;The end of the range, or .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxWindow`&nbsp;&nbsp;-&nbsp;&nbsp;The longest allowed span; no limit when .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`errorMessage`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , what is wrong; otherwise, .<br />
>
><b>Returns:</b> <see langword="true" /> if the range is valid or both ends are missing; otherwise, <see langword="false" />.

<br />

## DateTimeOffsetHelper
DateTimeOffsetHelper.

>```csharp
>public static class DateTimeOffsetHelper
>```

### Static Methods

#### TryParseShortDateUi
>```csharp
>bool TryParseShortDateUi(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short date using the current UI culture's date format. Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortDateUsingSpecificCulture
>```csharp
>bool TryParseShortDateUsingSpecificCulture(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short date using a specific culture's date format.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUi
>```csharp
>bool TryParseShortTimeUi(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short time using the current UI culture's time format (12-hour or 24-hour). Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUiUtc
>```csharp
>bool TryParseShortTimeUiUtc(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short UTC time using the current UI culture's time format (12-hour or 24-hour). Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUsingSpecificCulture
>```csharp
>bool TryParseShortTimeUsingSpecificCulture(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short time using a specific culture's time format (12-hour or 24-hour).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseShortTimeUsingSpecificCultureUtc
>```csharp
>bool TryParseShortTimeUsingSpecificCultureUtc(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a short UTC time using a specific culture's time format (12-hour or 24-hour).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset in UTC,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseUi
>```csharp
>bool TryParseUi(string value, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a `DateTimeOffset` using the current UI culture's date and time format. Use this variant when parsing input from a user interface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryParseUsingSpecificCulture
>```csharp
>bool TryParseUsingSpecificCulture(string value, CultureInfo cultureInfo, out DateTime result)
>```
><b>Summary:</b> Tries to parse a string representation of a `DateTimeOffset` using a specific culture's date and time format.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture info to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;
            When this method returns, contains the parsed DateTimeOffset,
            if the parse operation was successful; otherwise, contains the default DateTimeOffset.
            <br />
>
><b>Returns:</b> <see langword="true" /> if the parsing was successful; otherwise, <see langword="false" />.
#### TryValidateRange
>```csharp
>bool TryValidateRange(DateTimeOffset? from, DateTimeOffset? to, TimeSpan? maxWindow, out string errorMessage)
>```
><b>Summary:</b> Checks an optional `from`/`to` pair, such as the query parameters of a search: both or neither must be given, `from` must not be after `to`, and the span between them must not be longer than `maxWindow`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`from`&nbsp;&nbsp;-&nbsp;&nbsp;The start of the range, or .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`to`&nbsp;&nbsp;-&nbsp;&nbsp;The end of the range, or .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxWindow`&nbsp;&nbsp;-&nbsp;&nbsp;The longest allowed span; no limit when .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`errorMessage`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , what is wrong; otherwise, .<br />
>
><b>Returns:</b> <see langword="true" /> if the range is valid or both ends are missing; otherwise, <see langword="false" />.

<br />

## DayOfWeekHelper
DayOfWeekHelper.

>```csharp
>public static class DayOfWeekHelper
>```

### Static Methods

#### GetDescription
>```csharp
>string GetDescription(DayOfWeek dayOfWeek, CultureInfo culture = null)
>```
><b>Summary:</b> Gets the description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day of week.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`culture`&nbsp;&nbsp;-&nbsp;&nbsp;The culture.<br />
#### GetDescriptions
>```csharp
>Dictionary<DayOfWeek, string> GetDescriptions(CultureInfo culture = null)
>```
><b>Summary:</b> Gets the descriptions.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`culture`&nbsp;&nbsp;-&nbsp;&nbsp;The culture.<br />
#### TryParseDescription
>```csharp
>bool TryParseDescription(string value, out DayOfWeek dayOfWeek, CultureInfo culture = null)
>```
><b>Summary:</b> Tries the parse description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;The day of week.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`culture`&nbsp;&nbsp;-&nbsp;&nbsp;The culture.<br />
>
><b>Remarks:</b> The description is matched case-insensitively. Use `Atc.Helpers.DayOfWeekHelper.TryParseDescription(System.String,System.Boolean,System.DayOfWeek@,System.Globalization.CultureInfo)` with `ignoreCase: false` to require an exact match.
#### TryParseDescription
>```csharp
>bool TryParseDescription(string value, bool ignoreCase, out DayOfWeek dayOfWeek, CultureInfo culture = null)
>```
><b>Summary:</b> Tries to parse the localized description of a day of the week, such as "Monday" or "mandag".
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The description to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , a description that differs only in case matches; set it to  to require an exact match.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dayOfWeek`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the day with that description; otherwise, .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`culture`&nbsp;&nbsp;-&nbsp;&nbsp;The culture of the descriptions, or  for the current UI culture.<br />
>
><b>Returns:</b> <see langword="true" /> if `value` is the description of a day; otherwise, <see langword="false" />.

<br />

## DirectoryInfoHelper
Provides utility methods for working with `System.IO.DirectoryInfo` objects.

>```csharp
>public static class DirectoryInfoHelper
>```

### Static Methods

#### GetTempPath
>```csharp
>DirectoryInfo GetTempPath()
>```
><b>Summary:</b> Gets a `System.IO.DirectoryInfo` object representing the system's temporary folder.
>
><b>Returns:</b> A `System.IO.DirectoryInfo` for the temp path.
#### GetTempPathWithSubFolder
>```csharp
>DirectoryInfo GetTempPathWithSubFolder(string folderName)
>```
><b>Summary:</b> Gets a `System.IO.DirectoryInfo` object representing a subfolder within the system's temporary folder.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`folderName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the subfolder within the temp directory.<br />
>
><b>Returns:</b> A `System.IO.DirectoryInfo` for the temp path with the specified subfolder.

<br />

## DropDownFirstItemTypeHelper
Enumeration Helper: DropDownFirstItemTypeHelper.

>```csharp
>public static class DropDownFirstItemTypeHelper
>```

### Static Methods

#### EnsureFirstItemType
>```csharp
>List<string> EnsureFirstItemType(List<string> list, DropDownFirstItemType dropDownFirstItemType)
>```
><b>Summary:</b> Ensures the first type of the item.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`list`&nbsp;&nbsp;-&nbsp;&nbsp;The list.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
#### GetEnumGuid
>```csharp
>Guid GetEnumGuid(DropDownFirstItemType dropDownFirstItemType)
>```
><b>Summary:</b> Gets the enumeration GUID.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>
><b>Returns:</b> The `System.Guid`.
#### GetItemFromEnumGuid
>```csharp
>DropDownFirstItemType GetItemFromEnumGuid(Guid key)
>```
><b>Summary:</b> Gets the item from enumeration GUID.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;
            The key.
            <br />
>
><b>Returns:</b> The `Atc.DropDownFirstItemType`.

<br />

## EnumHelper
Enumeration Helper: EnumHelper.

>```csharp
>public static class EnumHelper
>```

### Static Methods

#### ConvertEnumToArray
>```csharp
>Array ConvertEnumToArray(Type enumType, DropDownFirstItemType dropDownFirstItemType = None, bool useDescriptionAttribute = False, bool includeDefault = True, SortDirectionType sortDirectionType = None, bool byFlagIncludeBase = True, bool byFlagIncludeCombined = True)
>```
><b>Summary:</b> Converts the enum to array.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the enum.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useDescriptionAttribute`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use description attribute].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [include default].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sortDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the sort direction.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeBase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [by flag include base].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeCombined`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [by flag include combined].<br />
#### ConvertEnumToDictionary
>```csharp
>Dictionary<int, string> ConvertEnumToDictionary(Type enumType, DropDownFirstItemType dropDownFirstItemType = None, bool useDescriptionAttribute = False, bool includeDefault = True, SortDirectionType sortDirectionType = None, bool byFlagIncludeBase = True, bool byFlagIncludeCombined = True)
>```
><b>Summary:</b> Converts the enum to dictionary.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the enum.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useDescriptionAttribute`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use description attribute].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [include default].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sortDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the sort direction.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeBase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [by flag include base].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeCombined`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [by flag include combined].<br />
#### ConvertEnumToDictionaryWithStringKey
>```csharp
>Dictionary<string, string> ConvertEnumToDictionaryWithStringKey(Type enumType, DropDownFirstItemType dropDownFirstItemType = None, bool useDescriptionAttribute = False, bool includeDefault = True, SortDirectionType sortDirectionType = None, bool byFlagIncludeBase = True, bool byFlagIncludeCombined = True)
>```
><b>Summary:</b> Converts the enum to dictionary with string key.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the enum.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useDescriptionAttribute`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [use description attribute].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [include default].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sortDirectionType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the sort direction.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeBase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [by flag include base].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeCombined`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [by flag include combined].<br />
#### ConvertEnumToReadOnlyDictionary
>```csharp
>IReadOnlyDictionary<T, int> ConvertEnumToReadOnlyDictionary(bool includeDefault = True, bool byFlagIncludeBase = True, bool byFlagIncludeCombined = True)
>```
><b>Summary:</b> Builds a read-only map from each defined enum member to its underlying `System.Int32` value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;If set to  the 0-valued member is included.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeBase`&nbsp;&nbsp;-&nbsp;&nbsp;For  enums, include the single-bit base values.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`byFlagIncludeCombined`&nbsp;&nbsp;-&nbsp;&nbsp;For  enums, include the multi-bit combined values.<br />
>
><b>Returns:</b> An `System.Collections.Generic.IReadOnlyDictionary`2` keyed by the typed enum value with its underlying `System.Int32` as the value. Suitable for severity-rank or threshold lookup tables that previously required a hand-rolled `Dictionary&lt;TEnum, int&gt;` literal.
#### GetDescription
>```csharp
>string GetDescription(Enum enumeration)
>```
><b>Summary:</b> Gets the description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enumeration.<br />
#### GetEnumValue
>```csharp
>T GetEnumValue(string value, bool ignoreCase = True)
>```
><b>Summary:</b> Gets the enum value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [ignore case].<br />
>
><b>Returns:</b> If parsed successfully and defined as a valid enum value, the enum value is returned; Otherwise the default value is returned.
>
><b>Remarks:</b> Like `System.Enum.Parse(System.Type,System.String,System.Boolean)`, it accepts a name or a defined numeric value, so "3" gives the member with the value 3. To accept names only, use `ToEnumByNameOrDefault` or `TryParseEnumByName` on the string.
#### GetIndividualValues
>```csharp
>IList<T> GetIndividualValues(bool includeDefault = True)
>```
><b>Summary:</b> Retrieves individual flag values from a enum.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;Includes the default '0' value if true.<br />
>
><b>Returns:</b> A list of individual values.
#### GetIndividualValuesByCombinedValueFromFlagEnum
>```csharp
>IList<T> GetIndividualValuesByCombinedValueFromFlagEnum(T combinedValue, bool includeDefault = True)
>```
><b>Summary:</b> Extracts and returns individual flags from a combined flag value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`combinedValue`&nbsp;&nbsp;-&nbsp;&nbsp;The aggregate value of flags.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;Includes the default '0' value if true.<br />
>
><b>Returns:</b> A list of matching individual flags.
#### GetIndividualValuesFromEnum
>```csharp
>IList<T> GetIndividualValuesFromEnum(bool includeDefault = True)
>```
><b>Summary:</b> Retrieves values from a regular (non-flag) enum.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;Includes the default '0' value if true.<br />
>
><b>Returns:</b> A list of enum values.
#### GetIndividualValuesFromFlagEnum
>```csharp
>IList<T> GetIndividualValuesFromFlagEnum(bool includeDefault = True)
>```
><b>Summary:</b> Retrieves individual flag values from a flag-based enum.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDefault`&nbsp;&nbsp;-&nbsp;&nbsp;Includes the default '0' value if true.<br />
>
><b>Returns:</b> A list of individual flag values.
#### GetName
>```csharp
>string GetName(Enum enumeration)
>```
><b>Summary:</b> Gets the name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`enumeration`&nbsp;&nbsp;-&nbsp;&nbsp;The enumeration.<br />
#### GetNameDifferences
>```csharp
>EnumNameDifferences GetNameDifferences(bool ignoreCase = True)
>```
><b>Summary:</b> Finds the names that two enum types do not share. Use it in a unit test as a safety net for name-based mapping with `MapTo`, so adding a value to one enum and not the other fails the build instead of throwing at run time.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , names that differ only in case match, as in MapTo.<br />
>
><b>Returns:</b> The names found in only one of the two enums; both lists are empty when the names match.
>
><b>Remarks:</b> Only names are compared, not numeric values, by the rule `MapTo` follows: leave `ignoreCase` set to match how it compares names. A name that matches names of the other enum that differ only in case, such as `ok` for `Ok` and `OK`, has no match there, as in `MapTo`.
>
><b>Code example:</b>
>```csharp
> var differences = EnumHelper.GetNameDifferences<PetType, ApiPetType>();
> Assert.False(differences.HasDifferences, differences.ToString());
>
> // When the target may have extra values, check one direction only:
> Assert.Empty(differences.OnlyInSource);
>```
#### GetNameDifferences
>```csharp
>EnumNameDifferences GetNameDifferences(IEnumerable<TSource> values, bool ignoreCase = True)
>```
><b>Summary:</b> Finds the names that a list of values and an enum type do not share. Use it in a unit test as a safety net for mapping by name between your own enum and something that is not one, such as an extensible enum generated by Atc.Rest.Api.SourceGenerator, so a value added on one side and not the other fails the build instead of falling back at run time.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values to compare with the names of , such as the
            KnownValues of a generated extensible enum.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  (the default), names that differ only in case match; set it to  to require an exact match.<br />
>
><b>Returns:</b> The names found on only one of the two sides; both lists are empty when the names match.
>
><b>Remarks:</b> The name of each value is its `System.Object.ToString`: the value on the wire for a generated extensible enum, the string itself for a string. Duplicates count once, and <see langword="null" /> items are ignored. The names are matched with the member names of `TTarget` as `ToEnumByNameOrDefault` matches them, so it guards a mapping by that method; it doesn't read `System.Runtime.Serialization.EnumMemberAttribute` or `System.Text.Json.Serialization.JsonStringEnumMemberNameAttribute`: for a mapping by `ToEnumByWireValueOrDefault`, use `Atc.Helpers.EnumHelper.GetWireValueDifferences``2(System.Collections.Generic.IEnumerable{``0},System.Boolean)`.<br>`Atc.Helpers.EnumNameDifferences.OnlyInSource` lists the values with no member in `TTarget`: they fall back when mapped onto it. `Atc.Helpers.EnumNameDifferences.OnlyInTarget` lists the members whose value no value maps to, such as your own `Unknown`.<br>Names are compared case-insensitively by default, as `ToEnumByNameOrDefault` compares them. When the mapping passes `ignoreCase: false`, pass it here too, so `online` and `Online` differ here as they do in the mapping. A value that matches member names that differ only in case, such as `ok` for `Ok` and `OK`, has no match, as in the mapping.
>
><b>Code example:</b>
>```csharp
>var differences = EnumHelper.GetNameDifferences<ApiDeviceStatus, DeviceStatus>(ApiDeviceStatus.KnownValues);
>Assert.Empty(differences.OnlyInSource);
>```
#### GetValueFromDescription
>```csharp
>T GetValueFromDescription(string description)
>```
><b>Summary:</b> Gets the value from the description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The description.<br />
>
><b>Returns:</b> The associated enumeration value.
>
><b>Remarks:</b> The description is matched case-insensitively against the member names and their localized description, `System.ComponentModel.DescriptionAttribute`, `System.ComponentModel.DisplayNameAttribute` and `System.ComponentModel.DataAnnotations.DisplayAttribute`. Use `Atc.Helpers.EnumHelper.GetValueFromDescription``1(System.String,System.Boolean)` with `ignoreCase: false` to require an exact match.
#### GetValueFromDescription
>```csharp
>T GetValueFromDescription(string description, bool ignoreCase)
>```
><b>Summary:</b> Gets the value from the description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The description.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to , text that differs only in case matches; set it to  to require an exact match.<br />
>
><b>Returns:</b> The associated enumeration value, or the default value of `T` when nothing matches.
>
><b>Remarks:</b> The description is matched against the member names and their localized description, `System.ComponentModel.DescriptionAttribute`, `System.ComponentModel.DisplayNameAttribute` and `System.ComponentModel.DataAnnotations.DisplayAttribute`.
#### GetWireValueDifferences
>```csharp
>EnumNameDifferences GetWireValueDifferences(IEnumerable<TSource> values, bool ignoreCase = True)
>```
><b>Summary:</b> Finds the values on the wire that a list of values and an enum type do not share, where the enum carries its values on the wire with `System.Runtime.Serialization.EnumMemberAttribute` or `System.Text.Json.Serialization.JsonStringEnumMemberNameAttribute`. Use it in a unit test as a safety net for mapping with `ToEnumByWireValueOrDefault`, such as from an extensible enum generated by Atc.Rest.Api.SourceGenerator, so a value added on one side and not the other fails the build instead of falling back at run time.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values to compare with the values on the wire of ,
            such as the KnownValues of a generated extensible enum.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  (the default), values that differ only in case match; set it to  to require an exact match.<br />
>
><b>Returns:</b> The values on the wire found on only one of the two sides; both lists are empty when they match.
>
><b>Remarks:</b> The value on the wire of each value is its `System.Object.ToString`. Duplicates count once, and <see langword="null" /> items are ignored. They are matched with `TTarget` exactly as `ToEnumByWireValueOrDefault` matches them: by the `System.Text.Json.Serialization.JsonStringEnumMemberNameAttribute` name, else the `System.Runtime.Serialization.EnumMemberAttribute` value, and also the member name, case-insensitively unless `ignoreCase` is <see langword="false" />. A value that matches members with different values only when case is ignored has no match, as in the mapping.<br>`Atc.Helpers.EnumNameDifferences.OnlyInSource` lists the values with no member in `TTarget`: they fall back when mapped onto it. `Atc.Helpers.EnumNameDifferences.OnlyInTarget` lists the values on the wire of the members whose value no value maps to, such as `Unknown` for your own `Unknown` member.
>
><b>Code example:</b>
>```csharp
>var differences = EnumHelper.GetWireValueDifferences<ApiDeviceStatus, DeviceStatus>(ApiDeviceStatus.KnownValues);
>Assert.Empty(differences.OnlyInSource);
>```

<br />

## EnumNameDifferences
The names that two enum types do not share, as found by `Atc.Helpers.EnumHelper.GetNameDifferences``2(System.Boolean)`, or that a list of values and an enum type do not share, as found by `Atc.Helpers.EnumHelper.GetNameDifferences``2(System.Collections.Generic.IEnumerable{``0},System.Boolean)` and, by value on the wire, `Atc.Helpers.EnumHelper.GetWireValueDifferences``2(System.Collections.Generic.IEnumerable{``0},System.Boolean)`.

>```csharp
>public class EnumNameDifferences : IEquatable<EnumNameDifferences>
>```

### Properties

#### HasDifferences
>```csharp
>HasDifferences
>```
><b>Summary:</b> Gets a value indicating whether either enum has a name the other lacks.
#### OnlyInSource
>```csharp
>OnlyInSource
>```
><b>Summary:</b> The names of `SourceType` with no match in `TargetType`, in declaration order (or in the order of the values compared): the values that cannot be mapped by name from source to target.
#### OnlyInTarget
>```csharp
>OnlyInTarget
>```
><b>Summary:</b> The names of `TargetType` with no match in `SourceType`: for two enum types, in declaration order, the values that `MapTo` cannot map back from target to source; for a list of values, the names, or values on the wire, of the members whose value no value maps to.
#### SourceType
>```csharp
>SourceType
>```
><b>Summary:</b> The first enum type, or the type of the values compared (such as a generated extensible enum), typically the one values are mapped from.
#### TargetType
>```csharp
>TargetType
>```
><b>Summary:</b> The second enum type, typically the one values are mapped to.
### Methods

#### <Clone>$
>```csharp
>EnumNameDifferences <Clone>$()
>```
#### Deconstruct
>```csharp
>void Deconstruct(out Type SourceType, out Type TargetType, out IReadOnlyList`1 OnlyInSource, out IReadOnlyList`1 OnlyInTarget)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(EnumNameDifferences other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### ToString
>```csharp
>string ToString()
>```
><b>Summary:</b> Describes the differences, for use as an assertion message.
>
><b>Returns:</b> For example "Only in PetType: None. Only in ApiPetType: Unknown.", or a sentence saying the names match.

<br />

## FileHelper
File-related helper methods with safe wrappers around common I/O operations.
><b>Remarks:</b> - All text read/write operations use UTF-8 encoding. - Methods that read from a non-existing file return an empty result rather than throwing. - `Atc.Helpers.FileHelper.GetFiles(System.String,System.String,System.IO.SearchOption)` and its overload delegate to an extension method `GetFilesForAuthorizedAccess` that skips folders/files where access is unauthorized.
<b>Code example:</b>
>```csharp
> var dir = new DirectoryInfo(@"C:\Logs");
> var files = FileHelper.GetFiles(dir, "*.log");
>
> foreach (var file in files)
> {
>     var lines = await FileHelper.ReadAllTextToLinesAsync(file, cancellationToken);
>     // process lines…
> }
>
> var output = new FileInfo(@"C:\out\data.txt");
> await FileHelper.WriteAllTextAsync(output, "Hello", cancellationToken);
>```

>```csharp
>public static class FileHelper
>```

### Static Fields

#### LineBreaks
>```csharp
>string[] LineBreaks
>```
><b>Summary:</b> Line-break tokens recognized when splitting text into lines.
### Static Methods

#### GetFiles
>```csharp
>FileInfo[] GetFiles(string path, string searchPattern = *.*, SearchOption searchOption = AllDirectories)
>```
><b>Summary:</b> Gets files under `path` that match `searchPattern`, recursively if `searchOption` is `System.IO.SearchOption.AllDirectories`, skipping any files or directories where access is unauthorized.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The root directory path.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`searchPattern`&nbsp;&nbsp;-&nbsp;&nbsp;The search pattern. Default is *.*.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`searchOption`&nbsp;&nbsp;-&nbsp;&nbsp;
            The directory search option. Default is .
            <br />
>
><b>Returns:</b> Matching files with inaccessible paths skipped.
#### GetFiles
>```csharp
>FileInfo[] GetFiles(DirectoryInfo path, string searchPattern = *.*, SearchOption searchOption = AllDirectories)
>```
><b>Summary:</b> Gets files under `path` that match `searchPattern`, recursively if `searchOption` is `System.IO.SearchOption.AllDirectories`, skipping any files or directories where access is unauthorized.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The root directory.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`searchPattern`&nbsp;&nbsp;-&nbsp;&nbsp;The search pattern. Default is *.*.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`searchOption`&nbsp;&nbsp;-&nbsp;&nbsp;
            The directory search option. Default is .
            <br />
>
><b>Returns:</b> Matching files with inaccessible paths skipped.
#### ReadAllText
>```csharp
>string ReadAllText(FileInfo fileInfo)
>```
><b>Summary:</b> Reads the entire file as UTF-8 text.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>
><b>Returns:</b> The file contents. If the file does not exist, returns `System.String.Empty`.
#### ReadAllTextAsync
>```csharp
>Task<string> ReadAllTextAsync(FileInfo fileInfo, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously reads the entire file as UTF-8 text.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task producing the file contents. If the file does not exist, the task returns `System.String.Empty`.
#### ReadAllTextToLines
>```csharp
>string[] ReadAllTextToLines(FileInfo fileInfo)
>```
><b>Summary:</b> Reads the entire file as UTF-8 text and splits it into lines, preserving empty lines and original line-breaks boundaries.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>
><b>Returns:</b> An array of lines. If the file does not exist, returns `System.Array.Empty``1`.
#### ReadAllTextToLinesAsync
>```csharp
>Task<string[]> ReadAllTextToLinesAsync(FileInfo fileInfo, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously reads the entire file as UTF-8 text and splits it into lines, preserving empty lines and original line-breaks boundaries.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task producing an array of lines. If the file does not exist, returns `System.Array.Empty``1`.
#### ReadToByteArray
>```csharp
>byte[] ReadToByteArray(FileInfo fileInfo)
>```
><b>Summary:</b> Reads the file into a byte array.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>
><b>Returns:</b> The file contents as a byte array.
#### ReadToByteArrayAsync
>```csharp
>Task<byte[]> ReadToByteArrayAsync(FileInfo fileInfo, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously reads the file into a byte array.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task producing the file contents as a byte array.
#### ReadToMemoryStream
>```csharp
>MemoryStream ReadToMemoryStream(FileInfo fileInfo)
>```
><b>Summary:</b> Reads the file into a `System.IO.MemoryStream`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>
><b>Returns:</b> A `System.IO.MemoryStream` containing the file contents.
#### ReadToMemoryStreamAsync
>```csharp
>Task<MemoryStream> ReadToMemoryStreamAsync(FileInfo fileInfo, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously reads the file into a `System.IO.MemoryStream`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The file to read.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task producing a `System.IO.MemoryStream` containing the file contents.
#### WriteAllText
>```csharp
>void WriteAllText(FileInfo fileInfo, string content)
>```
><b>Summary:</b> Writes `content` to `fileInfo` using UTF-8 encoding. Creates the file if it does not exist, and overwrites if it does.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`content`&nbsp;&nbsp;-&nbsp;&nbsp;The content to write.<br />
#### WriteAllTextAsync
>```csharp
>Task WriteAllTextAsync(FileInfo fileInfo, string content, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously writes `content` to `fileInfo` using UTF-8 encoding. Creates the file if it does not exist, and overwrites if it does.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`content`&nbsp;&nbsp;-&nbsp;&nbsp;The content to write.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.
#### WriteAllTextIfChanged
>```csharp
>bool WriteAllTextIfChanged(FileInfo fileInfo, string content, bool useLineFeedLineEndings = False)
>```
><b>Summary:</b> Writes `content` to `fileInfo` as UTF-8 without a byte order mark, but only when the file does not already hold that content, so its timestamp - and any build, watcher or bundler that looks at it - is left alone. The directory is created when needed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`content`&nbsp;&nbsp;-&nbsp;&nbsp;The content to write.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useLineFeedLineEndings`&nbsp;&nbsp;-&nbsp;&nbsp;Whether to write LF line endings only (see remarks).<br />
>
><b>Returns:</b> <see langword="true" /> when the file was written; <see langword="false" /> when it already held the content.
>
><b>Remarks:</b> With `useLineFeedLineEndings` the content is written with LF line endings only, so the output is the same on every platform (content built from `\n` and from `System.Environment.NewLine` does not reach the file as a mix). An existing file with the same text in CRLF throughout (a git checkout with `core.autocrlf=true`) then counts as unchanged; one with mixed line endings is rewritten.
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(FileInfo fileInfo, T model)
>```
><b>Summary:</b> Writes `model` to `fileInfo` as JSON using default serializer options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFile(System.IO.FileInfo,`0)`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(FileInfo fileInfo, T model, JsonSerializerOptions serializeOptions)
>```
><b>Summary:</b> Writes `model` to `fileInfo` as JSON using the provided serializer options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFile(System.IO.FileInfo,`0,System.Text.Json.JsonSerializerOptions)`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(Stream utf8Json, T model)
>```
><b>Summary:</b> Serializes `model` as JSON to a writable stream using default serializer options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFile(System.IO.Stream,`0)`. The stream is <b>not</b> disposed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(Stream utf8Json, T model, JsonSerializerOptions serializeOptions)
>```
><b>Summary:</b> Serializes `model` as JSON to a writable stream using the provided serializer options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFile(System.IO.Stream,`0,System.Text.Json.JsonSerializerOptions)`. The stream is <b>not</b> disposed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(FileInfo fileInfo, T model, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously writes `model` to `fileInfo` as JSON using default serializer options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFileAsync(System.IO.FileInfo,`0,System.Threading.CancellationToken)`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(FileInfo fileInfo, T model, JsonSerializerOptions serializeOptions, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously writes `model` to `fileInfo` as JSON using the provided serializer options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFileAsync(System.IO.FileInfo,`0,System.Text.Json.JsonSerializerOptions,System.Threading.CancellationToken)`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(Stream utf8Json, T model, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously serializes `model` as JSON to a writable stream using default serializer options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFileAsync(System.IO.Stream,`0,System.Threading.CancellationToken)`. The stream is <b>not</b> disposed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(Stream utf8Json, T model, JsonSerializerOptions serializeOptions, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously serializes `model` as JSON to a writable stream using the provided options. Delegates to `Atc.Helpers.FileHelper`1.WriteModelToJsonFileAsync(System.IO.Stream,`0,System.Text.Json.JsonSerializerOptions,System.Threading.CancellationToken)`. The stream is <b>not</b> disposed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.

<br />

## FileHelper&lt;T&gt;
JSON file helper for reading/writing a model of type `T`.
><b>Remarks:</b> - Uses `System.Text.Json.JsonSerializer`. - Default overloads obtain options from `JsonSerializerOptionsFactory.Create()`. - Read methods require the file to exist; otherwise a `System.IO.FileNotFoundException` is thrown. - Write methods overwrite the destination file if it exists. - Text I/O uses UTF-8 encoding.
<b>Code example:</b>
>```csharp
> var fi = new FileInfo("settings.json");
> var settings = FileHelper<AppSettings>.ReadJsonFileToModel(fi);
>
> // Modify and save
> FileHelper<AppSettings>.WriteModelToJsonFile(fi, settings);
>```

>```csharp
>public static class FileHelper&lt;T&gt;
>```

### Static Methods

#### ReadJsonFileToModel
>```csharp
>T ReadJsonFileToModel(FileInfo fileInfo)
>```
><b>Summary:</b> Reads the JSON file and deserializes it to `T` using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The JSON file to read.<br />
>
><b>Returns:</b> The deserialized model, or <see langword="null" /> if the payload is JSON <see langword="null" /> .
#### ReadJsonFileToModel
>```csharp
>T ReadJsonFileToModel(FileInfo fileInfo, JsonSerializerOptions serializeOptions)
>```
><b>Summary:</b> Reads the JSON file and deserializes it to `T` using the provided serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The JSON file to read.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>
><b>Returns:</b> The deserialized model, or <see langword="null" /> if the payload is JSON <see langword="null" /> .
#### ReadJsonFileToModel
>```csharp
>T ReadJsonFileToModel(Stream utf8Json)
>```
><b>Summary:</b> Deserializes JSON from a readable stream to `T` using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A readable stream containing UTF-8 encoded JSON. The stream is NOT disposed.<br />
>
><b>Returns:</b> The deserialized model, or <see langword="null" /> if the payload is JSON <see langword="null" /> .
#### ReadJsonFileToModel
>```csharp
>T ReadJsonFileToModel(Stream utf8Json, JsonSerializerOptions serializeOptions)
>```
><b>Summary:</b> Deserializes JSON from a readable stream to `T` using the provided options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A readable stream containing UTF-8 encoded JSON. The stream is NOT disposed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>
><b>Returns:</b> The deserialized model, or <see langword="null" /> if the payload is JSON <see langword="null" /> .
#### ReadJsonFileToModelAsync
>```csharp
>Task<T> ReadJsonFileToModelAsync(FileInfo fileInfo, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously reads the JSON file and deserializes it to `T` using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The JSON file to read.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task whose result is the deserialized model, or <see langword="null" /> if the payload is JSON <see langword="null" /> .
#### ReadJsonFileToModelAsync
>```csharp
>Task<T> ReadJsonFileToModelAsync(FileInfo fileInfo, JsonSerializerOptions serializeOptions, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously reads the JSON file and deserializes it to `T` using the provided serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The JSON file to read.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task whose result is the deserialized model, or <see langword="null" /> if the payload is JSON <see langword="null" /> .
#### ReadJsonFileToModelAsync
>```csharp
>Task<T> ReadJsonFileToModelAsync(Stream utf8Json, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously deserializes JSON from a readable stream to `T` using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A readable stream containing UTF-8 encoded JSON. The stream is NOT disposed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task whose result is the deserialized model, or <see langword="null" /> if the payload is JSON `null`.
#### ReadJsonFileToModelAsync
>```csharp
>Task<T> ReadJsonFileToModelAsync(Stream utf8Json, JsonSerializerOptions serializeOptions, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously deserializes JSON from a readable stream to `T` using the provided options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A readable stream containing UTF-8 encoded JSON. The stream is NOT disposed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task whose result is the deserialized model, or <see langword="null" /> if the payload is JSON `null`.
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(FileInfo fileInfo, T model)
>```
><b>Summary:</b> Writes `model` to `fileInfo` as JSON using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(FileInfo fileInfo, T model, JsonSerializerOptions serializeOptions)
>```
><b>Summary:</b> Writes `model` to `fileInfo` as JSON using the provided serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(Stream utf8Json, T model)
>```
><b>Summary:</b> Serializes `model` as JSON to a writable stream using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON. The stream is NOT disposed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
#### WriteModelToJsonFile
>```csharp
>void WriteModelToJsonFile(Stream utf8Json, T model, JsonSerializerOptions serializeOptions)
>```
><b>Summary:</b> Serializes `model` as JSON to a writable stream using the provided options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON. The stream is NOT disposed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(FileInfo fileInfo, T model, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously writes `model` to `fileInfo` as JSON using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(FileInfo fileInfo, T model, JsonSerializerOptions serializeOptions, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously writes `model` to `fileInfo` as JSON using the provided serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The destination JSON file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(Stream utf8Json, T model, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously serializes `model` as JSON to a writable stream using default serializer options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON. The stream is NOT disposed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.
#### WriteModelToJsonFileAsync
>```csharp
>Task WriteModelToJsonFileAsync(Stream utf8Json, T model, JsonSerializerOptions serializeOptions, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously serializes `model` as JSON to a writable stream using the provided options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`utf8Json`&nbsp;&nbsp;-&nbsp;&nbsp;A writable stream that will receive UTF-8 JSON. The stream is NOT disposed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`model`&nbsp;&nbsp;-&nbsp;&nbsp;The model instance to serialize.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`serializeOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The  to use.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that completes when the write has finished.

<br />

## FileSystemTransaction
Records file and folder changes so that an operation that fails half-way can leave the file system as it found it - for example a scaffolding or migration command that writes several files into a project.
><b>Remarks:</b> `Atc.Helpers.FileSystemTransaction.Begin` opens a transaction for the current execution flow (it flows across <see langword="await" />, like `System.Threading.AsyncLocal`1`). Each file is recorded before it is first written - its content, or that it was not there - and so is each folder that gets created. Disposed without `Atc.Helpers.FileSystemTransaction.Commit`, the files are put back, the new files deleted and the new folders removed. Reads see the files as written, so an operation can read back what it wrote.<br>Only writes made through the static members (`Atc.Helpers.FileSystemTransaction.WriteAllText(System.String,System.String)`, `Atc.Helpers.FileSystemTransaction.Copy(System.String,System.String,System.Boolean)`, `Atc.Helpers.FileSystemTransaction.CreateDirectory(System.String)`, ...) or announced with `Atc.Helpers.FileSystemTransaction.TrackFile(System.String)` / `Atc.Helpers.FileSystemTransaction.TrackDirectory(System.String)` are recorded; what an external process writes is not. Without an open transaction, the static members just write.<br>This is a best-effort undo, not an atomic file-system transaction: a file that cannot be restored (locked, access denied) is skipped and the others are still restored.
<b>Code example:</b>
>```csharp
>var exitCode = FileSystemTransaction.Run(() =>
>{
>    FileSystemTransaction.CreateDirectory(projectFolder);
>    FileSystemTransaction.WriteAllText(Path.Combine(projectFolder, "Program.cs"), content);
>    return RunNextStep(); // non-zero: everything written above is put back
>});
>```

>```csharp
>public class FileSystemTransaction : IDisposable
>```

### Static Properties

#### Current
>```csharp
>Current
>```
><b>Summary:</b> Gets the transaction that writes on the current execution flow are recorded in, or <see langword="null" /> when none is open.
### Static Methods

#### Begin
>```csharp
>FileSystemTransaction Begin()
>```
><b>Summary:</b> Opens a transaction for the writes on the current execution flow until it is disposed. Transactions nest: the inner one is current until it is disposed, then the outer one is current again.
>
><b>Returns:</b> The transaction; dispose it, after `Atc.Helpers.FileSystemTransaction.Commit` to keep the changes.
#### Copy
>```csharp
>void Copy(string sourceFileName, string destFileName, bool overwrite)
>```
><b>Summary:</b> Copies a file as `System.IO.File.Copy(System.String,System.String,System.Boolean)` does, recording the destination in the open transaction first.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sourceFileName`&nbsp;&nbsp;-&nbsp;&nbsp;The file to copy.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`destFileName`&nbsp;&nbsp;-&nbsp;&nbsp;The copy.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`overwrite`&nbsp;&nbsp;-&nbsp;&nbsp;Whether an existing destination file is overwritten.<br />
#### CreateDirectory
>```csharp
>DirectoryInfo CreateDirectory(string path)
>```
><b>Summary:</b> Creates a folder and the missing folders above it as `System.IO.Directory.CreateDirectory(System.String)` does, recording the outermost new folder in the open transaction first.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The folder to create.<br />
>
><b>Returns:</b> The information of the created (or already existing) folder.
#### Delete
>```csharp
>void Delete(string path)
>```
><b>Summary:</b> Deletes a file as `System.IO.File.Delete(System.String)` does, recording it in the open transaction first so it can be restored.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The file.<br />
#### Run
>```csharp
>int Run(Func<int> operation, int successResult = 0)
>```
><b>Summary:</b> Runs an operation in a transaction: what it writes is kept when it returns `successResult` (0 by default, as a process exit code), and put back otherwise or when it throws.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`operation`&nbsp;&nbsp;-&nbsp;&nbsp;The operation; returns a result code.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`successResult`&nbsp;&nbsp;-&nbsp;&nbsp;The result code that means success.<br />
>
><b>Returns:</b> The operation's result code.
#### WriteAllBytes
>```csharp
>void WriteAllBytes(string path, byte[] bytes)
>```
><b>Summary:</b> Writes a binary file as `System.IO.File.WriteAllBytes(System.String,System.Byte[])` does, recording it in the open transaction first.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`bytes`&nbsp;&nbsp;-&nbsp;&nbsp;The bytes to write.<br />
#### WriteAllText
>```csharp
>void WriteAllText(string path, string contents)
>```
><b>Summary:</b> Writes a text file as `System.IO.File.WriteAllText(System.String,System.String)` does, recording it in the open transaction first.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`contents`&nbsp;&nbsp;-&nbsp;&nbsp;The text to write.<br />
#### WriteAllText
>```csharp
>void WriteAllText(string path, string contents, Encoding encoding)
>```
><b>Summary:</b> Writes a text file as `System.IO.File.WriteAllText(System.String,System.String,System.Text.Encoding)` does, recording it in the open transaction first.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The file.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`contents`&nbsp;&nbsp;-&nbsp;&nbsp;The text to write.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`encoding`&nbsp;&nbsp;-&nbsp;&nbsp;The encoding to write the text with.<br />
### Properties

#### HasChanges
>```csharp
>HasChanges
>```
><b>Summary:</b> Gets a value indicating whether the transaction has recorded a change.
### Methods

#### Commit
>```csharp
>void Commit()
>```
><b>Summary:</b> Keeps the changes: disposing no longer puts them back.
#### Dispose
>```csharp
>void Dispose()
>```
><b>Summary:</b> Puts back the recorded changes, unless committed, and closes the transaction.
#### TrackDirectory
>```csharp
>void TrackDirectory(string path)
>```
><b>Summary:</b> Records a folder before it is created: the outermost of it and its parents that does not exist yet is removed (with everything in it) when the transaction is not committed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The folder about to be created.<br />
#### TrackFile
>```csharp
>void TrackFile(string path)
>```
><b>Summary:</b> Records a file before it is first changed (its content, or that it does not exist), so that it is restored when the transaction is not committed. Later calls for the same file are ignored.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The file about to be written or deleted.<br />

<br />

## GlobHelper
Matches paths against glob patterns, such as `/api/**/users/*` or `src/**/*.cs`.
><b>Remarks:</b> Paths and patterns are split into segments at `/` and `\`. In a pattern:<br><list type="bullet"> <item> <description>a segment `**` matches zero or more whole segments;</description> </item> <item> <description> `*` inside a segment matches any characters within that segment (a segment of just `*` matches any one segment);</description> </item> <item> <description> `?` matches exactly one character within a segment;</description> </item> <item> <description>anything else matches literally.</description> </item> </list> A leading separator is ignored, so `pets/*` and `/pets/*` are the same pattern. Matching runs in time proportional to the product of the segment counts, so patterns such as `/**/a/**/b/**/c` do not backtrack exponentially.

>```csharp
>public static class GlobHelper
>```

### Static Methods

#### IsMatch
>```csharp
>bool IsMatch(string path, string pattern, bool ignoreCase = True)
>```
><b>Summary:</b> Determines whether a path matches a glob pattern.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The path, e.g. /api/v1/users/42 or src\Atc\Helpers\GlobHelper.cs.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pattern`&nbsp;&nbsp;-&nbsp;&nbsp;The glob pattern, e.g. /api/**/users/*.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;Whether letters match regardless of case.<br />
>
><b>Returns:</b> <see langword="true" /> when the whole path matches the pattern; otherwise <see langword="false" />.
>
><b>Code example:</b>
>```csharp
>GlobHelper.IsMatch("/api/v1/users/42", "/api/**/users/*"); // true
>GlobHelper.IsMatch("src/a/b/Program.cs", "src/**/*.cs");   // true
>GlobHelper.IsMatch("/pets", "/pets/*");                    // false
>```
#### IsMatchAny
>```csharp
>bool IsMatchAny(string path, IEnumerable<string> patterns, bool ignoreCase = True)
>```
><b>Summary:</b> Determines whether a path matches any of the glob patterns.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`path`&nbsp;&nbsp;-&nbsp;&nbsp;The path.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`patterns`&nbsp;&nbsp;-&nbsp;&nbsp;The glob patterns (see ).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ignoreCase`&nbsp;&nbsp;-&nbsp;&nbsp;Whether letters match regardless of case.<br />
>
><b>Returns:</b> <see langword="true" /> when the path matches at least one pattern; otherwise <see langword="false" />.

<br />

## GuidHelper
Helper methods for creating `System.Guid` values.

>```csharp
>public static class GuidHelper
>```

### Static Methods

#### CreateDeterministic
>```csharp
>Guid CreateDeterministic(string[] components)
>```
><b>Summary:</b> Creates a deterministic `System.Guid` from one or more components: the same components always give the same `System.Guid`, so it can serve as a stable id derived from natural keys (e.g. a source system and its id).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`components`&nbsp;&nbsp;-&nbsp;&nbsp;The ordered components; at least one, none of them .<br />
>
><b>Returns:</b> The deterministic `System.Guid`.
>
><b>Remarks:</b> The components are joined with '-', encoded as UTF-8 and hashed with SHA-256; the first 16 bytes of the hash become the `System.Guid` (via `System.Guid.#ctor(System.Byte[])`). The result is stable across platforms and versions of this library, so it is safe to store.<br>The `System.Guid` does not carry RFC 4122/9562 version and variant bits, so it is not a standard UUIDv5. Because the components are joined with '-', ("a-b", "c") and ("a", "b-c") give the same `System.Guid`; avoid '-' in components when that matters.
>
><b>Code example:</b>
>```csharp
>var id = GuidHelper.CreateDeterministic("device", "123");
>// Always 9174bb27-8d27-375a-3046-9518b6264ddc
>```

<br />

## HmacSignatureHelper
Computes and checks HMAC signatures written as hex, such as the signature header of a webhook (for example `X-Hub-Signature-256: sha256=5c1f...`).
><b>Remarks:</b> Checking compares in constant time, so the time taken does not reveal how much of a forged signature was right.

>```csharp
>public static class HmacSignatureHelper
>```

### Static Methods

#### ComputeHexSignature
>```csharp
>string ComputeHexSignature(HmacAlgorithm algorithm, byte[] payload, byte[] key)
>```
><b>Summary:</b> Computes the HMAC of `payload` with `key`, as lower-case hex.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`algorithm`&nbsp;&nbsp;-&nbsp;&nbsp;The hash function.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`payload`&nbsp;&nbsp;-&nbsp;&nbsp;The signed bytes, such as the raw request body.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The shared secret.<br />
>
><b>Returns:</b> The signature as lower-case hex, without a prefix.
#### ComputeHexSignature
>```csharp
>string ComputeHexSignature(HmacAlgorithm algorithm, string payload, string key)
>```
><b>Summary:</b> Computes the HMAC of a text payload with a text key, both encoded as UTF-8, as lower-case hex.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`algorithm`&nbsp;&nbsp;-&nbsp;&nbsp;The hash function.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`payload`&nbsp;&nbsp;-&nbsp;&nbsp;The signed text, such as the raw request body.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The shared secret.<br />
>
><b>Returns:</b> The signature as lower-case hex, without a prefix.
#### IsValidHexSignature
>```csharp
>bool IsValidHexSignature(HmacAlgorithm algorithm, string signature, byte[] payload, byte[] key, string prefix = null)
>```
><b>Summary:</b> Checks a hex signature against the HMAC of `payload` with `key`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`algorithm`&nbsp;&nbsp;-&nbsp;&nbsp;The hash function.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`signature`&nbsp;&nbsp;-&nbsp;&nbsp;The received signature, in upper- or lower-case hex, with  in front when one is given.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`payload`&nbsp;&nbsp;-&nbsp;&nbsp;The signed bytes exactly as received, such as the raw request body.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The shared secret.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`prefix`&nbsp;&nbsp;-&nbsp;&nbsp;Text in front of the hex that must be present, such as "sha256="; matched case-insensitively.<br />
>
><b>Returns:</b> <see langword="true" /> if the signature matches; otherwise, <see langword="false" />, also when it is missing, lacks the prefix, or is not valid hex.
#### IsValidHexSignature
>```csharp
>bool IsValidHexSignature(HmacAlgorithm algorithm, string signature, string payload, string key, string prefix = null)
>```
><b>Summary:</b> Checks a hex signature against the HMAC of a text payload with a text key, both encoded as UTF-8.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`algorithm`&nbsp;&nbsp;-&nbsp;&nbsp;The hash function.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`signature`&nbsp;&nbsp;-&nbsp;&nbsp;The received signature, in upper- or lower-case hex, with  in front when one is given.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`payload`&nbsp;&nbsp;-&nbsp;&nbsp;The signed text exactly as received, such as the raw request body.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The shared secret.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`prefix`&nbsp;&nbsp;-&nbsp;&nbsp;Text in front of the hex that must be present, such as "sha256="; matched case-insensitively.<br />
>
><b>Returns:</b> <see langword="true" /> if the signature matches; otherwise, <see langword="false" />, also when it is missing, lacks the prefix, or is not valid hex.

<br />

## InternetBrowserHelper
Provides utility methods for detecting, controlling, and opening URLs in common internet browsers.
><b>Remarks:</b> Supports Brave, Firefox, Ghost Browser, Chrome, Edge, Internet Explorer, Opera, and Safari.

>```csharp
>public static class InternetBrowserHelper
>```

### Static Methods

#### CloseMainWindowOnAllRunningInternetBrowsers
>```csharp
>void CloseMainWindowOnAllRunningInternetBrowsers()
>```
><b>Summary:</b> Closes the main window on all running internet browser instances.
#### CloseMainWindowOnRunningBraveInstances
>```csharp
>void CloseMainWindowOnRunningBraveInstances()
>```
><b>Summary:</b> Closes the main window on all running Brave browser instances.
#### CloseMainWindowOnRunningFirefoxInstances
>```csharp
>void CloseMainWindowOnRunningFirefoxInstances()
>```
><b>Summary:</b> Closes the main window on all running Firefox browser instances.
#### CloseMainWindowOnRunningGhostBrowserInstances
>```csharp
>void CloseMainWindowOnRunningGhostBrowserInstances()
>```
><b>Summary:</b> Closes the main window on all running Ghost Browser instances.
#### CloseMainWindowOnRunningGoogleChromeInstances
>```csharp
>void CloseMainWindowOnRunningGoogleChromeInstances()
>```
><b>Summary:</b> Closes the main window on all running Google Chrome browser instances.
#### CloseMainWindowOnRunningMicrosoftEdgeInstances
>```csharp
>void CloseMainWindowOnRunningMicrosoftEdgeInstances()
>```
><b>Summary:</b> Closes the main window on all running Microsoft Edge browser instances.
#### CloseMainWindowOnRunningMicrosoftInternetExplorerInstances
>```csharp
>void CloseMainWindowOnRunningMicrosoftInternetExplorerInstances()
>```
><b>Summary:</b> Closes the main window on all running Microsoft Internet Explorer instances.
#### CloseMainWindowOnRunningOperaInstances
>```csharp
>void CloseMainWindowOnRunningOperaInstances()
>```
><b>Summary:</b> Closes the main window on all running Opera browser instances.
#### CloseMainWindowOnRunningSafariInstances
>```csharp
>void CloseMainWindowOnRunningSafariInstances()
>```
><b>Summary:</b> Closes the main window on all running Safari browser instances.
#### GetRunningInternetBrowsers
>```csharp
>IList<string> GetRunningInternetBrowsers()
>```
><b>Summary:</b> Gets a list of currently running internet browsers.
>
><b>Returns:</b> A list of browser names that are currently running.
#### IsBraveRunning
>```csharp
>bool IsBraveRunning()
>```
><b>Summary:</b> Determines whether Brave browser is currently running.
>
><b>Returns:</b> <see langword="true" /> if Brave is running; otherwise, <see langword="false" />.
#### IsFirefoxRunning
>```csharp
>bool IsFirefoxRunning()
>```
><b>Summary:</b> Determines whether Firefox browser is currently running.
>
><b>Returns:</b> <see langword="true" /> if Firefox is running; otherwise, <see langword="false" />.
#### IsGhostBrowserRunning
>```csharp
>bool IsGhostBrowserRunning()
>```
><b>Summary:</b> Determines whether Ghost Browser is currently running.
>
><b>Returns:</b> <see langword="true" /> if Ghost Browser is running; otherwise, <see langword="false" />.
#### IsGoogleChromeRunning
>```csharp
>bool IsGoogleChromeRunning()
>```
><b>Summary:</b> Determines whether Google Chrome browser is currently running.
>
><b>Returns:</b> <see langword="true" /> if Google Chrome is running; otherwise, <see langword="false" />.
#### IsMicrosoftEdgeRunning
>```csharp
>bool IsMicrosoftEdgeRunning()
>```
><b>Summary:</b> Determines whether Microsoft Edge browser is currently running.
>
><b>Returns:</b> <see langword="true" /> if Microsoft Edge is running; otherwise, <see langword="false" />.
#### IsMicrosoftInternetExplorerRunning
>```csharp
>bool IsMicrosoftInternetExplorerRunning()
>```
><b>Summary:</b> Determines whether Microsoft Internet Explorer is currently running.
>
><b>Returns:</b> <see langword="true" /> if Internet Explorer is running; otherwise, <see langword="false" />.
#### IsOperaRunning
>```csharp
>bool IsOperaRunning()
>```
><b>Summary:</b> Determines whether Opera browser is currently running.
>
><b>Returns:</b> <see langword="true" /> if Opera is running; otherwise, <see langword="false" />.
#### IsSafariRunning
>```csharp
>bool IsSafariRunning()
>```
><b>Summary:</b> Determines whether Safari browser is currently running.
>
><b>Returns:</b> <see langword="true" /> if Safari is running; otherwise, <see langword="false" />.
#### KillAllRunningInternetBrowsers
>```csharp
>void KillAllRunningInternetBrowsers()
>```
><b>Summary:</b> Terminates all running internet browser processes.
#### KillRunningBraveInstances
>```csharp
>void KillRunningBraveInstances()
>```
><b>Summary:</b> Terminates all running Brave browser processes.
#### KillRunningFirefoxInstances
>```csharp
>void KillRunningFirefoxInstances()
>```
><b>Summary:</b> Terminates all running Firefox browser processes.
#### KillRunningGhostBrowserInstances
>```csharp
>void KillRunningGhostBrowserInstances()
>```
><b>Summary:</b> Terminates all running Ghost Browser processes.
#### KillRunningGoogleChromeInstances
>```csharp
>void KillRunningGoogleChromeInstances()
>```
><b>Summary:</b> Terminates all running Google Chrome browser processes.
#### KillRunningMicrosoftEdgeInstances
>```csharp
>void KillRunningMicrosoftEdgeInstances()
>```
><b>Summary:</b> Terminates all running Microsoft Edge browser processes.
#### KillRunningMicrosoftInternetExplorerInstances
>```csharp
>void KillRunningMicrosoftInternetExplorerInstances()
>```
><b>Summary:</b> Terminates all running Microsoft Internet Explorer processes.
#### KillRunningOperaInstances
>```csharp
>void KillRunningOperaInstances()
>```
><b>Summary:</b> Terminates all running Opera browser processes.
#### KillRunningSafariInstances
>```csharp
>void KillRunningSafariInstances()
>```
><b>Summary:</b> Terminates all running Safari browser processes.
#### OpenUrl
>```csharp
>bool OpenUrl(string url)
>```
><b>Summary:</b> Open the given url in the default browser on the machine.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`url`&nbsp;&nbsp;-&nbsp;&nbsp;The URL.<br />
>
><b>Returns:</b> <see langword="true" /> if the url is started in a browser; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Only url with the http or https protocol is supported.
#### OpenUrl
>```csharp
>bool OpenUrl(Uri uri)
>```
><b>Summary:</b> Open the given url in the default browser on the machine.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`uri`&nbsp;&nbsp;-&nbsp;&nbsp;The URL.<br />
>
><b>Returns:</b> <see langword="true" /> if the url is started in a browser; otherwise, <see langword="false" />.
>
><b>Remarks:</b> Only url with the http or https protocol is supported.

<br />

## InvariantCasingHelper
Changes the case of text with the invariant culture, but keeps a letter as written when its cased form is not a letter to the running .NET runtime.
><b>Remarks:</b> Case mapping follows the platform's Unicode data (ICU on Linux), which can be newer than the runtime's own Unicode tables: a letter can then map to a character the runtime (and the C# compiler) does not know as a letter yet - for example U+A7D3 upper-cases to U+A7D2 with Unicode 17. Keeping such a letter as written means the same input gives the same output on every platform, and a valid identifier stays a valid identifier after casing.

>```csharp
>public static class InvariantCasingHelper
>```

### Static Methods

#### Keep
>```csharp
>char Keep(char original, char cased)
>```
><b>Summary:</b> Returns the cased character, unless a letter was cased to a character this runtime does not know as a letter.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`original`&nbsp;&nbsp;-&nbsp;&nbsp;The character before casing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cased`&nbsp;&nbsp;-&nbsp;&nbsp;The character after casing.<br />
>
><b>Returns:</b> `cased`, or `original` when only that one is a letter.
#### Keep
>```csharp
>string Keep(string original, string cased)
>```
><b>Summary:</b> Returns the cased text, with each letter that was cased to a character this runtime does not know as a letter put back as it was. A letter of two code units (a surrogate pair) is checked as one.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`original`&nbsp;&nbsp;-&nbsp;&nbsp;The text before casing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cased`&nbsp;&nbsp;-&nbsp;&nbsp;The text after casing (invariant casing keeps the length).<br />
>
><b>Returns:</b> The cased text with such letters as they were; `cased` when the lengths differ.
#### ToLower
>```csharp
>char ToLower(char value)
>```
><b>Summary:</b> Lower-cases a character with the invariant culture, keeping a letter whose lower case is no letter to this runtime.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The character.<br />
>
><b>Returns:</b> The lower-case character, or `value` itself.
#### ToLower
>```csharp
>string ToLower(string value)
>```
><b>Summary:</b> Lower-cases a text with the invariant culture, keeping each letter whose lower case is no letter to this runtime.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The text.<br />
>
><b>Returns:</b> The lower-case text; <see langword="null" /> or empty text is returned as it is.
#### ToLowerFirst
>```csharp
>string ToLowerFirst(string value)
>```
><b>Summary:</b> Lower-cases the first character of a text and leaves the rest as it is.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The text.<br />
>
><b>Returns:</b> The text with its first character lower-cased; <see langword="null" /> or empty text is returned as it is.
#### ToUpper
>```csharp
>char ToUpper(char value)
>```
><b>Summary:</b> Upper-cases a character with the invariant culture, keeping a letter whose upper case is no letter to this runtime.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The character.<br />
>
><b>Returns:</b> The upper-case character, or `value` itself.
#### ToUpper
>```csharp
>string ToUpper(string value)
>```
><b>Summary:</b> Upper-cases a text with the invariant culture, keeping each letter whose upper case is no letter to this runtime.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The text.<br />
>
><b>Returns:</b> The upper-case text; <see langword="null" /> or empty text is returned as it is.
#### ToUpperFirst
>```csharp
>string ToUpperFirst(string value)
>```
><b>Summary:</b> Upper-cases the first character of a text and leaves the rest as it is.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The text.<br />
>
><b>Returns:</b> The text with its first character upper-cased; <see langword="null" /> or empty text is returned as it is.

<br />

## MathHelper
The MathHelper module contains procedures used to preform math operations.

>```csharp
>public static class MathHelper
>```

### Static Methods

#### Acos
>```csharp
>double Acos(double value)
>```
><b>Summary:</b> Returns the angle whose cosine is the specified number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;A number representing a cosine, where -1 ≤d≤ 1.<br />
#### AreDegreesEqual
>```csharp
>bool AreDegreesEqual(double degrees1, double degrees2, double tolerance)
>```
><b>Summary:</b> Determines whether two headings point the same way within a tolerance, taking the wrap at 0/360 into account (359.9 and 0.1 are 0.2 degrees apart).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees1`&nbsp;&nbsp;-&nbsp;&nbsp;The first heading, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees2`&nbsp;&nbsp;-&nbsp;&nbsp;The second heading, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tolerance`&nbsp;&nbsp;-&nbsp;&nbsp;The largest allowed difference, in degrees.<br />
>
><b>Returns:</b> <see langword="true" /> if the headings differ by at most `tolerance`; otherwise, <see langword="false" />.
#### Asin
>```csharp
>double Asin(double value)
>```
><b>Summary:</b> Returns the angle whose sine is the specified number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;A number representing a sine, where -1 ≤d≤ 1.<br />
#### Atan
>```csharp
>double Atan(double value)
>```
><b>Summary:</b> Returns the angle whose tangent is the specified number.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;A number representing a tangent.<br />
#### Atan2Degrees
>```csharp
>double Atan2Degrees(double y, double x)
>```
><b>Summary:</b> Returns the angle of the vector (`x`, `y`) in degrees, using the mathematical convention: 0 degrees along +x, increasing counter-clockwise.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`y`&nbsp;&nbsp;-&nbsp;&nbsp;The y component of the vector.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`x`&nbsp;&nbsp;-&nbsp;&nbsp;The x component of the vector.<br />
>
><b>Returns:</b> The angle in the range [0, 360); 0 for the zero vector.
#### CelsiusToFahrenheit
>```csharp
>double CelsiusToFahrenheit(double celsius)
>```
><b>Summary:</b> Celsius to fahrenheit.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`celsius`&nbsp;&nbsp;-&nbsp;&nbsp;The celsius.<br />
#### Cos
>```csharp
>double Cos(double degrees)
>```
><b>Summary:</b> Returns the cosine of the specified angle.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;An angle, measured in degrees.<br />
#### DegreesDifference
>```csharp
>double DegreesDifference(double fromDegrees, double toDegrees)
>```
><b>Summary:</b> Returns the signed turn from one heading to another, taking the shortest way round.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fromDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading to turn from, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`toDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading to turn to, in degrees.<br />
>
><b>Returns:</b> The difference in the range (-180, 180]: positive for a counter-clockwise turn, negative for a clockwise turn. `System.Double.NaN` if either heading is `System.Double.NaN` or infinite.
#### DegreesToRadians
>```csharp
>double DegreesToRadians(double degrees)
>```
><b>Summary:</b> This function converts degrees to radians.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;An angle, measured in degrees.<br />
#### EnsureDegreesAreBetween0And360
>```csharp
>double EnsureDegreesAreBetween0And360(double degrees)
>```
><b>Summary:</b> Returns the specified angle as the same angle with a value in the range [0, 360).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;An angle, measured in degrees.<br />
>
><b>Returns:</b> The equivalent angle in the range [0, 360), computed in constant time for any finite value; `System.Double.NaN` if `degrees` is `System.Double.NaN` or infinite.
#### EnsureDegreesAreBetween0And360
>```csharp
>Point2D EnsureDegreesAreBetween0And360(Point2D degrees)
>```
><b>Summary:</b> Returns the 2 specified angles as the same 2 angles with values in the range [0, 360).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;2 angles, measured in degrees.<br />
>
><b>Returns:</b> The angles in the range [0, 360); an axis that is `System.Double.NaN` or infinite becomes `System.Double.NaN`.
#### EnsureDegreesAreBetween0And360
>```csharp
>Point3D EnsureDegreesAreBetween0And360(Point3D degrees)
>```
><b>Summary:</b> Returns the 3 specified angles as the same 3 angles with values in the range [0, 360).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;3 angles, measured in degrees.<br />
>
><b>Returns:</b> The angles in the range [0, 360); an axis that is `System.Double.NaN` or infinite becomes `System.Double.NaN`.
#### FahrenheitToCelsius
>```csharp
>double FahrenheitToCelsius(double fahrenheit)
>```
><b>Summary:</b> Fahrenheit to celsius.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fahrenheit`&nbsp;&nbsp;-&nbsp;&nbsp;The fahrenheit.<br />
#### IsEqualToZero
>```csharp
>bool IsEqualToZero(double value)
>```
><b>Summary:</b> Determines whether [is equal to zero] [the specified value].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> <see langword="true" /> if [is equal to zero] [the specified value]; otherwise, <see langword="false" />.
#### IsEquals
>```csharp
>bool IsEquals(double value1, double value2)
>```
><b>Summary:</b> Determines whether the specified value1 is equals.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value1`&nbsp;&nbsp;-&nbsp;&nbsp;The value1.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value2`&nbsp;&nbsp;-&nbsp;&nbsp;The value2.<br />
>
><b>Returns:</b> <see langword="true" /> if the specified value1 is equals; otherwise, <see langword="false" />.
#### IsEquals
>```csharp
>bool IsEquals(double value1, double value2, double tolerance)
>```
><b>Summary:</b> Determines whether two values are equal within the specified tolerance.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value1`&nbsp;&nbsp;-&nbsp;&nbsp;The first value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value2`&nbsp;&nbsp;-&nbsp;&nbsp;The second value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tolerance`&nbsp;&nbsp;-&nbsp;&nbsp;The largest allowed absolute difference.<br />
>
><b>Returns:</b> <see langword="true" /> if the values differ by at most `tolerance`; otherwise, <see langword="false" /> (also when either value is `System.Double.NaN`).
#### Max
>```csharp
>int Max(int[] values)
>```
><b>Summary:</b> Maxes the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### Max
>```csharp
>int Max(List<int> values)
>```
><b>Summary:</b> Maxes the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### Max
>```csharp
>double Max(double[] values)
>```
><b>Summary:</b> Maxes the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### Max
>```csharp
>double Max(List<double> values)
>```
><b>Summary:</b> Maxes the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### Min
>```csharp
>int Min(int[] values)
>```
><b>Summary:</b> Min the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### Min
>```csharp
>int Min(List<int> values)
>```
><b>Summary:</b> Min the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### Min
>```csharp
>double Min(double[] values)
>```
><b>Summary:</b> Min the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### Min
>```csharp
>double Min(List<double> values)
>```
><b>Summary:</b> Min the specified values.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`values`&nbsp;&nbsp;-&nbsp;&nbsp;The values.<br />
#### NormalizeDegrees
>```csharp
>double NormalizeDegrees(double degrees, double snapTolerance = 0)
>```
><b>Summary:</b> Returns the specified angle as the same angle in the range [0, 360), and snaps a result that lies within `snapTolerance` below 360 to 0.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;An angle, measured in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`snapTolerance`&nbsp;&nbsp;-&nbsp;&nbsp;
            How close to 360 (in degrees) a result may be and still be returned as 0, for example 1e-9 to turn
            359.9999999999 into 0. Use 0 to disable snapping.
            <br />
>
><b>Returns:</b> The equivalent angle in the range [0, 360); `System.Double.NaN` if `degrees` is `System.Double.NaN` or infinite.
#### Percentage
>```csharp
>double Percentage(double totalValue, double value, int digits = 2, bool limit0To100 = False)
>```
><b>Summary:</b> Percentages the specified total value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`totalValue`&nbsp;&nbsp;-&nbsp;&nbsp;The total value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`digits`&nbsp;&nbsp;-&nbsp;&nbsp;The digits.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`limit0To100`&nbsp;&nbsp;-&nbsp;&nbsp;If set, the calculated percentage will be round up/down to min 0 or max 100.<br />
>
><b>Returns:</b> The calculated percentage.
>
><b>Code usage:</b>
>```csharp
>double value = MathUtil.Percentage(totalValue, value);
>```
>
><b>Code example:</b>
>```csharp
>double totalValue = 100;
>double value = 10;
>double procentage = MathUtil.Percentage(totalValue, value);
>```
#### PercentageAsInteger
>```csharp
>int PercentageAsInteger(double totalValue, double value)
>```
><b>Summary:</b> Percentages as integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`totalValue`&nbsp;&nbsp;-&nbsp;&nbsp;The total value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>
><b>Returns:</b> The calculated percentage.
>
><b>Code usage:</b>
>```csharp
>int value = MathUtil.PercentageAsInteger(totalValue, value);
>```
>
><b>Code example:</b>
>```csharp
>double totalValue = 100;
>double value = 10;
>int procentage = MathUtil.PercentageAsInteger(totalValue, value);
>```
#### RadiansToDegrees
>```csharp
>double RadiansToDegrees(double radians)
>```
><b>Summary:</b> This function converts radians to degrees.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radians`&nbsp;&nbsp;-&nbsp;&nbsp;An angle, measured in radians.<br />
#### Sin
>```csharp
>double Sin(double degrees)
>```
><b>Summary:</b> Returns the sine of the specified angle.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;An angle, measured in degrees.<br />
#### SnapToGrid
>```csharp
>double SnapToGrid(double value, double step)
>```
><b>Summary:</b> Rounds a value to the nearest multiple of `step` (midpoints round away from zero).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to snap.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`step`&nbsp;&nbsp;-&nbsp;&nbsp;The grid size; must be greater than 0.<br />
>
><b>Returns:</b> The nearest multiple of `step`.
#### Tan
>```csharp
>double Tan(double degrees)
>```
><b>Summary:</b> Returns the tangent of the specified angle.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;An angle, measured in degrees.<br />
#### TruncateToMaxPrecision
>```csharp
>double TruncateToMaxPrecision(double value, int decimalPrecision)
>```
><b>Summary:</b> Truncates to maximum precision.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimalPrecision`&nbsp;&nbsp;-&nbsp;&nbsp;The decimal precision.<br />

<br />

## NetworkInformationHelper
Provides utility methods for checking network connectivity and retrieving network information.

>```csharp
>public static class NetworkInformationHelper
>```

### Static Methods

#### GetPublicIpAddress
>```csharp
>IPAddress GetPublicIpAddress()
>```
><b>Summary:</b> Retrieves the public IP address of the current machine by querying an external service (api.ipify.org).
>
><b>Returns:</b> The public `System.Net.IPAddress` if retrieval succeeds; otherwise, <see langword="null" />.
#### GetPublicIpAddressAsync
>```csharp
>Task<IPAddress> GetPublicIpAddressAsync(CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously retrieves the public IP address of the current machine by querying an external service (api.ipify.org).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous operation.<br />
>
><b>Returns:</b> The public `System.Net.IPAddress` if retrieval succeeds; otherwise, <see langword="null" />.
#### HasConnection
>```csharp
>bool HasConnection()
>```
><b>Summary:</b> Determines whether there is network connectivity by pinging Google's DNS server (8.8.8.8).
>
><b>Returns:</b> <see langword="true" /> if a ping response is received; otherwise, <see langword="false" />.
#### HasConnection
>```csharp
>bool HasConnection(IPAddress ipAddress)
>```
><b>Summary:</b> Determines whether there is network connectivity to a specified IP address.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ipAddress`&nbsp;&nbsp;-&nbsp;&nbsp;The IP address to ping.<br />
>
><b>Returns:</b> <see langword="true" /> if a ping response is received; otherwise, <see langword="false" />.
#### HasConnectionAsync
>```csharp
>Task<bool> HasConnectionAsync(CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously determines whether there is network connectivity by pinging Google's DNS server (8.8.8.8).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous operation.<br />
>
><b>Returns:</b> <see langword="true" /> if a ping response is received; otherwise, <see langword="false" />.
#### HasConnectionAsync
>```csharp
>Task<bool> HasConnectionAsync(IPAddress ipAddress, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously determines whether there is network connectivity to a specified IP address.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ipAddress`&nbsp;&nbsp;-&nbsp;&nbsp;The IP address to ping.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous operation.<br />
>
><b>Returns:</b> <see langword="true" /> if a ping response is received; otherwise, <see langword="false" />.
#### HasHttpConnection
>```csharp
>bool HasHttpConnection()
>```
><b>Summary:</b> Determines whether there is HTTP connectivity by making a request to Google's website.
>
><b>Returns:</b> <see langword="true" /> if the HTTP request succeeds; otherwise, <see langword="false" />.
#### HasHttpConnection
>```csharp
>bool HasHttpConnection(Uri uri)
>```
><b>Summary:</b> Determines whether there is HTTP connectivity to a specified URI.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`uri`&nbsp;&nbsp;-&nbsp;&nbsp;The URI to request.<br />
>
><b>Returns:</b> <see langword="true" /> if the HTTP request succeeds; otherwise, <see langword="false" />.
#### HasHttpConnectionAsync
>```csharp
>Task<bool> HasHttpConnectionAsync(CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously determines whether there is HTTP connectivity by making a request to Google's website.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous operation.<br />
>
><b>Returns:</b> <see langword="true" /> if the HTTP request succeeds; otherwise, <see langword="false" />.
#### HasHttpConnectionAsync
>```csharp
>Task<bool> HasHttpConnectionAsync(Uri uri, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously determines whether there is HTTP connectivity to a specified URI.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`uri`&nbsp;&nbsp;-&nbsp;&nbsp;The URI to request.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous operation.<br />
>
><b>Returns:</b> <see langword="true" /> if the HTTP request succeeds; otherwise, <see langword="false" />.
#### HasTcpConnection
>```csharp
>bool HasTcpConnection(IPAddress ipAddress, int port)
>```
><b>Summary:</b> Determines whether a TCP connection can be established to the specified IP address and port.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ipAddress`&nbsp;&nbsp;-&nbsp;&nbsp;The IP address to connect to.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`port`&nbsp;&nbsp;-&nbsp;&nbsp;The port number to connect to.<br />
>
><b>Returns:</b> <see langword="true" /> if the TCP connection succeeds; otherwise, <see langword="false" />.
#### HasTcpConnectionAsync
>```csharp
>Task<bool> HasTcpConnectionAsync(IPAddress ipAddress, int port, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Asynchronously determines whether a TCP connection can be established to the specified IP address and port. A connection timeout of 5 seconds is applied; pass a pre-cancelled token to impose a shorter deadline.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`ipAddress`&nbsp;&nbsp;-&nbsp;&nbsp;The IP address to connect to.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`port`&nbsp;&nbsp;-&nbsp;&nbsp;The port number to connect to.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous operation.<br />
>
><b>Returns:</b> <see langword="true" /> if the TCP connection succeeds within the timeout; otherwise, <see langword="false" />.

<br />

## NumberHelper
Provides utility methods for parsing and validating numeric string values across different cultures.
><b>Remarks:</b> This helper supports parsing to int, decimal, double, and float types with optional culture-specific formatting.

>```csharp
>public static class NumberHelper
>```

### Static Methods

#### IsDecimal
>```csharp
>bool IsDecimal(string value)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a decimal.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a decimal; otherwise, <see langword="false" />.
#### IsDecimal
>```csharp
>bool IsDecimal(string value, bool useUiCulture)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a decimal using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a decimal; otherwise, <see langword="false" />.
#### IsDecimal
>```csharp
>bool IsDecimal(string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a decimal using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a decimal; otherwise, <see langword="false" />.
#### IsDouble
>```csharp
>bool IsDouble(string value)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a double.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a double; otherwise, <see langword="false" />.
#### IsDouble
>```csharp
>bool IsDouble(string value, bool useUiCulture)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a double using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a double; otherwise, <see langword="false" />.
#### IsDouble
>```csharp
>bool IsDouble(string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a double using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a double; otherwise, <see langword="false" />.
#### IsFloat
>```csharp
>bool IsFloat(string value)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a float.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a float; otherwise, <see langword="false" />.
#### IsFloat
>```csharp
>bool IsFloat(string value, bool useUiCulture)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a float using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a float; otherwise, <see langword="false" />.
#### IsFloat
>```csharp
>bool IsFloat(string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as a float using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a float; otherwise, <see langword="false" />.
#### IsInt
>```csharp
>bool IsInt(string value)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as an integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as an integer; otherwise, <see langword="false" />.
#### IsNumber
>```csharp
>bool IsNumber(string value)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as any numeric type (int, decimal, double, or float).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a number; otherwise, <see langword="false" />.
#### IsNumber
>```csharp
>bool IsNumber(string value, bool useUiCulture)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as any numeric type using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a number; otherwise, <see langword="false" />.
#### IsNumber
>```csharp
>bool IsNumber(string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Determines whether the specified string can be parsed as any numeric type using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to validate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>
><b>Returns:</b> <see langword="true" /> if the value can be parsed as a number; otherwise, <see langword="false" />.
#### ParseToDecimal
>```csharp
>decimal ParseToDecimal(string value)
>```
><b>Summary:</b> Parses the specified string to a decimal.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>
><b>Returns:</b> The parsed decimal value, or -1 if parsing fails.
#### ParseToDecimal
>```csharp
>decimal ParseToDecimal(string value, bool useUiCulture)
>```
><b>Summary:</b> Parses the specified string to a decimal using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>
><b>Returns:</b> The parsed decimal value, or -1 if parsing fails.
#### ParseToDecimal
>```csharp
>decimal ParseToDecimal(string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Parses the specified string to a decimal using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>
><b>Returns:</b> The parsed decimal value, or -1 if parsing fails.
#### ParseToDouble
>```csharp
>double ParseToDouble(string value)
>```
><b>Summary:</b> Parses the specified string to a double.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>
><b>Returns:</b> The parsed double value, or -1 if parsing fails.
#### ParseToDouble
>```csharp
>double ParseToDouble(string value, bool useUiCulture)
>```
><b>Summary:</b> Parses the specified string to a double using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>
><b>Returns:</b> The parsed double value, or -1 if parsing fails.
#### ParseToDouble
>```csharp
>double ParseToDouble(string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Parses the specified string to a double using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>
><b>Returns:</b> The parsed double value, or -1 if parsing fails.
#### ParseToFloat
>```csharp
>float ParseToFloat(string value)
>```
><b>Summary:</b> Parses the specified string to a float.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>
><b>Returns:</b> The parsed float value, or -1 if parsing fails.
#### ParseToFloat
>```csharp
>float ParseToFloat(string value, bool useUiCulture)
>```
><b>Summary:</b> Parses the specified string to a float using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>
><b>Returns:</b> The parsed float value, or -1 if parsing fails.
#### ParseToFloat
>```csharp
>float ParseToFloat(string value, CultureInfo cultureInfo)
>```
><b>Summary:</b> Parses the specified string to a float using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>
><b>Returns:</b> The parsed float value, or -1 if parsing fails.
#### ParseToInt
>```csharp
>int ParseToInt(string value)
>```
><b>Summary:</b> Parses the specified string to an integer.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>
><b>Returns:</b> The parsed integer value, or -1 if parsing fails.
#### TryParseToDecimal
>```csharp
>bool TryParseToDecimal(string value, out decimal result)
>```
><b>Summary:</b> Tries to parse the specified string to a decimal using CurrentCulture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed decimal value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToDecimal
>```csharp
>bool TryParseToDecimal(string value, bool useUiCulture, out decimal result)
>```
><b>Summary:</b> Tries to parse the specified string to a decimal using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed decimal value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToDecimal
>```csharp
>bool TryParseToDecimal(string value, CultureInfo cultureInfo, out decimal result)
>```
><b>Summary:</b> Tries to parse the specified string to a decimal using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed decimal value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToDouble
>```csharp
>bool TryParseToDouble(string value, out double result)
>```
><b>Summary:</b> Tries to parse the specified string to a double using CurrentCulture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed double value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToDouble
>```csharp
>bool TryParseToDouble(string value, bool useUiCulture, out double result)
>```
><b>Summary:</b> Tries to parse the specified string to a double using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed double value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToDouble
>```csharp
>bool TryParseToDouble(string value, CultureInfo cultureInfo, out double result)
>```
><b>Summary:</b> Tries to parse the specified string to a double using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed double value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToFloat
>```csharp
>bool TryParseToFloat(string value, out float result)
>```
><b>Summary:</b> Tries to parse the specified string to a float using CurrentCulture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed float value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToFloat
>```csharp
>bool TryParseToFloat(string value, bool useUiCulture, out float result)
>```
><b>Summary:</b> Tries to parse the specified string to a float using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`useUiCulture`&nbsp;&nbsp;-&nbsp;&nbsp;If , uses CurrentUICulture; otherwise, uses CurrentCulture.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed float value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToFloat
>```csharp
>bool TryParseToFloat(string value, CultureInfo cultureInfo, out float result)
>```
><b>Summary:</b> Tries to parse the specified string to a float using the specified culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cultureInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to use for parsing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed float value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.
#### TryParseToInt
>```csharp
>bool TryParseToInt(string value, out int result)
>```
><b>Summary:</b> Tries to parse the specified string to an integer using English culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The string to parse.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns, contains the parsed integer value if successful; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if parsing succeeded; otherwise, <see langword="false" />.

<br />

## PollResult&lt;T&gt;
The outcome of `Atc.Helpers.PollingHelper.PollUntilAsync``1(System.Func{System.Threading.CancellationToken,System.Threading.Tasks.Task{``0}},System.Func{``0,System.Boolean},System.TimeSpan,System.TimeSpan,System.IProgress{``0},System.Threading.CancellationToken)`.

>```csharp
>public class PollResult&lt;T&gt; : IEquatable<PollResult<T>>
>```

### Properties

#### Attempts
>```csharp
>Attempts
>```
><b>Summary:</b> How many times the value was fetched.
#### Elapsed
>```csharp
>Elapsed
>```
><b>Summary:</b> How long the polling took.
#### IsCompleted
>```csharp
>IsCompleted
>```
><b>Summary:</b> <see langword="true" /> if the last value was final; <see langword="false" /> if the timeout passed first.
#### IsTimedOut
>```csharp
>IsTimedOut
>```
><b>Summary:</b> Gets a value indicating whether the timeout passed before the value became final.
#### Value
>```csharp
>Value
>```
><b>Summary:</b> The last value fetched: the final value, or the latest one seen before the timeout.
### Methods

#### <Clone>$
>```csharp
>PollResult<T> <Clone>$()
>```
#### Deconstruct
>```csharp
>void Deconstruct(out bool IsCompleted, out T Value, out int Attempts, out TimeSpan Elapsed)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(PollResult<T> other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### ToString
>```csharp
>string ToString()
>```

<br />

## PollingHelper
Polls an operation until it reports a final state, for example a long-running job, an export or a device command that is started with one call and checked with another.

>```csharp
>public static class PollingHelper
>```

### Static Methods

#### PollUntilAsync
>```csharp
>Task<PollResult<T>> PollUntilAsync(Func<CancellationToken, Task<T>> fetch, Func<T, bool> isTerminal, TimeSpan interval, TimeSpan timeout, IProgress<T> progress = null, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Calls `fetch` until `isTerminal` accepts the value or `timeout` passes, waiting `interval` between calls.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fetch`&nbsp;&nbsp;-&nbsp;&nbsp;Fetches the current value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`isTerminal`&nbsp;&nbsp;-&nbsp;&nbsp;Returns  when the value is final, such as Succeeded or Failed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`interval`&nbsp;&nbsp;-&nbsp;&nbsp;How long to wait between calls; zero or more.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeout`&nbsp;&nbsp;-&nbsp;&nbsp;How long to poll in total, or  to poll until the value is final.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`progress`&nbsp;&nbsp;-&nbsp;&nbsp;Receives every fetched value, final or not; for example to show the progress of a job.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;The cancellation token.<br />
>
><b>Returns:</b> The last value and whether it was final; see `Atc.Helpers.PollResult`1`.
>
><b>Remarks:</b> The first call is made at once. When the timeout is near, the last wait is shortened so that one final call is made at the deadline. An exception from `fetch` ends the polling and is passed on; combine it with a retry policy if failed calls should be retried.
#### PollUntilAsync
>```csharp
>Task<PollResult<T>> PollUntilAsync(Func<CancellationToken, Task<T>> fetch, Func<T, bool> isTerminal, TimeSpan interval, TimeSpan timeout, TimeProvider timeProvider, IProgress<T> progress = null, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Calls `fetch` until `isTerminal` accepts the value or `timeout` passes, waiting `interval` between calls, measured with `timeProvider` so tests can control the clock.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fetch`&nbsp;&nbsp;-&nbsp;&nbsp;Fetches the current value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`isTerminal`&nbsp;&nbsp;-&nbsp;&nbsp;Returns  when the value is final, such as Succeeded or Failed.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`interval`&nbsp;&nbsp;-&nbsp;&nbsp;How long to wait between calls; zero or more.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeout`&nbsp;&nbsp;-&nbsp;&nbsp;How long to poll in total, or  to poll until the value is final.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeProvider`&nbsp;&nbsp;-&nbsp;&nbsp;The clock used for waiting and for measuring the timeout.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`progress`&nbsp;&nbsp;-&nbsp;&nbsp;Receives every fetched value, final or not.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;The cancellation token.<br />
>
><b>Returns:</b> The last value and whether it was final; see `Atc.Helpers.PollResult`1`.
>
><b>Remarks:</b> The first call is made at once. When the timeout is near, the last wait is shortened so that one final call is made at the deadline. An exception from `fetch` ends the polling and is passed on.

<br />

## ProcessExecutionResult
Represents the result of a process execution, including success status, output, and timeout information.

>```csharp
>public class ProcessExecutionResult : IEquatable<ProcessExecutionResult>
>```

### Properties

#### ExitCode
>```csharp
>ExitCode
>```
><b>Summary:</b> The process exit code, or -1 if the process was killed or did not start.
#### IsCancelled
>```csharp
>IsCancelled
>```
><b>Summary:</b> Whether the process was terminated due to cancellation.
#### IsSuccessful
>```csharp
>IsSuccessful
>```
><b>Summary:</b> Whether the process completed with exit code 0 and no stderr output.
#### IsTimedOut
>```csharp
>IsTimedOut
>```
><b>Summary:</b> Whether the process was terminated due to a timeout.
#### Output
>```csharp
>Output
>```
><b>Summary:</b> The combined stdout/stderr output, or a timeout/cancellation message.
#### StandardError
>```csharp
>StandardError
>```
><b>Summary:</b> Gets what the process wrote to standard error. Empty when the process did not start, timed out or was cancelled.
#### StandardOutput
>```csharp
>StandardOutput
>```
><b>Summary:</b> Gets what the process wrote to standard output, kept apart from standard error (for example to parse a tool's output while it writes warnings to standard error). Empty when the process did not start, timed out or was cancelled.
### Methods

#### <Clone>$
>```csharp
>ProcessExecutionResult <Clone>$()
>```
#### Deconstruct
>```csharp
>void Deconstruct(out bool IsSuccessful, out string Output, out int ExitCode, out bool IsTimedOut, out bool IsCancelled)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(ProcessExecutionResult other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### ToString
>```csharp
>string ToString()
>```

<br />

## ProcessHelper
Provides utility methods for executing external processes, managing process lifecycles, and handling process termination.
><b>Remarks:</b> Supports executing processes with timeouts, capturing output, running as administrator, and killing processes by ID or name.

>```csharp
>public static class ProcessHelper
>```

### Static Methods

#### Execute
>```csharp
>Task<ValueTuple<bool, string>> Execute(FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process with the specified file and arguments, with an optional timeout.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that returns a tuple containing success status and output/error messages.
#### Execute
>```csharp
>Task<ValueTuple<bool, string>> Execute(DirectoryInfo workingDirectory, FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process with the specified working directory, file, and arguments, with an optional timeout.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`workingDirectory`&nbsp;&nbsp;-&nbsp;&nbsp;The working directory for the process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that returns a tuple containing success status and output/error messages.
#### ExecuteAndIgnoreOutput
>```csharp
>Task<bool> ExecuteAndIgnoreOutput(FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process without capturing its output, returning only success status.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that returns <see langword="true" /> if the process executed successfully; otherwise, <see langword="false" />.
#### ExecuteAndIgnoreOutput
>```csharp
>Task<bool> ExecuteAndIgnoreOutput(DirectoryInfo workingDirectory, FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process with a working directory without capturing its output, returning only success status.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`workingDirectory`&nbsp;&nbsp;-&nbsp;&nbsp;The working directory for the process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that returns <see langword="true" /> if the process executed successfully; otherwise, <see langword="false" />.
#### ExecuteAsync
>```csharp
>Task<ProcessExecutionResult> ExecuteAsync(FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process with cooperative cancellation and returns a detailed result.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation cooperatively.<br />
>
><b>Returns:</b> A `Atc.Helpers.ProcessExecutionResult` with detailed execution information.
#### ExecuteAsync
>```csharp
>Task<ProcessExecutionResult> ExecuteAsync(DirectoryInfo workingDirectory, FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process with a working directory, cooperative cancellation, and a detailed result.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`workingDirectory`&nbsp;&nbsp;-&nbsp;&nbsp;The working directory for the process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation cooperatively.<br />
>
><b>Returns:</b> A `Atc.Helpers.ProcessExecutionResult` with detailed execution information.
#### ExecuteAsync
>```csharp
>Task<ProcessExecutionResult> ExecuteAsync(ProcessStartInfo startInfo, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process described by a caller-supplied `System.Diagnostics.ProcessStartInfo` with cooperative cancellation and a detailed result. Use this overload when you need full control over the start configuration (for example custom environment variables, encoding, or stdin/stdout/stderr redirection beyond the defaults of the other overloads).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startInfo`&nbsp;&nbsp;-&nbsp;&nbsp;
            The fully configured start information. Must have 
            set. The method will force  to
            ,  and
             to , because
            it captures output into the returned .
            <br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation cooperatively.<br />
>
><b>Returns:</b> A `Atc.Helpers.ProcessExecutionResult` with detailed execution information.
#### ExecuteAsync
>```csharp
>Task<ProcessExecutionResult> ExecuteAsync(ProcessStartInfo startInfo, TimeSpan timeout, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process described by a caller-supplied `System.Diagnostics.ProcessStartInfo` so that it cannot hold the caller up: standard input is closed right after the start (a tool that asks a question reads end-of-input instead of waiting for an answer), both output streams are read while it runs, and after `timeout` the process and the processes it started are stopped.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The start information. Must have  set.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeout`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time to wait for the process to complete.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation cooperatively.<br />
>
><b>Returns:</b> A `Atc.Helpers.ProcessExecutionResult` with detailed execution information.
>
><b>Remarks:</b> The method forces `System.Diagnostics.ProcessStartInfo.UseShellExecute` to <see langword="false" /> and `System.Diagnostics.ProcessStartInfo.RedirectStandardInput`, `System.Diagnostics.ProcessStartInfo.RedirectStandardOutput` and `System.Diagnostics.ProcessStartInfo.RedirectStandardError` to <see langword="true" />. Standard output and standard error are also returned apart in `Atc.Helpers.ProcessExecutionResult.StandardOutput` and `Atc.Helpers.ProcessExecutionResult.StandardError`. Use `Atc.Helpers.ProcessHelper.FindExecutableInPath(System.String)` to turn a bare tool name such as `git` into a full path first.
#### ExecutePrompt
>```csharp
>Task<ValueTuple<bool, string>> ExecutePrompt(DirectoryInfo workingDirectory, FileInfo fileInfo, string arguments, string[] inputLines, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process that requires interactive input, sending the specified input lines to standard input.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`workingDirectory`&nbsp;&nbsp;-&nbsp;&nbsp;The working directory for the process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`inputLines`&nbsp;&nbsp;-&nbsp;&nbsp;The lines of input to send to the process's standard input stream.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that returns a tuple containing success status and output/error messages.
#### ExecuteWithSeparateOutput
>```csharp
>Task<ValueTuple<bool, string, string>> ExecuteWithSeparateOutput(FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process with the specified file and arguments, returning standard output and standard error separately.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that returns a tuple containing success status, standard output, and standard error streams separately.
#### ExecuteWithSeparateOutput
>```csharp
>Task<ValueTuple<bool, string, string>> ExecuteWithSeparateOutput(DirectoryInfo workingDirectory, FileInfo fileInfo, string arguments, bool runAsAdministrator = False, ushort timeoutInSec = 30, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes a process with the specified working directory, file, and arguments, returning standard output and standard error separately.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`workingDirectory`&nbsp;&nbsp;-&nbsp;&nbsp;The working directory for the process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , attempts to run the process with elevated privileges.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to complete. Default is 30 seconds.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the operation.<br />
>
><b>Returns:</b> A task that returns a tuple containing success status, standard output, and standard error streams separately.
#### FindExecutableInPath
>```csharp
>FileInfo FindExecutableInPath(string executableName)
>```
><b>Summary:</b> Finds an executable by name in the directories of the `PATH` environment variable, as a shell would (on Windows also trying the extensions in `PATHEXT`, e.g. `git` finds `git.exe`).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`executableName`&nbsp;&nbsp;-&nbsp;&nbsp;The executable's name (e.g. git), or a rooted path.<br />
>
><b>Returns:</b> The executable file; for a rooted path the file itself when it exists. <see langword="null" /> when it is not found.
#### GetRunningProcesses
>```csharp
>IReadOnlyList<Process> GetRunningProcesses(FileInfo fileInfo)
>```
><b>Summary:</b> Gets the running processes that were started from the given executable file.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file.<br />
>
><b>Returns:</b> The matching processes; empty when none is running.
>
><b>Remarks:</b> Processes are matched by name first, then by the full path of their main module. Processes whose path cannot be read, for example ones owned by another user, are left out. The caller owns the returned processes and should dispose them.
#### IsRunning
>```csharp
>bool IsRunning(FileInfo fileInfo)
>```
><b>Summary:</b> Determines whether a process started from the given executable file is running.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file.<br />
>
><b>Returns:</b> <see langword="true" /> if at least one such process is running; otherwise, <see langword="false" />.
#### KillById
>```csharp
>ValueTuple<bool, string> KillById(int processId, int timeoutInSec = 30)
>```
><b>Summary:</b> Terminates a process by its process ID.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`processId`&nbsp;&nbsp;-&nbsp;&nbsp;The process ID of the process to terminate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to terminate. Default is 30 seconds.<br />
>
><b>Returns:</b> A tuple containing success status and a descriptive message.
#### KillByName
>```csharp
>ValueTuple<bool, string> KillByName(string processName, bool allowMultiKill = True, int timeoutInSec = 30)
>```
><b>Summary:</b> Terminates processes by their process name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`processName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the process(es) to terminate (without .exe extension).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`allowMultiKill`&nbsp;&nbsp;-&nbsp;&nbsp;If , allows terminating multiple processes with the same name; otherwise, fails if more than one match is found.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for each process to terminate. Default is 30 seconds.<br />
>
><b>Returns:</b> A tuple containing success status and a descriptive message.
#### KillEntryCaller
>```csharp
>ValueTuple<bool, string> KillEntryCaller(int timeoutInSec = 30)
>```
><b>Summary:</b> Terminates the entry assembly's process (the current application).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeoutInSec`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum time in seconds to wait for the process to terminate. Default is 30 seconds.<br />
>
><b>Returns:</b> A tuple containing success status and a descriptive message.
#### StartProcess
>```csharp
>Process StartProcess(FileInfo fileInfo, string arguments = , bool runAsAdministrator = False)
>```
><b>Summary:</b> Starts a process without waiting for it to complete. Supports UAC elevation via the "runas" verb when `runAsAdministrator` is <see langword="true" />.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , launches the process with elevated privileges (triggers a UAC prompt on Windows).<br />
>
><b>Returns:</b> The started `System.Diagnostics.Process`, or <see langword="null" /> if the process could not be started.
>
><b>Remarks:</b> Unlike `Atc.Helpers.ProcessHelper.Execute(System.IO.FileInfo,System.String,System.Boolean,System.UInt16,System.Threading.CancellationToken)` and `Atc.Helpers.ProcessHelper.ExecuteAsync(System.IO.FileInfo,System.String,System.Boolean,System.UInt16,System.Threading.CancellationToken)`, this method uses `UseShellExecute = true` and does not capture standard output or error. This is suitable for launching GUI applications or detached processes.
#### StartProcess
>```csharp
>Process StartProcess(DirectoryInfo workingDirectory, FileInfo fileInfo, string arguments = , bool runAsAdministrator = False)
>```
><b>Summary:</b> Starts a process with the specified working directory without waiting for it to complete. Supports UAC elevation via the "runas" verb when `runAsAdministrator` is <see langword="true" />.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`workingDirectory`&nbsp;&nbsp;-&nbsp;&nbsp;The working directory for the process.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fileInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The executable file to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`arguments`&nbsp;&nbsp;-&nbsp;&nbsp;The command-line arguments to pass to the executable.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`runAsAdministrator`&nbsp;&nbsp;-&nbsp;&nbsp;If , launches the process with elevated privileges (triggers a UAC prompt on Windows).<br />
>
><b>Returns:</b> The started `System.Diagnostics.Process`, or <see langword="null" /> if the process could not be started.
>
><b>Remarks:</b> Unlike `Atc.Helpers.ProcessHelper.Execute(System.IO.DirectoryInfo,System.IO.FileInfo,System.String,System.Boolean,System.UInt16,System.Threading.CancellationToken)` and `Atc.Helpers.ProcessHelper.ExecuteAsync(System.IO.DirectoryInfo,System.IO.FileInfo,System.String,System.Boolean,System.UInt16,System.Threading.CancellationToken)`, this method uses `UseShellExecute = true` and does not capture standard output or error. This is suitable for launching GUI applications or detached processes.

<br />

## ReflectionHelper
ReflectionHelper.

>```csharp
>public static class ReflectionHelper
>```

### Static Methods

#### GetPrivateField
>```csharp
>T GetPrivateField(object target, string fieldName)
>```
><b>Summary:</b> Gets the value of a private field from the specified target object.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`target`&nbsp;&nbsp;-&nbsp;&nbsp;The target object containing the private field.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fieldName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the private field to retrieve.<br />
>
><b>Returns:</b> The value of the private field, cast to the specified type.
#### SetPrivateField
>```csharp
>void SetPrivateField(object target, string fieldName, object value)
>```
><b>Summary:</b> Sets the value of a private field on the specified target object.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`target`&nbsp;&nbsp;-&nbsp;&nbsp;The target object containing the private field.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fieldName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the private field to set.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value to set on the private field.<br />

<br />

## RegionInfoHelper
RegionInfoHelper.

>```csharp
>public static class RegionInfoHelper
>```

### Static Methods

#### GetAllRegionInfos
>```csharp
>List<RegionInfo> GetAllRegionInfos()
>```
><b>Summary:</b> Gets all region infos.
#### GetAllRegionInfosAsLcids
>```csharp
>List<int> GetAllRegionInfosAsLcids()
>```
><b>Summary:</b> Gets all region infos as lcids.
#### GetCultureInfoByIsoAlpha3
>```csharp
>CultureInfo GetCultureInfoByIsoAlpha3(string isoAlpha3Code)
>```
><b>Summary:</b> Gets the culture information by iso alpha3.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`isoAlpha3Code`&nbsp;&nbsp;-&nbsp;&nbsp;The iso alpha3 code.<br />
#### GetLcidFromRegionInfo
>```csharp
>int GetLcidFromRegionInfo(RegionInfo regionInfo)
>```
><b>Summary:</b> Gets the lcid from region information.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`regionInfo`&nbsp;&nbsp;-&nbsp;&nbsp;The region information.<br />
#### GetRegionInfoByIsoAlpha3
>```csharp
>RegionInfo GetRegionInfoByIsoAlpha3(string isoAlpha3Code)
>```
><b>Summary:</b> Gets the region information by iso alpha3.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`isoAlpha3Code`&nbsp;&nbsp;-&nbsp;&nbsp;The iso alpha3 code.<br />
#### GetRegionInfoByLcid
>```csharp
>RegionInfo GetRegionInfoByLcid(int lcid)
>```
><b>Summary:</b> Gets the region information by lcid.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`lcid`&nbsp;&nbsp;-&nbsp;&nbsp;The lcid.<br />

<br />

## RetryDelaySchedule
Says how long to wait before each retry of a failed operation, for example a message that could not be delivered.
><b>Remarks:</b> Attempts are counted from 1: `Atc.Helpers.RetryDelaySchedule.GetDelay(System.Int32)` with 1 gives the wait after the first failure. Past the end of the list the last delay is used again, and every delay is capped by `Atc.Helpers.RetryDelaySchedule.MaxDelay`.
<b>Code example:</b>
>```csharp
> var schedule = new RetryDelaySchedule([TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(10)]);
> schedule.GetDelay(1); // 10 seconds
> schedule.GetDelay(5); // 10 minutes
>
> var exponential = RetryDelaySchedule.Exponential(TimeSpan.FromSeconds(1), count: 10, maxDelay: TimeSpan.FromMinutes(1));
>```

>```csharp
>public class RetryDelaySchedule
>```

### Static Methods

#### Exponential
>```csharp
>RetryDelaySchedule Exponential(TimeSpan initialDelay, int count, double factor = 2, TimeSpan? maxDelay = null)
>```
><b>Summary:</b> Creates a schedule whose delays grow by `factor` each time: `initialDelay`, `initialDelay` x factor, x factor², and so on.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`initialDelay`&nbsp;&nbsp;-&nbsp;&nbsp;The wait after the first failure.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`count`&nbsp;&nbsp;-&nbsp;&nbsp;How many different delays to make; later attempts reuse the last one.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`factor`&nbsp;&nbsp;-&nbsp;&nbsp;How much each delay grows; 2 doubles it.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxDelay`&nbsp;&nbsp;-&nbsp;&nbsp;The longest wait; no cap when .<br />
>
><b>Returns:</b> The schedule.
### Properties

#### Delays
>```csharp
>Delays
>```
><b>Summary:</b> Gets the wait before each retry, in order.
#### MaxDelay
>```csharp
>MaxDelay
>```
><b>Summary:</b> Gets the longest wait, or <see langword="null" /> when there is no cap.
### Methods

#### GetDelay
>```csharp
>TimeSpan GetDelay(int attempt)
>```
><b>Summary:</b> Gets the wait after the given failed attempt.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`attempt`&nbsp;&nbsp;-&nbsp;&nbsp;How many attempts have failed so far, from 1.<br />
>
><b>Returns:</b> The wait before the next attempt.
#### GetNextAttemptAt
>```csharp
>DateTimeOffset GetNextAttemptAt(int attempt, DateTimeOffset failedAt)
>```
><b>Summary:</b> Gets when to make the next attempt, counted from when the given attempt failed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`attempt`&nbsp;&nbsp;-&nbsp;&nbsp;How many attempts have failed so far, from 1.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`failedAt`&nbsp;&nbsp;-&nbsp;&nbsp;When the last attempt failed.<br />
>
><b>Returns:</b> When to try again.
#### GetNextAttemptAt
>```csharp
>DateTimeOffset GetNextAttemptAt(int attempt, TimeProvider timeProvider)
>```
><b>Summary:</b> Gets when to make the next attempt, counted from now on the given clock.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`attempt`&nbsp;&nbsp;-&nbsp;&nbsp;How many attempts have failed so far, from 1.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeProvider`&nbsp;&nbsp;-&nbsp;&nbsp;The clock; a fake clock in tests.<br />
>
><b>Returns:</b> When to try again.

<br />

## SearchFilter
A single-value search filter, normalized and classified by `Atc.Helpers.SearchQueryHelper.ParseFilter(System.String,System.IFormatProvider,System.Char)`.

>```csharp
>public class SearchFilter : IEquatable<SearchFilter>
>```

### Properties

#### Identifier
>```csharp
>Identifier
>```
><b>Summary:</b> The GUID when `Type` is `Atc.SearchFilterType.Identifier`; otherwise, <see langword="null" />.
#### Number
>```csharp
>Number
>```
><b>Summary:</b> The number when `Type` is `Atc.SearchFilterType.Number`; otherwise, <see langword="null" />.
#### Text
>```csharp
>Text
>```
><b>Summary:</b> The normalized filter text; <see langword="null" /> when `Type` is `Atc.SearchFilterType.None`.
#### Type
>```csharp
>Type
>```
><b>Summary:</b> What the filter holds.
### Methods

#### <Clone>$
>```csharp
>SearchFilter <Clone>$()
>```
#### Deconstruct
>```csharp
>void Deconstruct(out SearchFilterType Type, out string Text, out Guid? Identifier, out decimal? Number)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(SearchFilter other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### ToString
>```csharp
>string ToString()
>```

<br />

## SearchQueryHelper
Splits a free-text search, as a user types it into a search box, into terms that a list or a database query can match against.
><b>Remarks:</b> The rules:<br><list type="bullet"> <item> <description>The search is trimmed; a blank search has no terms.</description> </item> <item> <description>Outside quotes, the text splits into words on white space and `Atc.Helpers.SearchQueryOptions.WordSeparators`.</description> </item> <item> <description>Text in double quotes is one phrase; an unclosed quote runs to the end, so a half-typed phrase still works. Inside a phrase, white space and `Atc.Helpers.SearchQueryOptions.PhraseSeparators` fold into single spaces.</description> </item> <item> <description>A full GUID, quoted or not, is a `Atc.SearchTermType.Identifier` term (unless `Atc.Helpers.SearchQueryOptions.DetectGuids` is off); part of a GUID is an ordinary word.</description> </item> </list> The helper only parses; how terms match is up to the caller. A common choice is that every term must match: a word anywhere in a text, a phrase as whole words of one text, and a GUID as an exact identifier.

>```csharp
>public static class SearchQueryHelper
>```

### Static Methods

#### NormalizeFilter
>```csharp
>string NormalizeFilter(string filter, char wildcard = *)
>```
><b>Summary:</b> Cleans up a single-value search filter: trims it, drops the wildcard characters users often type at either end (`*pump*` becomes `pump`), and folds runs of white space into single spaces.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`filter`&nbsp;&nbsp;-&nbsp;&nbsp;The filter as typed; may be .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`wildcard`&nbsp;&nbsp;-&nbsp;&nbsp;The wildcard character to drop at either end.<br />
>
><b>Returns:</b> The cleaned filter, or <see langword="null" /> when nothing is left.
#### Parse
>```csharp
>IReadOnlyList<SearchTerm> Parse(string search, SearchQueryOptions options = null)
>```
><b>Summary:</b> Parses a free-text search into its terms, in the order they were typed.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`search`&nbsp;&nbsp;-&nbsp;&nbsp;The search as typed; may be .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`options`&nbsp;&nbsp;-&nbsp;&nbsp;How to split the search;  uses the defaults.<br />
>
><b>Returns:</b> The terms; an empty list when `search` is <see langword="null" /> or blank.
>
><b>Code example:</b>
>```csharp
>SearchQueryHelper.Parse("\"Main Street 8\" Springfield");
>// [ Phrase "Main Street 8", Word "Springfield" ]
>```
#### ParseFilter
>```csharp
>SearchFilter ParseFilter(string filter, IFormatProvider formatProvider, char wildcard = *)
>```
><b>Summary:</b> Normalizes a single-value search filter (see `Atc.Helpers.SearchQueryHelper.NormalizeFilter(System.String,System.Char)`) and finds what it holds: nothing, an identifier (GUID), a number or other text, so a query can match it against the right columns.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`filter`&nbsp;&nbsp;-&nbsp;&nbsp;The filter as typed; may be .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`formatProvider`&nbsp;&nbsp;-&nbsp;&nbsp;
            How numbers are written: the user's culture for a filter typed in a user interface, so 1,5 reads as one
            and a half in Danish, or  for a filter from an API.
            <br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`wildcard`&nbsp;&nbsp;-&nbsp;&nbsp;The wildcard character to drop at either end.<br />
>
><b>Returns:</b> The classified filter.

<br />

## SearchQueryOptions
Options for how `Atc.Helpers.SearchQueryHelper.Parse(System.String,Atc.Helpers.SearchQueryOptions)` splits a free-text search into terms.

>```csharp
>public class SearchQueryOptions
>```

### Properties

#### DetectGuids
>```csharp
>DetectGuids
>```
><b>Summary:</b> Gets or sets a value indicating whether a full GUID (quoted or not) becomes a `Atc.SearchTermType.Identifier` term. Defaults to <see langword="true" />; when <see langword="false" />, a GUID is an ordinary word or phrase.
#### PhraseSeparators
>```csharp
>PhraseSeparators
>```
><b>Summary:</b> Gets or sets the characters treated as word breaks inside a quoted phrase, besides white space. They become single spaces, so "Main Street 8, 7900" and "main street 8 7900" are the same phrase. A consumer that matches phrases elsewhere (e.g. in a database query) should normalize the searched text with the same characters.
#### WordSeparators
>```csharp
>WordSeparators
>```
><b>Summary:</b> Gets or sets the characters that separate words outside quotes, besides white space. Defaults to a comma, so "Main Street,8" is three words.

<br />

## SearchTerm
Represents one term of a free-text search, as parsed by `Atc.Helpers.SearchQueryHelper.Parse(System.String,Atc.Helpers.SearchQueryOptions)`.

>```csharp
>public class SearchTerm : IEquatable<SearchTerm>
>```

### Properties

#### Type
>```csharp
>Type
>```
><b>Summary:</b> The kind of term: a word, a quoted phrase or a full GUID.
#### Value
>```csharp
>Value
>```
><b>Summary:</b> The word as typed; the phrase with its separators folded into single spaces; or the GUID in lower-case "D" format (e.g. "5b1eba26-8b25-f111-8341-7c1e52fbbe51").
### Methods

#### <Clone>$
>```csharp
>SearchTerm <Clone>$()
>```
#### Deconstruct
>```csharp
>void Deconstruct(out SearchTermType Type, out string Value)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(SearchTerm other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### ToString
>```csharp
>string ToString()
>```

<br />

## SelfSignedCertificateOptions
What to put in a self-signed certificate made by `Atc.Helpers.X509CertificateHelper.CreateSelfSigned(Atc.Helpers.SelfSignedCertificateOptions,System.TimeProvider)`.
><b>Remarks:</b> The defaults make a one-year TLS certificate with a 2048-bit RSA key, usable for both server and client authentication.

>```csharp
>public class SelfSignedCertificateOptions
>```

### Static Fields

#### ClientAuthenticationOid
>```csharp
>string ClientAuthenticationOid
>```
><b>Summary:</b> The object identifier of the client authentication extended key usage (TLS client).
#### ServerAuthenticationOid
>```csharp
>string ServerAuthenticationOid
>```
><b>Summary:</b> The object identifier of the server authentication extended key usage (TLS server).
### Properties

#### DnsNames
>```csharp
>DnsNames
>```
><b>Summary:</b> Gets the DNS names to put in the subject alternative name extension, such as `localhost`.
#### EnhancedKeyUsageOids
>```csharp
>EnhancedKeyUsageOids
>```
><b>Summary:</b> Gets the object identifiers of the extended key usages; server and client authentication by default. Clear the list to leave the extension out.
#### HashAlgorithm
>```csharp
>HashAlgorithm
>```
><b>Summary:</b> Gets or sets the hash algorithm of the signature; SHA-256 by default.
#### IPAddresses
>```csharp
>IPAddresses
>```
><b>Summary:</b> Gets the IP addresses to put in the subject alternative name extension.
#### IsCertificateAuthority
>```csharp
>IsCertificateAuthority
>```
><b>Summary:</b> Gets or sets a value indicating whether the certificate is a certificate authority that may sign others.
#### KeySize
>```csharp
>KeySize
>```
><b>Summary:</b> Gets or sets the key size in bits: 2048 or more for RSA (2048 by default); 256, 384 or 521 for ECDSA.
#### KeyType
>```csharp
>KeyType
>```
><b>Summary:</b> Gets or sets the kind of key pair; `Atc.CertificateKeyType.Rsa` by default.
#### KeyUsages
>```csharp
>KeyUsages
>```
><b>Summary:</b> Gets or sets what the key may be used for; digital signatures and key encipherment by default.
>
><b>Remarks:</b> For an ECDSA key, key encipherment and data encipherment are left out of the certificate, because an EC key cannot encrypt and RFC 5480 does not allow them.
#### NotBefore
>```csharp
>NotBefore
>```
><b>Summary:</b> Gets or sets when the certificate becomes valid; five minutes before it is made when <see langword="null" />, to allow for clock differences.
#### SubjectName
>```csharp
>SubjectName
>```
><b>Summary:</b> Gets the distinguished name of the subject, such as `CN=my-service`.
#### Validity
>```csharp
>Validity
>```
><b>Summary:</b> Gets or sets how long the certificate is valid, counted from `Atc.Helpers.SelfSignedCertificateOptions.NotBefore`; one year by default.

<br />

## SimpleTypeHelper
PrimitiveTypeHelper.

>```csharp
>public static class SimpleTypeHelper
>```

### Static Fields

#### BeautifySimpleTypeArrayLookup
>```csharp
>Dictionary<Type, string> BeautifySimpleTypeArrayLookup
>```
><b>Summary:</b> The beautify simple type array lookup.
#### BeautifySimpleTypeLookup
>```csharp
>Dictionary<Type, string> BeautifySimpleTypeLookup
>```
><b>Summary:</b> The beautify simple type lookup.
#### PrimitiveTypes
>```csharp
>Type[] PrimitiveTypes
>```
><b>Summary:</b> The primitive types.
#### SimpleTypes
>```csharp
>Type[] SimpleTypes
>```
><b>Summary:</b> The simple types.
### Static Methods

#### GetBeautifyArrayTypeName
>```csharp
>string GetBeautifyArrayTypeName(Type type)
>```
><b>Summary:</b> Gets the name of the beautify array type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetBeautifyTypeName
>```csharp
>string GetBeautifyTypeName(Type type)
>```
><b>Summary:</b> Gets the name of the beautify type.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### GetBeautifyTypeNameByRef
>```csharp
>string GetBeautifyTypeNameByRef(Type type)
>```
><b>Summary:</b> Gets the beautify type name by reference.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`type`&nbsp;&nbsp;-&nbsp;&nbsp;The type.<br />
#### IsSimpleType
>```csharp
>bool IsSimpleType(string value, StringComparison comparison = Ordinal)
>```
><b>Summary:</b> Determines whether the value is nameof a type that is simple / build-in.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`comparison`&nbsp;&nbsp;-&nbsp;&nbsp;The string comparison - default is 'Ordinal'.<br />

<br />

## StackTraceHelper
Provides utility methods for working with stack traces.

>```csharp
>public static class StackTraceHelper
>```

### Static Methods

#### ContainsConstructor
>```csharp
>bool ContainsConstructor()
>```
><b>Summary:</b> Checks if the current stack trace contains a constructor call.
>
><b>Returns:</b> True if a constructor call is found; otherwise, false.
#### ContainsConstructor
>```csharp
>bool ContainsConstructor(int drillDownFrameMax)
>```
><b>Summary:</b> Checks if the current stack trace contains a constructor call.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`drillDownFrameMax`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum number of frames to inspect.<br />
>
><b>Returns:</b> True if a constructor call is found within the specified frames; otherwise, false.
#### ContainsPropertyGetterName
>```csharp
>bool ContainsPropertyGetterName(string propertyName)
>```
><b>Summary:</b> Checks if the current stack trace contains a property getter call for a specified property name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`propertyName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the property to check.<br />
>
><b>Returns:</b> True if a getter call is found for the specified property; otherwise, false.
#### ContainsPropertyGetterName
>```csharp
>bool ContainsPropertyGetterName(string propertyName, int drillDownFrameMax)
>```
><b>Summary:</b> Checks if the current stack trace contains a property getter call for a specified property name within a specified number of frames.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`propertyName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the property to check.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`drillDownFrameMax`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum number of frames to inspect.<br />
>
><b>Returns:</b> True if a getter call is found for the specified property within the specified frames; otherwise, false.
#### ContainsPropertyName
>```csharp
>bool ContainsPropertyName(string propertyName)
>```
><b>Summary:</b> Checks if the current stack trace contains a property call for a specified property name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`propertyName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the property to check.<br />
>
><b>Returns:</b> True if a call is found for the specified property; otherwise, false.
#### ContainsPropertyName
>```csharp
>bool ContainsPropertyName(string propertyName, int drillDownFrameMax)
>```
><b>Summary:</b> Checks if the current stack trace contains a property call for a specified property name within a specified number of frames.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`propertyName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the property to check.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`drillDownFrameMax`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum number of frames to inspect.<br />
>
><b>Returns:</b> True if a call is found for the specified property within the specified frames; otherwise, false.
#### ContainsPropertySetterName
>```csharp
>bool ContainsPropertySetterName(string propertyName)
>```
><b>Summary:</b> Checks if the current stack trace contains a property setter call for a specified property name.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`propertyName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the property to check.<br />
>
><b>Returns:</b> True if a setter call is found for the specified property; otherwise, false.
#### ContainsPropertySetterName
>```csharp
>bool ContainsPropertySetterName(string propertyName, int drillDownFrameMax)
>```
><b>Summary:</b> Checks if the current stack trace contains a property setter call for a specified property name within a specified number of frames.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`propertyName`&nbsp;&nbsp;-&nbsp;&nbsp;The name of the property to check.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`drillDownFrameMax`&nbsp;&nbsp;-&nbsp;&nbsp;The maximum number of frames to inspect.<br />
>
><b>Returns:</b> True if a setter call is found for the specified property within the specified frames; otherwise, false.

<br />

## TaskHelper
TaskHelper.

>```csharp
>public static class TaskHelper
>```

### Static Methods

#### Execute
>```csharp
>Task<TResult> Execute(Func<CancellationToken, Task<TResult>> taskToRun, TimeSpan timeout, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Executes the specified task with a timeout.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`taskToRun`&nbsp;&nbsp;-&nbsp;&nbsp;The task to run.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeout`&nbsp;&nbsp;-&nbsp;&nbsp;The timeout.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;The cancellation token.<br />
#### FireAndForget
>```csharp
>void FireAndForget(Action action)
>```
><b>Summary:</b> Executes the provided action on a background thread, ignoring its completion status. This method is intended for fire-and-forget scenarios where the action is non-critical and does not need to be awaited or monitored.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`action`&nbsp;&nbsp;-&nbsp;&nbsp;The action to execute asynchronously.<br />
#### FireAndForget
>```csharp
>void FireAndForget(Task task)
>```
><b>Summary:</b> Initiates the execution of a provided task and intentionally ignores its result or completion status. This is a fire-and-forget utility method, used when the outcome of the task is not needed or is handled elsewhere. It's primarily used for tasks where the result is not critical and does not need to be awaited or monitored.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`task`&nbsp;&nbsp;-&nbsp;&nbsp;The task to execute and forget.<br />
#### RunSync
>```csharp
>void RunSync(Func<Task> func)
>```
><b>Summary:</b> Runs a Task function synchronous.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`func`&nbsp;&nbsp;-&nbsp;&nbsp;The Task function.<br />
#### RunSync
>```csharp
>TResult RunSync(Func<Task<TResult>> func)
>```
><b>Summary:</b> Runs a Task function synchronous.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`func`&nbsp;&nbsp;-&nbsp;&nbsp;The Task function.<br />
#### WhenAll
>```csharp
>Task WhenAll(IEnumerable<Task> tasks)
>```
><b>Summary:</b> This method wraps the built-in Task.WhenAll method, but correctly await`s tasks and gets an AggregateException back.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tasks`&nbsp;&nbsp;-&nbsp;&nbsp;The tasks.<br />
>
><b>Remarks:</b> This method gives us an AggregateException and not only the first exception occurrence, in case of an exception thrown from one of the tasks.
#### WhenAll
>```csharp
>Task<IEnumerable<T>> WhenAll(IEnumerable<Task<T>> tasks)
>```
><b>Summary:</b> This method wraps the built-in Task.WhenAll method, but correctly await`s tasks and gets an AggregateException back.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tasks`&nbsp;&nbsp;-&nbsp;&nbsp;The tasks.<br />
>
><b>Remarks:</b> This method gives us an AggregateException and not only the first exception occurrence, in case of an exception thrown from one of the tasks.
#### WhenAll
>```csharp
>Task<IEnumerable<T>> WhenAll(Task`1[] tasks)
>```
><b>Summary:</b> This method wraps the built-in Task.WhenAll method, but correctly await`s tasks and gets an AggregateException back.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tasks`&nbsp;&nbsp;-&nbsp;&nbsp;The tasks.<br />
>
><b>Remarks:</b> This method gives us an AggregateException and not only the first exception occurrence, in case of an exception thrown from one of the tasks.

<br />

## ThreadHelper
ThreadHelper.

>```csharp
>public static class ThreadHelper
>```

### Static Properties

#### ProcessorCount
>```csharp
>ProcessorCount
>```
><b>Summary:</b> Gets the processor count.
### Static Methods

#### GetParallelOptions
>```csharp
>ParallelOptions GetParallelOptions(int exemptProcessorCount = 2)
>```
><b>Summary:</b> Gets the parallel options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exemptProcessorCount`&nbsp;&nbsp;-&nbsp;&nbsp;The exempt processor count.<br />

<br />

## TimeBucketHelper
Helps turn time-series data into evenly spaced buckets, for example for a chart or a histogram.

>```csharp
>public static class TimeBucketHelper
>```

### Static Methods

#### Fill
>```csharp
>IReadOnlyList<T> Fill(IEnumerable<T> items, Func<T, DateTimeOffset> timeSelector, DateTimeOffset start, DateTimeOffset end, TimeSpan bucketSize, Func<DateTimeOffset, T> createEmpty)
>```
><b>Summary:</b> Turns a sparse, bucketed time series (for example the result of a query that groups by time) into a complete series: one item for every bucket from `start` up to `end`, with an empty item where the series has no data.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`items`&nbsp;&nbsp;-&nbsp;&nbsp;The items of the series, in any order.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeSelector`&nbsp;&nbsp;-&nbsp;&nbsp;Returns the time of an item.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`start`&nbsp;&nbsp;-&nbsp;&nbsp;The start of the range (inclusive).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`end`&nbsp;&nbsp;-&nbsp;&nbsp;The end of the range (exclusive).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`bucketSize`&nbsp;&nbsp;-&nbsp;&nbsp;The length of each bucket.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`createEmpty`&nbsp;&nbsp;-&nbsp;&nbsp;Creates the item for a bucket without data, given the bucket's start.<br />
>
><b>Returns:</b> One item per bucket, in time order; empty when `end` is not after `start`.
>
><b>Remarks:</b> The first bucket starts at `start` rounded down to a whole bucket (see `System.DateTimeOffsetExtensions.FloorTo(System.DateTimeOffset,System.TimeSpan)`), and buckets follow every `bucketSize` while they start before `end`.<br>An item belongs to the bucket its time falls in. Items before the first bucket or from `end` on are left out.
#### GetBucketSize
>```csharp
>TimeSpan GetBucketSize(TimeSpan window, int maxBuckets = 200)
>```
><b>Summary:</b> Picks a round bucket size (such as 5 minutes, 1 hour or 1 day) that splits a time window into at most `maxBuckets` buckets.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`window`&nbsp;&nbsp;-&nbsp;&nbsp;The length of the time window.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxBuckets`&nbsp;&nbsp;-&nbsp;&nbsp;The most buckets the window may be split into.<br />
>
><b>Returns:</b> The smallest round bucket size that gives at most `maxBuckets` buckets.
>
><b>Remarks:</b> The sizes tried, smallest first, are 1, 5, 10, 15 and 30 seconds; 1, 5, 10, 15 and 30 minutes; 1, 2, 3, 6 and 12 hours; 1 day and 1 week. A window too long for one week per bucket gets a whole number of weeks.

<br />

## UniqueNameHelper
Hands out unique names within a scope by numbering repeats: `name`, `name2`, `name3`, ...
><b>Remarks:</b> Useful for code generators where every source item needs its own name and none may be dropped, e.g. two parameters that both become `id` after sanitizing.

>```csharp
>public static class UniqueNameHelper
>```

### Static Methods

#### Claim
>```csharp
>string Claim(ISet<string> taken, string name)
>```
><b>Summary:</b> Takes the first of `name`, `name2`, `name3`, ... that is not in `taken` yet, and adds it to `taken`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`taken`&nbsp;&nbsp;-&nbsp;&nbsp;The names already used in the scope; the claimed name is added to it. Its comparer decides
            whether names differing only in case collide.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`name`&nbsp;&nbsp;-&nbsp;&nbsp;The name wanted.<br />
>
><b>Returns:</b> The name claimed.
>
><b>Code example:</b>
>```csharp
>var taken = new HashSet<string>(StringComparer.Ordinal);
>UniqueNameHelper.Claim(taken, "id"); // "id"
>UniqueNameHelper.Claim(taken, "id"); // "id2"
>```

<br />

## VersionHelper
Provides utility methods for comparing and handling version strings and Version objects.

>```csharp
>public static class VersionHelper
>```

### Static Methods

#### IsDefault
>```csharp
>bool IsDefault(Version sourceVersion, Version destinationVersion)
>```
><b>Summary:</b> Determines whether both source and destination versions are the default version ("1.0.0.0").
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sourceVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The source version as a Version object.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`destinationVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The destination version as a Version object.<br />
>
><b>Returns:</b> True if both versions are "1.0.0.0"; otherwise, false.
#### IsSourceNewerThanDestination
>```csharp
>bool IsSourceNewerThanDestination(string sourceVersion, string destinationVersion)
>```
><b>Summary:</b> Compares two version strings to determine if the source version is newer than the destination version.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sourceVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The source version as a string.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`destinationVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The destination version as a string.<br />
>
><b>Returns:</b> True if the source version is newer than the destination version; otherwise, false.
>
><b>Remarks:</b> If either version string is null, or if they are equal, the method returns false. If the version strings cannot be parsed into System.Version, a lexical comparison is performed.
#### IsSourceNewerThanDestination
>```csharp
>bool IsSourceNewerThanDestination(Version sourceVersion, Version destinationVersion)
>```
><b>Summary:</b> Compares two Version objects to determine if the source version is newer than the destination version.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sourceVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The source version as a Version object.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`destinationVersion`&nbsp;&nbsp;-&nbsp;&nbsp;The destination version as a Version object.<br />
>
><b>Returns:</b> True if the source version is newer than the destination version; otherwise, false.
>
><b>Remarks:</b> If either Version object is null, or if they are equal, the method returns false.

<br />

## X509CertificateHelper
Creates X.509 certificates, such as a self-signed certificate for local TLS or for client authentication between services in a test environment.

>```csharp
>public static class X509CertificateHelper
>```

### Static Methods

#### CreateSelfSigned
>```csharp
>X509Certificate2 CreateSelfSigned(SelfSignedCertificateOptions options, TimeProvider timeProvider = null)
>```
><b>Summary:</b> Creates a self-signed certificate with a new key pair.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`options`&nbsp;&nbsp;-&nbsp;&nbsp;What to put in the certificate.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`timeProvider`&nbsp;&nbsp;-&nbsp;&nbsp;The clock for the default start of validity;  when .<br />
>
><b>Returns:</b> The certificate, with its private key.
>
><b>Remarks:</b> The certificate carries basic constraints, key usage, extended key usage (unless the list is empty), subject alternative names (when any are given), and subject and authority key identifiers. Export it with `ExportCertificatePem()`, `ExportPrivateKeyPem()` or `ExportToFilesAsync(...)`.

<br />

## ZipHelper
Helpers for zip archives.

>```csharp
>public static class ZipHelper
>```

### Static Methods

#### ExtractToCleanDirectoryAsync
>```csharp
>Task ExtractToCleanDirectoryAsync(FileInfo zipFile, DirectoryInfo targetDirectory, bool deleteZipAfter = False, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Extracts a zip archive into a folder that holds nothing else afterwards: anything already in the folder is replaced, for example an older version of an unpacked package.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`zipFile`&nbsp;&nbsp;-&nbsp;&nbsp;The zip archive.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`targetDirectory`&nbsp;&nbsp;-&nbsp;&nbsp;The folder to extract into; created if missing.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`deleteZipAfter`&nbsp;&nbsp;-&nbsp;&nbsp;Whether to delete the archive once it has been extracted.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;Stops the extraction.<br />
>
><b>Returns:</b> A task that completes when the archive has been extracted.
>
><b>Remarks:</b> The archive is extracted into a temporary folder next to the target first, and the target is replaced only when that succeeds. A corrupt archive, a full disk or a cancellation therefore leaves the previous contents in place. Entries whose path would land outside the folder are refused by the framework, which throws an `System.IO.IOException`.
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
