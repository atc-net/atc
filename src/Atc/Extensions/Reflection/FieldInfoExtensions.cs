// ReSharper disable once CheckNamespace
namespace System.Reflection;

/// <summary>
/// Extensions for the <see cref="FieldInfo"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class FieldInfoExtensions
{
    /// <param name="fieldInfo">The field information.</param>
    extension(FieldInfo fieldInfo)
    {
        /// <summary>
        /// Beautifies the name.
        /// </summary>
        /// <param name="useFullName">if set to <see langword="true" /> [use full name].</param>
        /// <param name="useHtmlFormat">if set to <see langword="true" /> [use HTML format].</param>
        /// <param name="includeReturnType">if set to <see langword="true" /> [include return type].</param>
        public string BeautifyName(
            bool useFullName = false,
            bool useHtmlFormat = false,
            bool includeReturnType = false)
        {
            ArgumentNullException.ThrowIfNull(fieldInfo);

            return includeReturnType
                ? $"{fieldInfo.FieldType.BeautifyName(useFullName, useHtmlFormat)} {fieldInfo.Name}"
                : fieldInfo.Name;
        }
    }
}