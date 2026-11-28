<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Units.Length

<br />

## LengthFormatter
Formats lengths stored in millimeters for display, for example `188,3 mm`, `3.00 m`, `7.41 in` or `9 ft 10 in`.

>```csharp
>public static class LengthFormatter
>```

### Static Methods

#### Format
>```csharp
>string Format(double millimeters, LengthUnitType unit, int decimals, IFormatProvider provider = null)
>```
><b>Summary:</b> Formats a length in a unit with a fixed number of decimals, for example `"188.3 mm"` (en-US) or `"188,3 mm"` (da-DK).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`millimeters`&nbsp;&nbsp;-&nbsp;&nbsp;The length in millimeters.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`unit`&nbsp;&nbsp;-&nbsp;&nbsp;The unit to show the length in.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`decimals`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimals to show, from 0 to 15; trailing zeros are kept (3.00 m).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`provider`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to format with;  uses the current culture.<br />
>
><b>Returns:</b> The value rounded half away from zero, a space and the unit symbol. A value that rounds to zero is shown without a minus sign. `System.Double.NaN` and infinities are shown with the culture's symbols, for example `"NaN mm"`.
#### FormatFeetAndInches
>```csharp
>string FormatFeetAndInches(double millimeters, int inchDecimals = 0, IFormatProvider provider = null)
>```
><b>Summary:</b> Formats a length as feet and inches, for example `"9 ft 10 in"` for 3000 mm.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`millimeters`&nbsp;&nbsp;-&nbsp;&nbsp;The length in millimeters.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`inchDecimals`&nbsp;&nbsp;-&nbsp;&nbsp;The number of decimals for the inches, from 0 to 15.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`provider`&nbsp;&nbsp;-&nbsp;&nbsp;The culture to format with;  uses the current culture.<br />
>
><b>Returns:</b> The whole feet and the remaining inches. The total is rounded before it is split, so a value that rounds up to 12 inches becomes the next foot (`"12 ft 0 in"`, not `"11 ft 12 in"`). Non-finite values are formatted as inches, for example `"NaN in"`.

<br />

## LengthUnitType
A unit of length, metric or imperial. Use `Atc.Units.Length.LengthUnitTypeHelper` for symbols and conversions.

>```csharp
>public enum LengthUnitType
>```


| Value | Name | Description | Summary | 
| --- | --- | --- | --- | 
| 0 | Millimeter | Millimeter | Millimeter (mm), 0.001 m. | 
| 1 | Centimeter | Centimeter | Centimeter (cm), 10 mm. | 
| 2 | Meter | Meter | Meter (m), 1000 mm. | 
| 3 | Kilometer | Kilometer | Kilometer (km), 1 000 000 mm. | 
| 4 | Inch | Inch | Inch (in), exactly 25.4 mm. | 
| 5 | Foot | Foot | Foot (ft), 12 inches, exactly 304.8 mm. | 
| 6 | Yard | Yard | Yard (yd), 3 feet, exactly 914.4 mm. | 
| 7 | Mile | Mile | Mile (mi), 1760 yards, exactly 1 609 344 mm. | 



<br />

## LengthUnitTypeHelper
Symbols and exact conversions for `Atc.Units.Length.LengthUnitType`. Lengths are converted through millimeters, using the exact international definitions (1 in = 25.4 mm).

>```csharp
>public static class LengthUnitTypeHelper
>```

### Static Methods

#### Convert
>```csharp
>double Convert(double value, LengthUnitType fromUnit, LengthUnitType toUnit)
>```
><b>Summary:</b> Converts a length from one unit to another.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The length, in .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fromUnit`&nbsp;&nbsp;-&nbsp;&nbsp;The unit of .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`toUnit`&nbsp;&nbsp;-&nbsp;&nbsp;The unit to convert to.<br />
>
><b>Returns:</b> The length in `toUnit`.
#### FromMillimeters
>```csharp
>double FromMillimeters(double millimeters, LengthUnitType unit)
>```
><b>Summary:</b> Converts a length in millimeters to a unit.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`millimeters`&nbsp;&nbsp;-&nbsp;&nbsp;The length in millimeters.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`unit`&nbsp;&nbsp;-&nbsp;&nbsp;The unit to convert to.<br />
>
><b>Returns:</b> The length in `unit`.
#### GetMeasurementSystem
>```csharp
>MeasurementSystemType GetMeasurementSystem(LengthUnitType unit)
>```
><b>Summary:</b> Returns the measurement system a unit of length belongs to.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`unit`&nbsp;&nbsp;-&nbsp;&nbsp;The unit.<br />
>
><b>Returns:</b> `Atc.Units.Length.MeasurementSystemType.Metric` for mm, cm, m and km; otherwise `Atc.Units.Length.MeasurementSystemType.Imperial`.
#### GetSymbol
>```csharp
>string GetSymbol(LengthUnitType unit)
>```
><b>Summary:</b> Returns the symbol for a unit of length.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`unit`&nbsp;&nbsp;-&nbsp;&nbsp;The unit.<br />
>
><b>Returns:</b> The symbol: `mm`, `cm`, `m`, `km`, `in`, `ft`, `yd` or `mi`.
#### ToMillimeters
>```csharp
>double ToMillimeters(double value, LengthUnitType unit)
>```
><b>Summary:</b> Converts a length in a unit to millimeters.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The length, in .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`unit`&nbsp;&nbsp;-&nbsp;&nbsp;The unit of .<br />
>
><b>Returns:</b> The length in millimeters.

<br />

## MeasurementSystemType
The system of measurement a user or a document works in.

>```csharp
>public enum MeasurementSystemType
>```


| Value | Name | Description | Summary | 
| --- | --- | --- | --- | 
| 0 | Metric | Metric | The metric system: millimeters, centimeters, meters and kilometers. | 
| 1 | Imperial | Imperial | The imperial (and US customary) system: inches, feet, yards and miles. | 



<br />

## MeasurementSystemTypeHelper
Finds the `Atc.Units.Length.MeasurementSystemType` a culture or region uses.

>```csharp
>public static class MeasurementSystemTypeHelper
>```

### Static Methods

#### FromCulture
>```csharp
>MeasurementSystemType FromCulture(CultureInfo culture)
>```
><b>Summary:</b> Returns the measurement system used in the region of a culture.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`culture`&nbsp;&nbsp;-&nbsp;&nbsp;The culture, for example da-DK or en-US. A neutral culture (en) uses its default region (en-US).<br />
>
><b>Returns:</b> `Atc.Units.Length.MeasurementSystemType.Metric` or `Atc.Units.Length.MeasurementSystemType.Imperial`; metric for the invariant culture and for cultures without a known region.
#### FromRegion
>```csharp
>MeasurementSystemType FromRegion(RegionInfo region)
>```
><b>Summary:</b> Returns the measurement system used in a region.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`region`&nbsp;&nbsp;-&nbsp;&nbsp;The region, for example DK or US.<br />
>
><b>Returns:</b> `Atc.Units.Length.MeasurementSystemType.Metric` when `System.Globalization.RegionInfo.IsMetric` is true; otherwise `Atc.Units.Length.MeasurementSystemType.Imperial`.
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
