// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/> to auto-register and validate service registrations.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ServiceCollectionExtensions
{
    /// <param name="services">The service collection.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Automatically registers services by matching interfaces from one assembly with implementations from another.
        /// </summary>
        /// <param name="interfaceAssembly">The assembly containing service interfaces.</param>
        /// <param name="implementationAssembly">The assembly containing service implementations.</param>
        /// <remarks>
        /// This method scans both assemblies and registers each interface with its matching implementation as a transient service.
        /// Only the first matching implementation for each interface is registered.
        /// </remarks>
        public void AutoRegistrateServices(
            Assembly interfaceAssembly,
            Assembly implementationAssembly)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(interfaceAssembly);
            ArgumentNullException.ThrowIfNull(implementationAssembly);

            var implementationInterfaces = interfaceAssembly
                .DefinedTypes
                .Where(x => x.IsInterface)
                .ToArray();

            var implementationTypes = implementationAssembly
                .DefinedTypes
                .ToArray();

            // Build a lookup keyed by interface FullName to avoid an O(interfaces × types) double loop.
            var implementationLookup = implementationTypes
                .SelectMany(t => t.GetInterfaces(), (t, i) => (InterfaceName: i.FullName, Type: t))
                .Where(x => x.InterfaceName is not null)
                .ToLookup(x => x.InterfaceName!, x => x.Type, StringComparer.Ordinal);

            foreach (var implementationInterface in implementationInterfaces)
            {
                var matchingType = implementationLookup[implementationInterface.FullName ?? string.Empty].FirstOrDefault();
                if (matchingType is null)
                {
                    continue;
                }

                if (!IsImplementationTypeRegistered(services, matchingType))
                {
                    services.AddTransient(implementationInterface, matchingType);
                }
            }
        }

        /// <summary>
        /// Validates that all interfaces in the specified assembly have been registered in the service collection.
        /// </summary>
        /// <param name="apiAssembly">The assembly containing interfaces to validate.</param>
        /// <exception cref="ItemNotFoundException">Thrown when one or more interfaces are not registered in the service collection.</exception>
        public void ValidateServiceRegistrations(Assembly apiAssembly)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(apiAssembly);

            var registeredServiceTypes = new HashSet<Type>(services.Select(x => x.ServiceType));

            var notRegistered = apiAssembly
                .DefinedTypes
                .Where(x => x.IsInterface)
                .Where(typeInfo => !registeredServiceTypes.Contains(typeInfo))
                .ToList();

            if (notRegistered.Count <= 0)
            {
                return;
            }

            var missingRegistrations = notRegistered
                .Select(typeInfo => typeInfo.Name)
                .ToArray();
            throw new ItemNotFoundException($"Missing registrations for {apiAssembly.GetName().Name}: {string.Join(", ", missingRegistrations)}");
        }
    }

    private static bool IsImplementationTypeRegistered(
        IServiceCollection services,
        Type type)
        => services.Any(item => item.ImplementationType == type);
}