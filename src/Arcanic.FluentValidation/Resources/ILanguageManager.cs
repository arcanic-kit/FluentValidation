using System.Globalization;

namespace Arcanic.FluentValidation.Resources;

/// <summary>
/// Looks up the default error message templates of the built-in validators, by key and culture.
/// </summary>
public interface ILanguageManager
{
    /// <summary>
    /// Gets or sets a value indicating whether localization is enabled. When disabled, English messages are always used.
    /// </summary>
    bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the culture to use instead of <see cref="CultureInfo.CurrentUICulture"/>. <see langword="null"/> uses the current UI culture.
    /// </summary>
    CultureInfo? Culture { get; set; }

    /// <summary>
    /// Gets the message template for a key, such as a validator name (<c>NotEmptyValidator</c>) or an error code.
    /// </summary>
    /// <param name="key">The message key.</param>
    /// <param name="culture">The culture of the message. <see langword="null"/> uses <see cref="Culture"/>, then the current UI culture.</param>
    /// <returns>The message template, or <see langword="null"/> if no message exists for the key.</returns>
    string? GetString(string key, CultureInfo? culture = null);
}
