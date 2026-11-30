namespace Arcanic.FluentValidation.Testing;

/// <summary>
/// Entry points of the test helpers: validate an object and get a result with assertion methods.
/// </summary>
/// <example>
/// <code>
/// var result = new CustomerValidator().TestValidate(new Customer { Name = "" });
///
/// result.ShouldHaveValidationErrorFor(x =&gt; x.Name)
///       .WithErrorCode("NotEmptyValidator")
///       .Only();
/// </code>
/// </example>
public static class ValidationTestExtensions
{
    /// <summary>
    /// Validates an object and returns a result with assertion methods.
    /// </summary>
    /// <typeparam name="T">The type of object to validate.</typeparam>
    /// <param name="validator">The validator under test.</param>
    /// <param name="objectToTest">The object to validate.</param>
    /// <param name="options">Configures the validation, for example to run specific rule sets. Optional.</param>
    /// <returns>The validation result.</returns>
    public static TestValidationResult<T> TestValidate<T>(this IValidator<T> validator, T objectToTest, Action<ValidationStrategy<T>>? options = null)
    {
        ArgumentNullException.ThrowIfNull(validator);

        var result = validator.Validate(objectToTest, options ?? (_ => { }));

        return new TestValidationResult<T>(result);
    }

    /// <summary>
    /// Asynchronously validates an object and returns a result with assertion methods. Use it for validators with asynchronous rules.
    /// </summary>
    /// <typeparam name="T">The type of object to validate.</typeparam>
    /// <param name="validator">The validator under test.</param>
    /// <param name="objectToTest">The object to validate.</param>
    /// <param name="options">Configures the validation, for example to run specific rule sets. Optional.</param>
    /// <param name="cancellation">A token to cancel the validation.</param>
    /// <returns>A task whose result is the validation result.</returns>
    public static async Task<TestValidationResult<T>> TestValidateAsync<T>(this IValidator<T> validator, T objectToTest, Action<ValidationStrategy<T>>? options = null, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(validator);

        var result = await validator.ValidateAsync(objectToTest, options ?? (_ => { }), cancellation).ConfigureAwait(false);

        return new TestValidationResult<T>(result);
    }
}
