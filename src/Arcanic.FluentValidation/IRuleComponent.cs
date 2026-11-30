using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

/// <summary>
/// A validator inside a rule, together with its options (message, error code, severity, state, conditions).
/// </summary>
public interface IRuleComponent
{
    /// <summary>
    /// Gets the property validator.
    /// </summary>
    IPropertyValidator Validator { get; }

    /// <summary>
    /// Gets the error code set with <c>WithErrorCode</c>, or <see langword="null"/> to use the default code.
    /// </summary>
    string? ErrorCode { get; }

    /// <summary>
    /// Gets a value indicating whether the component has a synchronous condition.
    /// </summary>
    bool HasCondition { get; }

    /// <summary>
    /// Gets a value indicating whether the component has an asynchronous condition.
    /// </summary>
    bool HasAsyncCondition { get; }

    /// <summary>
    /// Gets the error message template before placeholders are replaced: the custom message if one was set, otherwise the default message.
    /// </summary>
    /// <returns>The message template.</returns>
    string GetUnformattedErrorMessage();
}

/// <summary>
/// A validator inside a rule of a validator for <typeparamref name="T"/>, together with its options.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public interface IRuleComponent<T> : IRuleComponent
{
    /// <summary>
    /// Gets or sets the error code.
    /// </summary>
    new string? ErrorCode { get; set; }

    /// <summary>
    /// Gets or sets the function that computes the custom state of a failure from the context and the property value.
    /// </summary>
    Func<ValidationContext<T>, object?, object?>? CustomStateProvider { get; set; }

    /// <summary>
    /// Gets or sets the function that computes the severity of a failure from the context and the property value.
    /// </summary>
    Func<ValidationContext<T>, object?, Severity>? SeverityProvider { get; set; }

    /// <summary>
    /// Sets a custom message template. Placeholders such as <c>{PropertyName}</c> are replaced.
    /// </summary>
    /// <param name="errorMessage">The message template.</param>
    void SetErrorMessage(string errorMessage);

    /// <summary>
    /// Sets a function that builds the message template from the context and the property value. Placeholders in its result are replaced.
    /// </summary>
    /// <param name="errorFactory">The function that returns the message template.</param>
    void SetErrorMessage(Func<ValidationContext<T>, object?, string> errorFactory);

    /// <summary>
    /// Adds a synchronous condition. The component only runs when every condition returns <see langword="true"/>.
    /// </summary>
    /// <param name="condition">The condition.</param>
    void ApplyCondition(Func<ValidationContext<T>, bool> condition);

    /// <summary>
    /// Adds an asynchronous condition. The component only runs when every condition returns <see langword="true"/>.
    /// </summary>
    /// <param name="condition">The condition.</param>
    void ApplyAsyncCondition(Func<ValidationContext<T>, CancellationToken, Task<bool>> condition);
}
