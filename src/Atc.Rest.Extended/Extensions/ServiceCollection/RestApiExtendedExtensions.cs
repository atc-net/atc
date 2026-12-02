// ReSharper disable InvertIf
// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for adding REST API services with extended features to the service collection.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class RestApiExtendedExtensions
{
    /// <param name="services">The <see cref="IServiceCollection"/> instance.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds REST API services with default extended options.
        /// </summary>
        /// <typeparam name="TStartup">The startup type used to locate API resources.</typeparam>
        /// <returns>The <see cref="IServiceCollection"/> instance for method chaining.</returns>
        public IServiceCollection AddRestApi<TStartup>()
            => services.AddRestApi<TStartup>(mvc => { }, new RestApiExtendedOptions());

        /// <summary>
        /// Adds REST API services with custom extended options and configuration.
        /// </summary>
        /// <typeparam name="TStartup">The startup type used to locate API resources.</typeparam>
        /// <param name="restApiOptions">The REST API extended options.</param>
        /// <param name="configuration">The application configuration for binding authorization settings.</param>
        /// <returns>The <see cref="IServiceCollection"/> instance for method chaining.</returns>
        public IServiceCollection AddRestApi<TStartup>(
            RestApiExtendedOptions restApiOptions,
            IConfiguration configuration)
            => services.AddRestApi<TStartup>(mvc => { }, restApiOptions, configuration);

        /// <summary>
        /// Adds REST API services with custom extended options, configuration, and MVC builder setup action.
        /// Configures API versioning, OpenAPI/Swagger, FluentValidation, and JWT authentication as specified in options.
        /// </summary>
        /// <typeparam name="TStartup">The startup type used to locate API resources.</typeparam>
        /// <param name="setupMvcAction">Action to configure the MVC builder.</param>
        /// <param name="restApiOptions">The REST API extended options.</param>
        /// <param name="configuration">The application configuration for binding authorization settings.</param>
        /// <returns>The <see cref="IServiceCollection"/> instance for method chaining.</returns>
        public IServiceCollection AddRestApi<TStartup>(
            Action<IMvcBuilder> setupMvcAction,
            RestApiExtendedOptions restApiOptions,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(setupMvcAction);
            ArgumentNullException.ThrowIfNull(restApiOptions);
            ArgumentNullException.ThrowIfNull(configuration);

            services.AddSingleton(restApiOptions);
            services.AddSingleton<RestApiOptions>(restApiOptions);

            if (restApiOptions.UseApiVersioning)
            {
                services.ConfigureOptions<ConfigureApiVersioningOptions>();
                services
                    .AddApiVersioning(options =>
                    {
                        options.DefaultApiVersion = new ApiVersion(1, 0);
                        options.AssumeDefaultVersionWhenUnspecified = true;
                        options.ReportApiVersions = true;
                    })
                    .AddApiExplorer(options =>
                    {
                        options.GroupNameFormat = "'v'VV";
                        options.SubstituteApiVersionInUrl = true;
                    });
            }

            if (restApiOptions.UseOpenApiSpec)
            {
                services.ConfigureOptions<ConfigureSwaggerOptions>();
                services.AddSwaggerGen();
            }

            services.AddRestApi<TStartup>(setupMvcAction, restApiOptions);

            if (restApiOptions.UseFluentValidation)
            {
                services.AddFluentValidation<TStartup>(restApiOptions.UseAutoRegistrateServices, restApiOptions.AssemblyPairs);
            }

            if (restApiOptions.Authorization is not null)
            {
                configuration.Bind(Atc.Rest.Options.AuthorizationOptions.ConfigurationSectionName, restApiOptions.Authorization);
                services.ConfigureOptions<ConfigureAuthorizationOptions>();
                services
                    .AddAuthentication()
                    .AddJwtBearer();
            }

            return services;
        }
    }
}