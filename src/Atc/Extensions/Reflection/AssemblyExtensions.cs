// ReSharper disable once CheckNamespace
// ReSharper disable LoopCanBeConvertedToQuery
namespace System.Reflection;

/// <summary>
/// Extensions for the <see cref="Assembly"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class AssemblyExtensions
{
    /// <param name="assembly">The assembly to query.</param>
    extension(Assembly assembly)
    {
        /// <summary>
        /// Gets the file version of the assembly.
        /// Falls back to <see cref="AssemblyFileVersionAttribute"/> when the assembly location is
        /// unavailable (e.g., single-file published apps where <see cref="Assembly.Location"/> is empty).
        /// </summary>
        /// <returns>The file version, or 1.0.0.0 if the version cannot be determined.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="assembly"/> is null.</exception>
        public Version GetFileVersion()
        {
            if (assembly is null)
            {
                throw new ArgumentNullException(nameof(assembly));
            }

            var location = assembly.Location;
            if (!string.IsNullOrEmpty(location))
            {
                var fileVersion = FileVersionInfo.GetVersionInfo(location).FileVersion;
                if (fileVersion is not null && Version.TryParse(fileVersion, out var fvVersion))
                {
                    return fvVersion;
                }
            }

            var attr = assembly.GetCustomAttribute<AssemblyFileVersionAttribute>();
            if (attr is not null && Version.TryParse(attr.Version, out var attrVersion))
            {
                return attrVersion;
            }

            return new Version(1, 0, 0, 0);
        }

        /// <summary>
        /// Diagnostics a assembly to find out, is this complied a debug assembly.
        /// </summary>
        /// <returns><see langword="true" /> if assembly is a debug compilation, <see langword="false" /> if the assembly is a release compilation.</returns>
        public bool IsDebugBuild()
        {
            if (assembly is null)
            {
                throw new ArgumentNullException(nameof(assembly));
            }

            return assembly
                .GetCustomAttributes(false)
                .OfType<DebuggableAttribute>()
                .Select(att => att.IsJITOptimizerDisabled)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets an exported type from the assembly by its type name.
        /// </summary>
        /// <param name="typeName">The name of the type to find.</param>
        /// <returns>The type if found; otherwise, null.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="assembly"/> or <paramref name="typeName"/> is null.</exception>
        public Type? GetExportedTypeByName(string typeName)
        {
            ArgumentNullException.ThrowIfNull(assembly);

            if (typeName is null)
            {
                throw new ArgumentNullException(nameof(typeName));
            }

            return assembly
                .GetExportedTypes()
                .FirstOrDefault(x => x.Name.Equals(typeName, StringComparison.Ordinal));
        }

        /// <summary>
        /// Gets a beautified name of the assembly by replacing dots with spaces.
        /// </summary>
        /// <returns>The beautified assembly name with dots replaced by spaces.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="assembly"/> is null.</exception>
        public string GetBeautifiedName()
        {
            if (assembly is null)
            {
                throw new ArgumentNullException(nameof(assembly));
            }

            return assembly.GetName().Name!.Replace(".", " ", StringComparison.Ordinal);
        }

        /// <summary>
        /// Gets all types in the assembly that inherit from a specific type.
        /// </summary>
        /// <param name="type">The base type to search for inherited types.</param>
        /// <returns>An array of types that inherit from the specified type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="assembly"/> or <paramref name="type"/> is null.</exception>
        public Type[] GetTypesInheritingFromType(Type type)
        {
            ArgumentNullException.ThrowIfNull(assembly);

            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            Type[] types;

            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                // When some types can't be loaded due to missing dependencies,
                // use only the types that were successfully loaded
                types = ex
                    .Types
                    .Where(t => t is not null)
                    .ToArray()!;
            }

            return types
                .Where(x => x.IsInheritedFrom(type))
                .ToArray();
        }

        /// <summary>
        /// Gets all resource managers from the assembly.
        /// </summary>
        /// <returns>An array of resource managers sorted by base name.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="assembly"/> is null.</exception>
        public ResourceManager[] GetResourceManagers()
        {
            if (assembly is null)
            {
                throw new ArgumentNullException(nameof(assembly));
            }

            var resourceTypes = assembly.GetTypes();
            var resourceManagers = new List<ResourceManager>();

            foreach (var type in resourceTypes)
            {
                var property = type.GetProperty(nameof(ResourceManager), BindingFlags.Public | BindingFlags.Static);
                if (property is null ||
                    property.PropertyType != typeof(ResourceManager))
                {
                    continue;
                }

                var resourceManager = (ResourceManager)property.GetValue(null)!;
                resourceManagers.Add(resourceManager);
            }

            return resourceManagers
                .OrderBy(x => x.BaseName, StringComparer.Ordinal)
                .ToArray();
        }

        /// <summary>
        /// Opens an embedded resource, and throws an exception that lists the resources the assembly does have when
        /// it is missing, so a misspelt name is easy to fix.
        /// </summary>
        /// <remarks>
        /// <paramref name="resourceName"/> is the full manifest name, such as <c>MyApp.Resources.Template.html</c>, or its
        /// end after a dot, such as <c>Template.html</c> or <c>Resources.Template.html</c>, when exactly one resource ends that way.
        /// </remarks>
        /// <param name="resourceName">The full or partial manifest resource name.</param>
        /// <returns>A stream with the resource's content; the caller disposes it.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="assembly"/> or <paramref name="resourceName"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">No resource, or more than one, matches <paramref name="resourceName"/>.</exception>
        public Stream GetRequiredManifestResourceStream(string resourceName)
        {
            ArgumentNullException.ThrowIfNull(assembly);
            ArgumentNullException.ThrowIfNull(resourceName);

            var names = assembly.GetManifestResourceNames();
            var fullName = Array.Find(names, x => string.Equals(x, resourceName, StringComparison.Ordinal));
            if (fullName is null)
            {
                var matches = Array.FindAll(names, x => x.EndsWith("." + resourceName, StringComparison.Ordinal));
                if (matches.Length > 1)
                {
                    throw new ArgumentException(
                        $"More than one embedded resource in '{assembly.GetName().Name}' ends with '{resourceName}': {string.Join(", ", matches)}.",
                        nameof(resourceName));
                }

                fullName = matches.Length == 1 ? matches[0] : null;
            }

            var stream = fullName is null
                ? null
                : assembly.GetManifestResourceStream(fullName);
            if (stream is null)
            {
                var available = names.Length == 0
                    ? "(none)"
                    : string.Join(", ", names.OrderBy(x => x, StringComparer.Ordinal));
                throw new ArgumentException(
                    $"The embedded resource '{resourceName}' was not found in '{assembly.GetName().Name}'. Available resources: {available}.",
                    nameof(resourceName));
            }

            return stream;
        }

        /// <summary>
        /// Reads an embedded resource as text, found as <see cref="GetRequiredManifestResourceStream(Assembly, string)"/> finds it.
        /// </summary>
        /// <param name="resourceName">The full or partial manifest resource name.</param>
        /// <param name="encoding">The text encoding; UTF-8 by default. A byte order mark in the resource takes precedence.</param>
        /// <returns>The resource's content as text.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="assembly"/> or <paramref name="resourceName"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">No resource, or more than one, matches <paramref name="resourceName"/>.</exception>
        public string ReadManifestResourceAsString(
            string resourceName,
            Encoding? encoding = null)
        {
            using var stream = assembly.GetRequiredManifestResourceStream(resourceName);
            using var reader = new StreamReader(stream, encoding ?? Encoding.UTF8);
            return reader.ReadToEnd();
        }

        /// <summary>
        /// Reads an embedded resource as text, found as <see cref="GetRequiredManifestResourceStream(Assembly, string)"/> finds it.
        /// </summary>
        /// <param name="resourceName">The full or partial manifest resource name.</param>
        /// <param name="encoding">The text encoding; UTF-8 by default. A byte order mark in the resource takes precedence.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The resource's content as text.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="assembly"/> or <paramref name="resourceName"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">No resource, or more than one, matches <paramref name="resourceName"/>.</exception>
        public async Task<string> ReadManifestResourceAsStringAsync(
            string resourceName,
            Encoding? encoding = null,
            CancellationToken cancellationToken = default)
        {
            using var stream = assembly.GetRequiredManifestResourceStream(resourceName);
            using var reader = new StreamReader(stream, encoding ?? Encoding.UTF8);
#if NET
            return await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
#else
            cancellationToken.ThrowIfCancellationRequested();
            return await reader.ReadToEndAsync().ConfigureAwait(false);
#endif
        }
    }
}