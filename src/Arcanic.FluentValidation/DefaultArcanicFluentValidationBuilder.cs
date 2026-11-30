using Arcanic.FluentValidation.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arcanic.FluentValidation;

/// <summary>
/// The default implementation of <see cref="IArcanicFluentValidationBuilder"/>.
/// </summary>
public class DefaultArcanicFluentValidationBuilder : IArcanicFluentValidationBuilder
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DefaultArcanicFluentValidationBuilder"/> class.
    /// </summary>
    /// <param name="services">The service collection to register validators in.</param>
    /// <param name="configuration">The registration configuration.</param>
    /// <exception cref="InvalidOperationException"><paramref name="configuration"/> is not valid.</exception>
    public DefaultArcanicFluentValidationBuilder(IServiceCollection services, ArcanicFluentValidationConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        configuration.Validate();

        Services = services;
        Configuration = configuration;
    }

    /// <inheritdoc />
    public IServiceCollection Services { get; }

    /// <inheritdoc />
    public ArcanicFluentValidationConfiguration Configuration { get; }
}
