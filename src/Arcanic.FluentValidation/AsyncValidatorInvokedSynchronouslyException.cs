namespace Arcanic.FluentValidation;

/// <summary>
/// The exception thrown when a validator that contains asynchronous rules or conditions is run with <c>Validate</c> instead of <c>ValidateAsync</c>.
/// </summary>
public class AsyncValidatorInvokedSynchronouslyException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AsyncValidatorInvokedSynchronouslyException"/> class.
    /// </summary>
    public AsyncValidatorInvokedSynchronouslyException()
        : this(null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AsyncValidatorInvokedSynchronouslyException"/> class for the specified validator type.
    /// </summary>
    /// <param name="validatorType">The type of the validator that contains asynchronous rules, if known.</param>
    public AsyncValidatorInvokedSynchronouslyException(Type? validatorType)
        : base(BuildMessage(validatorType))
    {
        ValidatorType = validatorType;
    }

    /// <summary>
    /// Gets the type of the validator that contains asynchronous rules, if known.
    /// </summary>
    public Type? ValidatorType { get; }

    private static string BuildMessage(Type? validatorType) => validatorType is null
        ? "The validator contains asynchronous rules but was invoked synchronously. Please call ValidateAsync rather than Validate."
        : $"Validator \"{validatorType.Name}\" contains asynchronous rules but was invoked synchronously. Please call ValidateAsync rather than Validate.";
}
