using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation.Testing;

/// <summary>
/// The exception thrown when a test assertion on a validation result fails.
/// </summary>
public class ValidationTestException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationTestException"/> class.
    /// </summary>
    /// <param name="message">The description of the failed assertion.</param>
    public ValidationTestException(string message)
        : this(message, [])
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationTestException"/> class with the failures involved in the assertion.
    /// </summary>
    /// <param name="message">The description of the failed assertion.</param>
    /// <param name="errors">The failures involved.</param>
    public ValidationTestException(string message, IReadOnlyList<ValidationFailure> errors)
        : base(message)
    {
        Errors = errors ?? [];
    }

    /// <summary>
    /// Gets the failures involved in the failed assertion.
    /// </summary>
    public IReadOnlyList<ValidationFailure> Errors { get; }
}
