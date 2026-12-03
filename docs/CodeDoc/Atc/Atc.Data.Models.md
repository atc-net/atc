<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Data.Models

<br />

## AssemblyInformation
AssemblyInformation.

>```csharp
>public class AssemblyInformation
>```

### Properties

#### Copyright
>```csharp
>Copyright
>```
><b>Summary:</b> Gets or sets the copyright.
#### FullName
>```csharp
>FullName
>```
><b>Summary:</b> Gets or sets the full name.
#### IsDebugBuild
>```csharp
>IsDebugBuild
>```
><b>Summary:</b> Gets or sets the is debug build.
#### Name
>```csharp
>Name
>```
><b>Summary:</b> Gets or sets the name.
#### SourcePath
>```csharp
>SourcePath
>```
><b>Summary:</b> Gets or sets the source path.
#### TargetFrameworkDisplayName
>```csharp
>TargetFrameworkDisplayName
>```
><b>Summary:</b> Gets or sets the display name of the target framework.
#### TargetFrameworkName
>```csharp
>TargetFrameworkName
>```
><b>Summary:</b> Gets or sets the name of the target framework.
#### Version
>```csharp
>Version
>```
><b>Summary:</b> Gets or sets the version.
### Methods

#### ToString
>```csharp
>string ToString()
>```

<br />

## Culture
Represents culture information including country, language, currency, and formatting details.

>```csharp
>public class Culture
>```

### Properties

#### CountryCodeA2
>```csharp
>CountryCodeA2
>```
><b>Summary:</b> Gets or sets the country code a2.
#### CountryCodeA3
>```csharp
>CountryCodeA3
>```
><b>Summary:</b> Gets or sets the country code a3.
#### CountryDisplayName
>```csharp
>CountryDisplayName
>```
><b>Summary:</b> Gets or sets the display name of the country.
#### CountryEnglishName
>```csharp
>CountryEnglishName
>```
><b>Summary:</b> Gets or sets the name of the country english.
#### CurrencySymbol
>```csharp
>CurrencySymbol
>```
><b>Summary:</b> Gets or sets the currency symbol.
#### IsoCurrencySymbol
>```csharp
>IsoCurrencySymbol
>```
><b>Summary:</b> Gets or sets the ISO currency symbol.
#### LanguageCodeA2
>```csharp
>LanguageCodeA2
>```
><b>Summary:</b> Gets or sets the language code a2.
#### LanguageCodeA3
>```csharp
>LanguageCodeA3
>```
><b>Summary:</b> Gets or sets the language code a3.
#### LanguageDisplayName
>```csharp
>LanguageDisplayName
>```
><b>Summary:</b> Gets or sets the display name of the language.
#### LanguageEnglishName
>```csharp
>LanguageEnglishName
>```
><b>Summary:</b> Gets or sets the name of the language english.
#### Lcid
>```csharp
>Lcid
>```
><b>Summary:</b> Gets or sets the lcid.
#### LongTimePattern
>```csharp
>LongTimePattern
>```
><b>Summary:</b> Gets or sets the long time pattern.
#### Name
>```csharp
>Name
>```
><b>Summary:</b> Gets or sets the name.
#### NumberDecimalSeparator
>```csharp
>NumberDecimalSeparator
>```
><b>Summary:</b> Gets or sets the number decimal separator.
#### ShortDatePattern
>```csharp
>ShortDatePattern
>```
><b>Summary:</b> Gets or sets the short date pattern.
### Methods

#### ToString
>```csharp
>string ToString()
>```

<br />

## FileRetentionFailure
A file that `DirectoryInfo.ApplyRetention` could not delete, for example because it was in use.

>```csharp
>public class FileRetentionFailure : IEquatable<FileRetentionFailure>
>```

### Properties

#### Exception
>```csharp
>Exception
>```
><b>Summary:</b> The `System.IO.IOException` or `System.UnauthorizedAccessException` that the deletion threw.
#### File
>```csharp
>File
>```
><b>Summary:</b> The file.
### Methods

