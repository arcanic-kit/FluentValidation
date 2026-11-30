using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation;

/// <summary>
/// The exception thrown when validation fails and the caller asked for an exception, for example with <c>ValidateAndThrow</c>.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a message and no failures.
    /// </summary>
    /// <param name="message">The exception message.</param>
    public ValidationException(string message)
        : this(message, [])
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a message and the failures that caused it.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errors">The validation failures.</param>
    public ValidationException(string message, IEnumerable<ValidationFailure> errors)
        : base(message)
    {
        ArgumentNullException.ThrowIfNull(errors);

        Errors = errors.ToList();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a message, optionally followed by the default
    /// description of the failures.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errors">The validation failures.</param>
    /// <param name="appendDefaultMessage">Whether to append the description of every failure to <paramref name="message"/>.</param>
    public ValidationException(string message, IEnumerable<ValidationFailure> errors, bool appendDefaultMessage)
        : this(appendDefaultMessage ? $"{message} {BuildErrorMessage(errors)}" : message, errors)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class whose message describes every failure.
    /// </summary>
    /// <param name="errors">The validation failures.</param>
    public ValidationException(IEnumerable<ValidationFailure> errors)
        : this(BuildErrorMessage(errors), errors)
    {
    }

    /// <summary>
    /// Gets the validation failures.
    /// </summary>
    public IEnumerable<ValidationFailure> Errors { get; }

    private static string BuildErrorMessage(IEnumerable<ValidationFailure> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        var lines = errors.Select(failure =>
            $"{Environment.NewLine} -- {failure.PropertyName}: {failure.ErrorMessage} Severity: {failure.Severity}");

        return "Validation failed: " + string.Concat(lines);
    }
}
