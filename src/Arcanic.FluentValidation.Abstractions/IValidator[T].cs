using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation;

/// <summary>
/// Validates instances of <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of object to validate.</typeparam>
public interface IValidator<in T> : IValidator
{
    /// <summary>
    /// Validates the specified instance.
    /// </summary>
    /// <param name="instance">The instance to validate.</param>
    /// <returns>The result of the validation.</returns>
    ValidationResult Validate(T instance);

    /// <summary>
    /// Asynchronously validates the specified instance.
    /// </summary>
    /// <param name="instance">The instance to validate.</param>
    /// <param name="cancellation">A token to cancel the validation.</param>
    /// <returns>A task whose result is the result of the validation.</returns>
    Task<ValidationResult> ValidateAsync(T instance, CancellationToken cancellation = default);
}
