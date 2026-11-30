using Microsoft.Extensions.DependencyInjection;

namespace Arcanic.FluentValidation.Configuration;

/// <summary>
/// Configures how validators are registered in the dependency injection container.
/// </summary>
public class ArcanicFluentValidationConfiguration
{
    /// <summary>
    /// Gets or sets the lifetime of the registered validators. Defaults to <see cref="ServiceLifetime.Scoped"/>.
    /// </summary>
    /// <remarks>
    /// Validators are stateless and thread-safe once built, so <see cref="ServiceLifetime.Singleton"/> is the most efficient choice
    /// when they don't depend on scoped services.
    /// </remarks>
    public ServiceLifetime ValidatorLifetime { get; set; } = ServiceLifetime.Scoped;

    /// <summary>
    /// Gets or sets a value indicating whether assembly scanning also registers internal validator classes. Defaults to <see langword="false"/>.
    /// </summary>
    public bool IncludeInternalTypes { get; set; }

    /// <summary>
    /// Checks that the configuration is valid.
    /// </summary>
    /// <exception cref="InvalidOperationException">The configuration is not valid.</exception>
    public void Validate()
    {
        if (!Enum.IsDefined(ValidatorLifetime))
        {
            throw new InvalidOperationException($"'{ValidatorLifetime}' is not a valid validator lifetime.");
        }
    }
}