#### <Clone>$
>```csharp
>FileRetentionFailure <Clone>$()
>```
#### Deconstruct
>```csharp
>void Deconstruct(out FileInfo File, out Exception Exception)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(FileRetentionFailure other)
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

## FileRetentionPolicy
Which files `DirectoryInfo.ApplyRetention` deletes, for example old log files or exports.
><b>Remarks:</b> Files are ranked per group from newest to oldest by `System.IO.FileSystemInfo.LastWriteTimeUtc`. A file is deleted when it is beyond the `Atc.Data.Models.FileRetentionPolicy.KeepNewest` newest of its group, or older than `Atc.Data.Models.FileRetentionPolicy.MaxAge`, unless it is one of the `Atc.Data.Models.FileRetentionPolicy.KeepAtLeast` newest of its group. At least one of `Atc.Data.Models.FileRetentionPolicy.KeepNewest` and `Atc.Data.Models.FileRetentionPolicy.MaxAge` must be set.

>```csharp
>public class FileRetentionPolicy
>```

### Properties

#### DryRun
>```csharp
>DryRun
>```
><b>Summary:</b> Gets a value indicating whether to only report which files would be deleted, without deleting them.
#### GroupBy
>```csharp
>GroupBy
>```
><b>Summary:</b> Gets a function that puts files in groups that are ranked separately, such as one group per log name (`f =&gt; f.Name.Split('_')[0]`) or per directory (`f =&gt; f.DirectoryName`). <see langword="null" /> ranks all matching files together.
#### KeepAtLeast
>```csharp
>KeepAtLeast
>```
><b>Summary:</b> Gets the number of newest files in each group that are never deleted, even when they are older than `Atc.Data.Models.FileRetentionPolicy.MaxAge`; for example 1 to always keep the latest log. 0 by default.
#### KeepNewest
>```csharp
>KeepNewest
>```
><b>Summary:</b> Gets the number of newest files to keep in each group; older files are deleted. <see langword="null" /> keeps any number.
#### MaxAge
>```csharp
>MaxAge
>```
><b>Summary:</b> Gets the age after which a file is deleted, measured from its last write. <see langword="null" /> keeps files of any age.
#### Recursive
>```csharp
>Recursive
>```
><b>Summary:</b> Gets a value indicating whether files in subdirectories are included. Empty directories are not removed.
#### SearchPattern
>```csharp
>SearchPattern
>```
><b>Summary:</b> Gets the pattern of the files the policy applies to, such as `*.log`; `*` by default.

<br />

## FileRetentionResult
The outcome of `DirectoryInfo.ApplyRetention`.

>```csharp
>public class FileRetentionResult : IEquatable<FileRetentionResult>
>```

### Properties

#### Deleted
>```csharp
>Deleted
>```
><b>Summary:</b> The files deleted, newest first per group; in a dry run, the files that would be deleted.
#### Failed
>```csharp
>Failed
>```
><b>Summary:</b> The files that should have been deleted but could not be; empty in a dry run.
#### IsDryRun
>```csharp
>IsDryRun
>```
><b>Summary:</b> Whether this was a dry run, so nothing was deleted.
#### Kept
>```csharp
>Kept
>```
><b>Summary:</b> The files the policy keeps, newest first per group.
### Methods

#### <Clone>$
>```csharp
>FileRetentionResult <Clone>$()
>```
#### Deconstruct
>```csharp
>void Deconstruct(out IReadOnlyList`1 Deleted, out IReadOnlyList`1 Kept, out IReadOnlyList`1 Failed, out bool IsDryRun)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(FileRetentionResult other)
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

## HttpClientRequestResult&lt;TData&gt;
Represents the result of an HTTP client request, including status, data, and error information.

>```csharp
>public class HttpClientRequestResult&lt;TData&gt;
>```

### Properties

#### CommunicationSucceeded
>```csharp
>CommunicationSucceeded
>```
><b>Summary:</b> Gets or sets a value indicating whether the communication succeeded.
#### Data
>```csharp
>Data
>```
><b>Summary:</b> Gets or sets the response data.
#### Exception
>```csharp
>Exception
>```
><b>Summary:</b> Gets or sets the exception that occurred during the request.
#### HasData
>```csharp
>HasData
>```
><b>Summary:</b> Gets a value indicating whether the result contains data.
#### HasException
>```csharp
>HasException
>```
><b>Summary:</b> Gets a value indicating whether the result contains an exception.
#### HasMessage
>```csharp
>HasMessage
>```
><b>Summary:</b> Gets a value indicating whether the result contains a message.
#### Message
>```csharp
>Message
>```
><b>Summary:</b> Gets or sets the result message.
#### StatusCode
>```csharp
>StatusCode
>```
><b>Summary:</b> Gets or sets the HTTP status code.
### Methods

#### GetErrorMessageOrMessage
>```csharp
>string GetErrorMessageOrMessage()
>```
><b>Summary:</b> Gets the error message from the exception, or the result message if no exception exists.
>
><b>Returns:</b> The error message or result message, or an empty string if neither exists.
#### ToString
>```csharp
>string ToString()
>```

<br />

## IdValueItem
Represents a key-value pair with a GUID identifier and a string value.

>```csharp
>public class IdValueItem
>```

### Properties

#### Id
>```csharp
>Id
>```
><b>Summary:</b> Gets or sets the unique identifier.
#### Value
>```csharp
>Value
>```
><b>Summary:</b> Gets or sets the value.
### Methods

#### ToString
>```csharp
>string ToString()
>```

<br />

## KeyValueItem
Represents a key-value pair with string key and value.

>```csharp
>public class KeyValueItem
>```

### Properties

#### Key
>```csharp
>Key
>```
><b>Summary:</b> Gets or sets the key.
#### Value
>```csharp
>Value
>```
><b>Summary:</b> Gets or sets the value.
### Methods

#### ToString
>```csharp
>string ToString()
>```

<br />

## LogItem
Represents a log entry with timestamp, severity, and message.

>```csharp
>public class LogItem
>```

### Properties

#### Message
>```csharp
>Message
>```
><b>Summary:</b> Gets or sets the message.
#### Severity
>```csharp
>Severity
>```
><b>Summary:</b> Gets or sets the severity.
#### TimeStamp
>```csharp
>TimeStamp
>```
><b>Summary:</b> Gets or sets the time stamp.
### Methods

#### ToString
>```csharp
>string ToString()
>```

<br />

## LogKeyValueItem
Represents a log entry with a key-value pair, log category, and optional description. Extends `Atc.Data.Models.KeyValueItem` to add logging-specific functionality.

>```csharp
>public class LogKeyValueItem : KeyValueItem
>```

### Properties

#### Description
>```csharp
>Description
>```
><b>Summary:</b> Gets or sets the description.
#### LogCategory
>```csharp
>LogCategory
>```
><b>Summary:</b> Gets or sets the log category.
### Methods

#### GetLogMessage
>```csharp
>string GetLogMessage(bool includeKey = True, bool includeDescription = True)
>```
><b>Summary:</b> Gets the log message.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeKey`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [include key].<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`includeDescription`&nbsp;&nbsp;-&nbsp;&nbsp;if set to  [include description].<br />
#### ToString
>```csharp
>string ToString()
>```
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
