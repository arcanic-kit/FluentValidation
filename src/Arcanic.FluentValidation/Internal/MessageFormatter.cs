using System.Text;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Replaces the placeholders of a message template, such as <c>{PropertyName}</c> or <c>{ComparisonValue:N2}</c>, with their values.
/// </summary>
public class MessageFormatter
{
    /// <summary>
    /// The name of the placeholder that holds the display name of the property.
    /// </summary>
    public const string PropertyName = "PropertyName";

    /// <summary>
    /// The name of the placeholder that holds the value of the property.
    /// </summary>
    public const string PropertyValue = "PropertyValue";

    /// <summary>
    /// The name of the placeholder that holds the full path of the property.
    /// </summary>
    public const string PropertyPath = "PropertyPath";

    private readonly Dictionary<string, object?> _placeholderValues = new(4);

    /// <summary>
    /// Gets the placeholder values added so far.
    /// </summary>
    public Dictionary<string, object?> PlaceholderValues => _placeholderValues;

    /// <summary>
    /// Adds or replaces a placeholder value.
    /// </summary>
    /// <param name="name">The placeholder name, without braces.</param>
    /// <param name="value">The value.</param>
    /// <returns>This formatter.</returns>
    public MessageFormatter AppendArgument(string name, object? value)
    {
        ArgumentNullException.ThrowIfNull(name);

        _placeholderValues[name] = value;

        return this;
    }

    /// <summary>
    /// Sets the <c>{PropertyName}</c> placeholder.
    /// </summary>
    /// <param name="name">The display name of the property.</param>
    /// <returns>This formatter.</returns>
    public MessageFormatter AppendPropertyName(string? name) => AppendArgument(PropertyName, name);

    /// <summary>
    /// Sets the <c>{PropertyValue}</c> placeholder.
    /// </summary>
    /// <param name="value">The value of the property.</param>
    /// <returns>This formatter.</returns>
    public MessageFormatter AppendPropertyValue(object? value) => AppendArgument(PropertyValue, value);

    /// <summary>
    /// Removes every placeholder value.
    /// </summary>
    public void Reset() => _placeholderValues.Clear();

    /// <summary>
    /// Builds a message by replacing each <c>{Name}</c> or <c>{Name:format}</c> placeholder of the template with its value.
    /// Placeholders without a value are left unchanged.
    /// </summary>
    /// <param name="messageTemplate">The message template.</param>
    /// <returns>The formatted message.</returns>
    public virtual string BuildMessage(string messageTemplate)
    {
        ArgumentNullException.ThrowIfNull(messageTemplate);

        if (messageTemplate.IndexOf('{') < 0)
        {
            return messageTemplate;
        }

        var builder = new StringBuilder(messageTemplate.Length + 32);
        var position = 0;

        while (position < messageTemplate.Length)
        {
            var open = messageTemplate.IndexOf('{', position);
            if (open < 0)
            {
                break;
            }

            var close = messageTemplate.IndexOf('}', open + 1);
            if (close < 0)
            {
                break;
            }

            // A nested opening brace means the first one is literal text: restart from the inner brace.
            var nestedOpen = messageTemplate.IndexOf('{', open + 1, close - open - 1);
            if (nestedOpen >= 0)
            {
                builder.Append(messageTemplate, position, nestedOpen - position);
                position = nestedOpen;
                continue;
            }

            builder.Append(messageTemplate, position, open - position);

            var placeholder = messageTemplate.AsSpan(open + 1, close - open - 1);
            var separator = placeholder.IndexOf(':');
            var key = separator < 0 ? placeholder.ToString() : placeholder[..separator].ToString();
            var format = separator < 0 ? null : placeholder[(separator + 1)..].ToString();

            if (key.Length > 0 && _placeholderValues.TryGetValue(key, out var value))
            {
                builder.Append(FormatValue(value, format));
            }
            else
            {
                builder.Append(messageTemplate, open, close - open + 1);
            }

            position = close + 1;
        }

        builder.Append(messageTemplate, position, messageTemplate.Length - position);

        return builder.ToString();
    }

    /// <summary>
    /// Converts a placeholder value to text.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="format">The format given after the colon of the placeholder, if any.</param>
    /// <returns>The value as text, or an empty string for <see langword="null"/>.</returns>
    protected virtual string FormatValue(object? value, string? format) => value switch
    {
        null => string.Empty,
        IFormattable formattable when format is not null => formattable.ToString(format, null),
        _ => value.ToString() ?? string.Empty,
    };
}
