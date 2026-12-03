<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Structs

<br />

## CartesianCoordinate
Represents an latitude- and longitude-coordinate.

>```csharp
>public struct CartesianCoordinate : IEquatable<CartesianCoordinate>
>```

### Properties

#### IsDefault
>```csharp
>IsDefault
>```
><b>Summary:</b> Gets a value indicating whether this instance is default.
#### Latitude
>```csharp
>Latitude
>```
#### Longitude
>```csharp
>Longitude
>```
### Methods

#### Deconstruct
>```csharp
>void Deconstruct(out double Latitude, out double Longitude)
>```
#### Equals
>```csharp
>bool Equals(CartesianCoordinate other)
>```
><b>Summary:</b> Determines whether the specified `Atc.Structs.CartesianCoordinate` is equal to the current instance using approximate floating-point comparison.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The coordinate to compare with the current instance.<br />
>
><b>Returns:</b> <see langword="true" /> if the latitude and longitude values are approximately equal; otherwise, <see langword="false" />.
#### Equals
>```csharp
>bool Equals(CartesianCoordinate other, double tolerance)
>```
><b>Summary:</b> Determines whether the specified `Atc.Structs.CartesianCoordinate` is within an absolute tolerance of the current instance, for example to treat positions a few metres apart as the same place.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The coordinate to compare with the current instance.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tolerance`&nbsp;&nbsp;-&nbsp;&nbsp;The largest difference in latitude and in longitude still treated as equal, in degrees.<br />
>
><b>Returns:</b> <see langword="true" /> if both the latitude and the longitude differ by at most `tolerance`; otherwise, <see langword="false" />.
>
><b>Remarks:</b> The tolerance is in degrees: 0.00001 degrees is about 1.1 metres of latitude.
#### Equals
>```csharp
>bool Equals(object obj)
>```
><b>Summary:</b> Determines whether the specified `Atc.Structs.CartesianCoordinate` is equal to the current instance using approximate floating-point comparison.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The coordinate to compare with the current instance.<br />
>
><b>Returns:</b> <see langword="true" /> if the latitude and longitude values are approximately equal; otherwise, <see langword="false" />.
#### GetHashCode
>```csharp
>int GetHashCode()
>```
><b>Summary:</b> Returns a hash code built from the exact latitude and longitude.
>
><b>Returns:</b> A hash code for the coordinate.
>
><b>Remarks:</b> `Atc.Structs.CartesianCoordinate.Equals(Atc.Structs.CartesianCoordinate)` treats values within a tiny tolerance as equal, and no hash code can follow a tolerance exactly: two coordinates that are equal without being identical can get different hash codes. Round the values before using coordinates as dictionary keys or in a hash set.
#### ToString
>```csharp
>string ToString()
>```
#### ToStringShort
>```csharp
>string ToStringShort()
>```
><b>Summary:</b> Returns a short string representation of the coordinate in the format "latitude, longitude".
>
><b>Returns:</b> A comma-separated string containing the latitude and longitude values.

<br />

## Iso8601Duration
An ISO 8601 duration such as `P1Y`, `P1M`, `P2W`, `P1DT12H` or `PT15M`, including the calendar parts (years, months and days) that a `System.TimeSpan` cannot hold because their length varies.
><b>Remarks:</b> Weeks are stored as days, so `P2W` and `P14D` are equal. A leading minus sign, as in `-P1D`, gives a negative duration. A fraction, written with a dot or a comma, is accepted on the last time component only, as in `PT1.5H` or `PT0.25S`; years, months, weeks and days must be whole numbers.<br>Add a duration to a point in time with `System.DateTimeOffsetExtensions.Add(System.DateTimeOffset,Atc.Structs.Iso8601Duration,System.Int32,System.TimeZoneInfo)`.

>```csharp
>public struct Iso8601Duration : IEquatable<Iso8601Duration>
>```

### Static Properties

#### Zero
>```csharp
>Zero
>```
><b>Summary:</b> Gets a duration of zero, written `PT0S`.
### Static Methods

#### FromTimeSpan
>```csharp
>Iso8601Duration FromTimeSpan(TimeSpan value)
>```
><b>Summary:</b> Creates a duration from a `System.TimeSpan`; the whole value goes in the time part, as in `PT36H`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The time span.<br />
>
><b>Returns:</b> The duration.
#### Parse
>```csharp
>Iso8601Duration Parse(string value)
>```
><b>Summary:</b> Parses an ISO 8601 duration such as `P1M` or `PT15M`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The text to parse.<br />
>
><b>Returns:</b> The duration.
#### TryParse
>```csharp
>bool TryParse(string value, out Iso8601Duration result)
>```
><b>Summary:</b> Tries to parse an ISO 8601 duration such as `P1M` or `PT15M`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The text to parse;  fails.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`result`&nbsp;&nbsp;-&nbsp;&nbsp;The duration, or  when parsing fails.<br />
>
><b>Returns:</b> <see langword="true" /> if `value` is a valid ISO 8601 duration; otherwise, <see langword="false" />.
### Properties

#### Days
>```csharp
>Days
>```
><b>Summary:</b> Gets the number of days, including weeks counted as 7 days.
#### HasYearsOrMonths
>```csharp
>HasYearsOrMonths
>```
><b>Summary:</b> Gets a value indicating whether the duration has years or months, whose length depends on the date they are added to.
#### IsNegative
>```csharp
>IsNegative
>```
><b>Summary:</b> Gets a value indicating whether the duration goes back in time, as in `-P1D`.
#### IsZero
>```csharp
>IsZero
>```
><b>Summary:</b> Gets a value indicating whether the duration is zero.
#### Months
>```csharp
>Months
>```
><b>Summary:</b> Gets the number of months.
#### Time
>```csharp
>Time
>```
><b>Summary:</b> Gets the time part: hours, minutes and seconds.
#### Years
>```csharp
>Years
>```
><b>Summary:</b> Gets the number of years.
### Methods

#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(Iso8601Duration other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### ToString
>```csharp
>string ToString()
>```
><b>Summary:</b> Returns the duration in ISO 8601 form, such as `P1Y2M3DT4H5M6.5S`, or `PT0S` for zero. Weeks are written as days, and the time part as hours, minutes and seconds.
>
><b>Returns:</b> The duration in ISO 8601 form.
#### TryGetTimeSpan
>```csharp
>bool TryGetTimeSpan(out TimeSpan value)
>```
><b>Summary:</b> Converts the duration to a `System.TimeSpan` when it has no years or months, counting a day as 24 hours.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The time span, or  when the conversion fails.<br />
>
><b>Returns:</b> <see langword="true" /> if the duration has no years or months and fits in a `System.TimeSpan`; otherwise, <see langword="false" />.
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
