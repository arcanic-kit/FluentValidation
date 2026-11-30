using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation;

/// <summary>
/// Validates objects without knowing their type at compile time.
/// </summary>
public interface IValidator
{
    /// <summary>
    /// Validates the instance described by the specified context.
    /// </summary>
    /// <param name="context">The validation context that holds the instance to validate.</param>
    /// <returns>The result of the validation.</returns>
    ValidationResult Validate(IValidationContext context);

    /// <summary>
    /// Asynchronously validates the instance described by the specified context.
    /// </summary>
    /// <param name="context">The validation context that holds the instance to validate.</param>
    /// <param name="cancellation">A token to cancel the validation.</param>
    /// <returns>A task whose result is the result of the validation.</returns>
    Task<ValidationResult> ValidateAsync(IValidationContext context, CancellationToken cancellation = default);

    /// <summary>
    /// Determines whether this validator can validate instances of the specified type.
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <returns><see langword="true"/> if instances of <paramref name="type"/> can be validated; otherwise <see langword="false"/>.</returns>
    bool CanValidateInstancesOfType(Type type);
}
