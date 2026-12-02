// ReSharper disable once CheckNamespace
namespace Microsoft.OpenApi.Models;

/// <summary>
/// Extension methods for <see cref="OpenApiParameter"/> collections.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class OpenApiParameterExtensions
{
    /// <param name="parameters">The collection of <see cref="OpenApiParameter"/> to check.</param>
    extension(IList<OpenApiParameter> parameters)
    {
        /// <summary>
        /// Determines whether any parameter in the collection has a UUID format type.
        /// </summary>
        /// <returns>True if any parameter has UUID format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeUuid()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeUuid());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a byte format type.
        /// </summary>
        /// <returns>True if any parameter has byte format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeByte()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeByte());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a date format type.
        /// </summary>
        /// <returns>True if any parameter has date format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeDate()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeDate());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a date-time format type.
        /// </summary>
        /// <returns>True if any parameter has date-time format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeDateTime()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeDateTime());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a time format type.
        /// </summary>
        /// <returns>True if any parameter has time format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeTime()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeTime());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a timestamp format type.
        /// </summary>
        /// <returns>True if any parameter has timestamp format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeTimestamp()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeTimestamp());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has an int32 format type.
        /// </summary>
        /// <returns>True if any parameter has int32 format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeInt32()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeInt32());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has an int64 format type.
        /// </summary>
        /// <returns>True if any parameter has int64 format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeInt64()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeInt64());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has an email format type.
        /// </summary>
        /// <returns>True if any parameter has email format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeEmail()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeEmail());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a URI format type.
        /// </summary>
        /// <returns>True if any parameter has URI format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeUri()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.Any(x => x.Schema.IsFormatTypeUri());
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a format type that maps to a type in the System namespace.
        /// This includes UUID, date, date-time, time, timestamp, and URI format types.
        /// </summary>
        /// <returns>True if any parameter has a System namespace format type; otherwise, false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public bool HasFormatTypeFromSystemNamespace()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters.HasFormatTypeUuid() ||
                   parameters.HasFormatTypeDate() ||
                   parameters.HasFormatTypeDateTime() ||
                   parameters.HasFormatTypeTime() ||
                   parameters.HasFormatTypeTimestamp() ||
                   parameters.HasFormatTypeUri();
        }

        /// <summary>
        /// Determines whether any parameter in the collection has a format type that maps to a type in the System.ComponentModel.DataAnnotations namespace.
        /// This includes email and URI format types.
        /// </summary>
        /// <returns>True if any parameter has a DataAnnotations namespace format type; otherwise, false.</returns>
        public bool HasFormatTypeFromDataAnnotationsNamespace()
            => parameters.HasFormatTypeEmail() ||
               parameters.HasFormatTypeUri();

        /// <summary>
        /// Retrieves all parameters from the collection that are located in the route (path).
        /// </summary>
        /// <returns>A list of parameters that are path parameters.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public List<OpenApiParameter> GetAllFromRoute()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters
                .Where(x => x.In == ParameterLocation.Path)
                .ToList();
        }

        /// <summary>
        /// Retrieves all parameters from the collection that are located in the header.
        /// </summary>
        /// <returns>A list of parameters that are header parameters.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public List<OpenApiParameter> GetAllFromHeader()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters
                .Where(x => x.In == ParameterLocation.Header)
                .ToList();
        }

        /// <summary>
        /// Retrieves all parameters from the collection that are located in the query string.
        /// </summary>
        /// <returns>A list of parameters that are query parameters.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="parameters"/> is null.</exception>
        public List<OpenApiParameter> GetAllFromQuery()
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return parameters
                .Where(x => x.In == ParameterLocation.Query)
                .ToList();
        }
    }
}