using System.Collections.Concurrent;
using System.Globalization;
using Arcanic.FluentValidation.Resources.Languages;

namespace Arcanic.FluentValidation.Resources;

/// <summary>
/// The default language manager. It resolves a message for the requested culture, then its parent cultures, then English.
/// Translations added with <see cref="AddTranslation"/> take precedence over the built-in messages.
/// </summary>
public class LanguageManager : ILanguageManager
{
    private const string EnglishCultureName = "en";

    private readonly ConcurrentDictionary<(string Culture, string Key), string> _translations = new();

    /// <inheritdoc />
    public bool Enabled { get; set; } = true;

    /// <inheritdoc />
    public CultureInfo? Culture { get; set; }

    /// <summary>
    /// Adds or replaces the message of a key for a culture.
    /// </summary>
    /// <param name="culture">The culture name, for example <c>en</c> or <c>fr-CA</c>.</param>
    /// <param name="key">The message key, such as a validator name or an error code.</param>
    /// <param name="message">The message template.</param>
    public void AddTranslation(string culture, string key, string message)
    {
        ArgumentException.ThrowIfNullOrEmpty(culture);
        ArgumentException.ThrowIfNullOrEmpty(key);
        ArgumentNullException.ThrowIfNull(message);

        _translations[(culture, key)] = message;
    }

    /// <summary>
    /// Removes every translation added with <see cref="AddTranslation"/>.
    /// </summary>
    public void Clear() => _translations.Clear();

    /// <inheritdoc />
    public virtual string? GetString(string key, CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (Enabled)
        {
            culture ??= Culture ?? CultureInfo.CurrentUICulture;

            for (var current = culture; !string.IsNullOrEmpty(current.Name); current = current.Parent)
            {
                var message = Resolve(current.Name, key);
                if (message is not null)
                {
                    return message;
                }
            }
        }

        return Resolve(EnglishCultureName, key);
    }

    /// <summary>
    /// Gets a built-in message for a culture.
    /// </summary>
    /// <param name="culture">The culture name.</param>
    /// <param name="key">The message key.</param>
    /// <returns>The message, or <see langword="null"/> if the culture or key is unknown.</returns>
    protected virtual string? GetBuiltInTranslation(string culture, string key) => culture switch
    {
        EnglishCultureName => EnglishLanguage.GetTranslation(key),
        _ => null,
    };

    private string? Resolve(string culture, string key) =>
        _translations.TryGetValue((culture, key), out var message) ? message : GetBuiltInTranslation(culture, key);
}
