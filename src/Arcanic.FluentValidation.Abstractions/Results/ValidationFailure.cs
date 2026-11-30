namespace Arcanic.FluentValidation.Results;

/// <summary>
/// Describes a single validation failure.
/// </summary>
public class ValidationFailure
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationFailure"/> class.
    /// </summary>
    public ValidationFailure()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationFailure"/> class.
    /// </summary>
    /// <param name="propertyName">The path of the property that failed validation.</param>
    /// <param name="errorMessage">The error message.</param>
    public ValidationFailure(string propertyName, string errorMessage)
        : this(propertyName, errorMessage, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationFailure"/> class.
    /// </summary>
    /// <param name="propertyName">The path of the property that failed validation.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <param name="attemptedValue">The value of the property that failed validation.</param>
    public ValidationFailure(string propertyName, string errorMessage, object? attemptedValue)
    {
        PropertyName = propertyName;
        ErrorMessage = errorMessage;
        AttemptedValue = attemptedValue;
    }

    /// <summary>
    /// Gets or sets the path of the property that failed validation, such as <c>Address.Line1</c> or <c>Orders[0].Total</c>.
    /// The path is empty when the failure applies to the validated object itself.
    /// </summary>
    public string PropertyName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the error message.
    /// </summary>
    public string ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value of the property that failed validation.
    /// </summary>
    public object? AttemptedValue { get; set; }

    /// <summary>
    /// Gets or sets custom state attached to the failure with <c>WithState</c>.
    /// </summary>
    public object? CustomState { get; set; }

    /// <summary>
    /// Gets or sets the severity of the failure. Defaults to <see cref="Severity.Error"/>.
    /// </summary>
    public Severity Severity { get; set; } = Severity.Error;

    /// <summary>
    /// Gets or sets the error code. Built-in validators use their name (for example <c>NotEmptyValidator</c>) unless a code is set with <c>WithErrorCode</c>.
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// Gets or sets the values that were substituted for the placeholders of the message template, such as <c>PropertyName</c> or <c>ComparisonValue</c>.
    /// </summary>
    public Dictionary<string, object?>? FormattedMessagePlaceholderValues { get; set; }

    /// <summary>
    /// Returns the error message.
    /// </summary>
    /// <returns>The error message.</returns>
    public override string ToString() => ErrorMessage;
}
