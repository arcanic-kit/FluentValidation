using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation;

/// <summary>
/// Validation entry points with options, as extension methods of <see cref="IValidator{T}"/>.
/// </summary>
public static class ValidatorExtensions
{
    /// <summary>
    /// Validates an instance with options, for example to run specific rule sets or properties.
    /// </summary>
    /// <typeparam name="T">The type of object to validate.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="instance">The instance to validate.</param>
    /// <param name="options">Configures the validation.</param>
    /// <returns>The result of the validation.</returns>
    /// <example>
    /// <code>
    /// validator.Validate(customer, options =&gt; options.IncludeRuleSets("Create").IncludeProperties(x =&gt; x.Name));
    /// </code>
    /// </example>
    public static ValidationResult Validate<T>(this IValidator<T> validator, T instance, Action<ValidationStrategy<T>> options)
    {
        ArgumentNullException.ThrowIfNull(validator);

        return validator.Validate((IValidationContext)ValidationContext<T>.CreateWithOptions(instance, options));
    }

    /// <summary>
    /// Asynchronously validates an instance with options, for example to run specific rule sets or properties.
    /// </summary>
    /// <typeparam name="T">The type of object to validate.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="instance">The instance to validate.</param>
    /// <param name="options">Configures the validation.</param>
    /// <param name="cancellation">A token to cancel the validation.</param>
    /// <returns>A task whose result is the result of the validation.</returns>
    public static Task<ValidationResult> ValidateAsync<T>(this IValidator<T> validator, T instance, Action<ValidationStrategy<T>> options, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(validator);

        return validator.ValidateAsync((IValidationContext)ValidationContext<T>.CreateWithOptions(instance, options), cancellation);
    }

    /// <summary>
    /// Validates an instance and throws a <see cref="ValidationException"/> if validation fails.
    /// </summary>
    /// <typeparam name="T">The type of object to validate.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="instance">The instance to validate.</param>
    /// <exception cref="ValidationException">The instance is not valid.</exception>
    public static void ValidateAndThrow<T>(this IValidator<T> validator, T instance)
    {
        var result = validator.Validate(instance, options => options.ThrowOnFailures());

        // Validators that don't derive from AbstractValidator may ignore ThrowOnFailures.
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }

    /// <summary>
    /// Asynchronously validates an instance and throws a <see cref="ValidationException"/> if validation fails.
    /// </summary>
    /// <typeparam name="T">The type of object to validate.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="instance">The instance to validate.</param>
    /// <param name="cancellation">A token to cancel the validation.</param>
    /// <returns>A task that completes when validation succeeds.</returns>
    /// <exception cref="ValidationException">The instance is not valid.</exception>
    public static async Task ValidateAndThrowAsync<T>(this IValidator<T> validator, T instance, CancellationToken cancellation = default)
    {
        var result = await validator.ValidateAsync(instance, options => options.ThrowOnFailures(), cancellation).ConfigureAwait(false);

        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }
}
