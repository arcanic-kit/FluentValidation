using Arcanic.FluentValidation.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arcanic.FluentValidation;

/// <summary>
/// Provides extension methods for <see cref="IServiceCollection"/> to register Arcanic FluentValidation services.
/// </summary>
public static class ArcanicFluentValidationServiceCollectionExtensions
{
    /// <summary>
    /// Starts registering validators with the default configuration (scoped validators, public classes only).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>A builder to register validators, for example with <c>AddValidatorsFromAssembly</c>.</returns>
    public static DefaultArcanicFluentValidationBuilder AddArcanicFluentValidation(this IServiceCollection services) =>
        services.AddArcanicFluentValidation(new ArcanicFluentValidationConfiguration());

    /// <summary>
    /// Starts registering validators with a custom configuration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Configures the registration.</param>
    /// <returns>A builder to register validators.</returns>
    public static DefaultArcanicFluentValidationBuilder AddArcanicFluentValidation(this IServiceCollection services, Action<ArcanicFluentValidationConfiguration> configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var serviceConfig = new ArcanicFluentValidationConfiguration();
        configuration.Invoke(serviceConfig);

        return services.AddArcanicFluentValidation(serviceConfig);
    }

    /// <summary>
    /// Starts registering validators with the specified configuration instance.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The registration configuration.</param>
    /// <returns>A builder to register validators.</returns>
    public static DefaultArcanicFluentValidationBuilder AddArcanicFluentValidation(this IServiceCollection services, ArcanicFluentValidationConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);

        return new DefaultArcanicFluentValidationBuilder(services, configuration);
    }
}
