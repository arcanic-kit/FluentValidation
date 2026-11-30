using Arcanic.FluentValidation.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arcanic.FluentValidation;

/// <summary>
/// Registers validators in the dependency injection container. Returned by <c>AddArcanicFluentValidation</c>.
/// </summary>
public interface IArcanicFluentValidationBuilder
{
    /// <summary>
    /// Gets the service collection the validators are registered in.
    /// </summary>
    IServiceCollection Services { get; }

    /// <summary>
    /// Gets the registration configuration.
    /// </summary>
    ArcanicFluentValidationConfiguration Configuration { get; }
}
