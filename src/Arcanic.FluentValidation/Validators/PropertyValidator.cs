namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Base class for synchronous property validators. Derive from it to write a reusable custom validator.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public abstract class PropertyValidator<T, TProperty> : IPropertyValidator<T, TProperty>
{
    /// <inheritdoc />
    public abstract string Name { get; }

    /// <inheritdoc />
    public virtual string GetDefaultMessageTemplate(string errorCode) => Localized(errorCode, Name);

    /// <inheritdoc />
    public abstract bool IsValid(ValidationContext<T> context, TProperty value);

    /// <summary>
    /// Looks up a message with the language manager: first the message of the error code, then the message of the fallback key.
    /// </summary>
    /// <param name="errorCode">The error code of the failure.</param>
    /// <param name="fallbackKey">The key to use when the error code has no message, usually the validator name.</param>
    /// <returns>The message template, or an empty string if neither key has a message.</returns>
    protected string Localized(string errorCode, string fallbackKey) => ValidatorMessages.Resolve(errorCode, fallbackKey);
}

/// <summary>
/// Base class for asynchronous property validators. Derive from it to write a reusable custom validator that needs I/O.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public abstract class AsyncPropertyValidator<T, TProperty> : IAsyncPropertyValidator<T, TProperty>
{
    /// <inheritdoc />
    public abstract string Name { get; }

    /// <inheritdoc />
    public virtual string GetDefaultMessageTemplate(string errorCode) => Localized(errorCode, Name);

    /// <inheritdoc />
    public abstract Task<bool> IsValidAsync(ValidationContext<T> context, TProperty value, CancellationToken cancellation);

    /// <summary>
    /// Looks up a message with the language manager: first the message of the error code, then the message of the fallback key.
    /// </summary>
    /// <param name="errorCode">The error code of the failure.</param>
    /// <param name="fallbackKey">The key to use when the error code has no message, usually the validator name.</param>
    /// <returns>The message template, or an empty string if neither key has a message.</returns>
    protected string Localized(string errorCode, string fallbackKey) => ValidatorMessages.Resolve(errorCode, fallbackKey);
}

/// <summary>
/// Resolves default messages through the global language manager.
/// </summary>
internal static class ValidatorMessages
{
    public static string Resolve(string? errorCode, string fallbackKey)
    {
        var languageManager = ValidatorOptions.Global.LanguageManager;

        if (!string.IsNullOrEmpty(errorCode))
        {
            var message = languageManager.GetString(errorCode);
            if (!string.IsNullOrEmpty(message))
            {
                return message;
            }
        }

        return languageManager.GetString(fallbackKey) ?? string.Empty;
    }
}
