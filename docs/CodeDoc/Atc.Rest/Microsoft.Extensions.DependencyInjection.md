<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Microsoft.Extensions.DependencyInjection

<br />

## ApplicationInsightsExtensions
Extension methods for configuring Application Insights telemetry.

>```csharp
>public static class ApplicationInsightsExtensions
>```

### Static Methods

#### AddCallingIdentityTelemetryInitializer
>```csharp
>IServiceCollection AddCallingIdentityTelemetryInitializer(this IServiceCollection services)
>```
><b>Summary:</b> Registers telemetry initializers for enriching Application Insights telemetry with request context information.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`services`&nbsp;&nbsp;-&nbsp;&nbsp;The service collection.<br />
>
><b>Returns:</b> The service collection for method chaining.
>
><b>Remarks:</b> This method registers the following telemetry initializers: <list type="bullet"><item>`Microsoft.ApplicationInsights.Extensibility.CallingIdentityTelemetryInitializer` - Adds calling identity and request correlation IDs to telemetry.</item><item>`Microsoft.ApplicationInsights.Extensibility.Accept4xxResponseAsSuccessInitializer` - Treats certain 4xx responses (BadRequest, NotFound) as successful requests.</item></list>

<br />

## RestApiExtensions
Extension methods for configuring REST API services in the dependency injection container.

>```csharp
>public static class RestApiExtensions
>```

### Static Methods

#### AddRestApi
>```csharp
>IServiceCollection AddRestApi(this IServiceCollection services)
>```
><b>Summary:</b> Registers REST API services with default configuration options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`services`&nbsp;&nbsp;-&nbsp;&nbsp;The service collection.<br />
>
><b>Returns:</b> The service collection for method chaining.
#### AddRestApi
>```csharp
>IServiceCollection AddRestApi(this IServiceCollection services, RestApiOptions restApiOptions)
>```
><b>Summary:</b> Registers REST API services with the specified configuration options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`services`&nbsp;&nbsp;-&nbsp;&nbsp;The service collection.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`restApiOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The REST API configuration options.<br />
>
><b>Returns:</b> The service collection for method chaining.
#### AddRestApi
>```csharp
>IServiceCollection AddRestApi(this IServiceCollection services, Action<IMvcBuilder> setupMvcAction, RestApiOptions restApiOptions)
>```
><b>Summary:</b> Registers REST API services with custom MVC configuration and options.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`services`&nbsp;&nbsp;-&nbsp;&nbsp;The service collection.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`setupMvcAction`&nbsp;&nbsp;-&nbsp;&nbsp;Custom action to configure the MVC builder.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`restApiOptions`&nbsp;&nbsp;-&nbsp;&nbsp;The REST API configuration options.<br />
>
><b>Returns:</b> The service collection for method chaining.
>
><b>Remarks:</b> This method configures the following services: <list type="bullet"><item>HTTP context accessor and request context (if enabled)</item><item>API behavior options for model validation</item><item>Application Insights telemetry (if enabled)</item><item>Auto-registration of services from assembly pairs (if enabled)</item><item>Error handling exception filter (if enabled)</item><item>MVC controllers with JSON serialization options</item><item>Anonymous access for development mode (if enabled)</item></list>

<br />

## ServiceCollectionExtensions
Extension methods for `Microsoft.Extensions.DependencyInjection.IServiceCollection` to auto-register and validate service registrations.

>```csharp
>public static class ServiceCollectionExtensions
>```

### Static Methods

#### AutoRegistrateServices
>```csharp
>void AutoRegistrateServices(this IServiceCollection services, Assembly interfaceAssembly, Assembly implementationAssembly)
>```
><b>Summary:</b> Automatically registers services by matching interfaces from one assembly with implementations from another.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`services`&nbsp;&nbsp;-&nbsp;&nbsp;The service collection.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`interfaceAssembly`&nbsp;&nbsp;-&nbsp;&nbsp;The assembly containing service interfaces.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`implementationAssembly`&nbsp;&nbsp;-&nbsp;&nbsp;The assembly containing service implementations.<br />
>
><b>Remarks:</b> This method scans both assemblies and registers each interface with its matching implementation as a transient service. Only the first matching implementation for each interface is registered.
#### ValidateServiceRegistrations
>```csharp
>void ValidateServiceRegistrations(this IServiceCollection services, Assembly apiAssembly)
>```
><b>Summary:</b> Validates that all interfaces in the specified assembly have been registered in the service collection.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`services`&nbsp;&nbsp;-&nbsp;&nbsp;The service collection.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`apiAssembly`&nbsp;&nbsp;-&nbsp;&nbsp;The assembly containing interfaces to validate.<br />
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
