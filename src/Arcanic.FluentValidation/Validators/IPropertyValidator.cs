namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// A validator that checks one property value.
/// </summary>
public interface IPropertyValidator
{
    /// <summary>
    /// Gets the name of the validator. It is the default error code and the key of its default message.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the default message template.
    /// </summary>
    /// <param name="errorCode">The error code of the failure, used to look up a message specific to that code before the default one.</param>
    /// <returns>The message template.</returns>
    string GetDefaultMessageTemplate(string errorCode);
}

/// <summary>
/// A synchronous validator for a property of type <typeparamref name="TProperty"/> on an object of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public interface IPropertyValidator<T, in TProperty> : IPropertyValidator
{
    /// <summary>
    /// Validates a property value.
    /// </summary>
    /// <param name="context">The validation context. Use its <see cref="ValidationContext{T}.MessageFormatter"/> to add placeholder values.</param>
    /// <param name="value">The property value.</param>
    /// <returns><see langword="true"/> if the value is valid; otherwise <see langword="false"/>.</returns>
    bool IsValid(ValidationContext<T> context, TProperty value);
}

/// <summary>
/// An asynchronous validator for a property of type <typeparamref name="TProperty"/> on an object of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public interface IAsyncPropertyValidator<T, in TProperty> : IPropertyValidator
{
    /// <summary>
    /// Asynchronously validates a property value.
    /// </summary>
    /// <param name="context">The validation context. Use its <see cref="ValidationContext{T}.MessageFormatter"/> to add placeholder values.</param>
    /// <param name="value">The property value.</param>
    /// <param name="cancellation">A token to cancel the validation.</param>
    /// <returns>A task whose result is <see langword="true"/> if the value is valid; otherwise <see langword="false"/>.</returns>
    Task<bool> IsValidAsync(ValidationContext<T> context, TProperty value, CancellationToken cancellation);
}
