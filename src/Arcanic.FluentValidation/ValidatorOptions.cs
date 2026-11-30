namespace Arcanic.FluentValidation;

/// <summary>
/// Provides access to the global configuration that applies to every validator.
/// </summary>
public static class ValidatorOptions
{
    /// <summary>
    /// Gets the global validator configuration. Change it once at application startup, before any validation runs.
    /// </summary>
    public static ValidatorConfiguration Global { get; } = new();
}
