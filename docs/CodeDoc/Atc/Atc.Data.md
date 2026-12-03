<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Data

<br />

## AssemblyInformationFactory
Factory for creating `Atc.Data.Models.AssemblyInformation` instances from `System.Reflection.Assembly` objects.

>```csharp
>public static class AssemblyInformationFactory
>```

### Static Methods

#### Create
>```csharp
>AssemblyInformation Create(Assembly assembly)
>```
><b>Summary:</b> Creates an `Atc.Data.Models.AssemblyInformation` instance from the specified assembly.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`assembly`&nbsp;&nbsp;-&nbsp;&nbsp;The assembly to extract information from.<br />
>
><b>Returns:</b> An `Atc.Data.Models.AssemblyInformation` object containing assembly metadata.

<br />

## DataFactory
Data Helper.

>```csharp
>public static class DataFactory
>```

### Static Methods

#### CreateKeyValueDataTableOfGuidString
>```csharp
>DataTable CreateKeyValueDataTableOfGuidString(DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Create the key/value data table of global identifier and string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>
><b>Returns:</b> The `System.Data.DataTable`.
#### CreateKeyValueDataTableOfIntString
>```csharp
>DataTable CreateKeyValueDataTableOfIntString(DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Create the key/value data table of integer and string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>
><b>Returns:</b> The `System.Data.DataTable`.
#### CreateKeyValueDictionaryOfGuidString
>```csharp
>Dictionary<Guid, string> CreateKeyValueDictionaryOfGuidString(DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Create the key/value dictionary of global identifier and string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>
><b>Returns:</b> The Dictionary.
#### CreateKeyValueDictionaryOfIntString
>```csharp
>Dictionary<int, string> CreateKeyValueDictionaryOfIntString(DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Create the key/value dictionary of integer and string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>
><b>Returns:</b> The Dictionary.
#### CreateKeyValueDictionaryOfStringString
>```csharp
>Dictionary<string, string> CreateKeyValueDictionaryOfStringString(DropDownFirstItemType dropDownFirstItemType = None)
>```
><b>Summary:</b> Creates the key value dictionary of string string.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`dropDownFirstItemType`&nbsp;&nbsp;-&nbsp;&nbsp;Type of the dropdown first item.<br />
>
><b>Returns:</b> The Dictionary.

<br />

## LogItemFactory
Factory for creating `Atc.Data.Models.LogItem` and `Atc.Data.Models.LogKeyValueItem` instances. Provides convenient methods for creating log items with different severity levels.

>```csharp
>public static class LogItemFactory
>```

### Static Methods

#### Create
>```csharp
>LogItem Create(LogCategoryType logCategoryType, string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with the specified log category and message.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`logCategoryType`&nbsp;&nbsp;-&nbsp;&nbsp;The log category type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance.
#### Create
>```csharp
>LogKeyValueItem Create(LogCategoryType logCategoryType, string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with the specified log category, key, and value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`logCategoryType`&nbsp;&nbsp;-&nbsp;&nbsp;The log category type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance.
#### Create
>```csharp
>LogKeyValueItem Create(LogCategoryType logCategoryType, string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with the specified log category, key, value, and description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`logCategoryType`&nbsp;&nbsp;-&nbsp;&nbsp;The log category type.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance.
#### CreateAudit
>```csharp
>LogItem CreateAudit(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with audit severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with audit severity.
#### CreateAudit
>```csharp
>LogKeyValueItem CreateAudit(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with audit severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with audit severity.
#### CreateAudit
>```csharp
>LogKeyValueItem CreateAudit(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with audit severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with audit severity.
#### CreateCritical
>```csharp
>LogItem CreateCritical(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with critical severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with critical severity.
#### CreateCritical
>```csharp
>LogKeyValueItem CreateCritical(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with critical severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with critical severity.
#### CreateCritical
>```csharp
>LogKeyValueItem CreateCritical(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with critical severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with critical severity.
#### CreateDebug
>```csharp
>LogItem CreateDebug(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with debug severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with debug severity.
#### CreateDebug
>```csharp
>LogKeyValueItem CreateDebug(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with debug severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with debug severity.
#### CreateDebug
>```csharp
>LogKeyValueItem CreateDebug(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with debug severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with debug severity.
#### CreateError
>```csharp
>LogItem CreateError(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with error severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with error severity.
#### CreateError
>```csharp
>LogKeyValueItem CreateError(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with error severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with error severity.
#### CreateError
>```csharp
>LogKeyValueItem CreateError(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with error severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with error severity.
#### CreateInformation
>```csharp
>LogItem CreateInformation(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with information severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with information severity.
#### CreateInformation
>```csharp
>LogKeyValueItem CreateInformation(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with information severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with information severity.
#### CreateInformation
>```csharp
>LogKeyValueItem CreateInformation(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with information severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with information severity.
#### CreateSecurity
>```csharp
>LogItem CreateSecurity(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with security severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with security severity.
#### CreateSecurity
>```csharp
>LogKeyValueItem CreateSecurity(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with security severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with security severity.
#### CreateSecurity
>```csharp
>LogKeyValueItem CreateSecurity(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with security severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with security severity.
#### CreateService
>```csharp
>LogItem CreateService(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with service severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with service severity.
#### CreateService
>```csharp
>LogKeyValueItem CreateService(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with service severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with service severity.
#### CreateService
>```csharp
>LogKeyValueItem CreateService(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with service severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with service severity.
#### CreateTrace
>```csharp
>LogItem CreateTrace(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with trace severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with trace severity.
#### CreateTrace
>```csharp
>LogKeyValueItem CreateTrace(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with trace severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with trace severity.
#### CreateTrace
>```csharp
>LogKeyValueItem CreateTrace(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with trace severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with trace severity.
#### CreateUi
>```csharp
>LogItem CreateUi(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with UI severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with UI severity.
#### CreateUi
>```csharp
>LogKeyValueItem CreateUi(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with UI severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with UI severity.
#### CreateUi
>```csharp
>LogKeyValueItem CreateUi(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with UI severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with UI severity.
#### CreateWarning
>```csharp
>LogItem CreateWarning(string message)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogItem` with warning severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`message`&nbsp;&nbsp;-&nbsp;&nbsp;The log message.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogItem` instance with warning severity.
#### CreateWarning
>```csharp
>LogKeyValueItem CreateWarning(string key, string value)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with warning severity.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with warning severity.
#### CreateWarning
>```csharp
>LogKeyValueItem CreateWarning(string key, string value, string description)
>```
><b>Summary:</b> Creates a new `Atc.Data.Models.LogKeyValueItem` with warning severity and a description.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`key`&nbsp;&nbsp;-&nbsp;&nbsp;The log item key.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`value`&nbsp;&nbsp;-&nbsp;&nbsp;The log item value.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`description`&nbsp;&nbsp;-&nbsp;&nbsp;The log item description.<br />
>
><b>Returns:</b> A new `Atc.Data.Models.LogKeyValueItem` instance with warning severity.

<br />

## RefreshingSnapshot&lt;T&gt;
Keeps a value that is expensive to load, such as a lookup table or a configuration document, and reloads it in the background once it gets older than a set age.
><b>Remarks:</b> Only the first call waits for the value. After that, a call made once the value has expired gets the old value at once and starts a reload in the background ("stale while revalidate"); later calls get the new value when it arrives. Only one load runs at a time, however many callers ask.<br>When a background reload fails, the old value stays in use, the failure is logged as a warning, and the next reload is tried after `retryAfterFailure`. When the first load fails, the exception goes to the callers that waited for it, and the next call tries again.

>```csharp
>public class RefreshingSnapshot&lt;T&gt; : IDisposable
>```

### Properties

#### HasValue
>```csharp
>HasValue
>```
><b>Summary:</b> Gets a value indicating whether a value has been loaded.
#### LastRefreshed
>```csharp
>LastRefreshed
>```
><b>Summary:</b> Gets when the current value was loaded, or <see langword="null" /> before the first successful load.
### Methods

#### Dispose
>```csharp
>void Dispose()
>```
><b>Summary:</b> Cancels a running load and stops the snapshot from being used.
#### GetAsync
>```csharp
>Task<T> GetAsync(CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Gets the value: the current one if there is one (starting a background reload when it has expired), or the result of the first load.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;Stops this caller waiting for the first load; the load itself goes on for other callers.<br />
>
><b>Returns:</b> The value.
#### Invalidate
>```csharp
>void Invalidate()
>```
><b>Summary:</b> Marks the current value as expired, so the next call to `Atc.Data.RefreshingSnapshot`1.GetAsync(System.Threading.CancellationToken)` starts a reload, even within the retry delay after a failure. The current value is still returned until the reload succeeds.
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
