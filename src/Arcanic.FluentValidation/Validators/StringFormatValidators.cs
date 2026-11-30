using System.Text.RegularExpressions;

namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Checks that a string matches a regular expression. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class RegularExpressionValidator<T> : PropertyValidator<T, string?>, IRegularExpressionValidator
{
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(2);

    private readonly Func<T, Regex> _regexFunc;

    /// <summary>
    /// Initializes a new instance of the <see cref="RegularExpressionValidator{T}"/> class.
    /// </summary>
    /// <param name="expression">The regular expression pattern.</param>
    /// <param name="options">The regular expression options.</param>
    public RegularExpressionValidator(string expression, RegexOptions options = RegexOptions.None)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var regex = new Regex(expression, options, MatchTimeout);
        Expression = expression;
        _regexFunc = _ => regex;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RegularExpressionValidator{T}"/> class.
    /// </summary>
    /// <param name="regex">The regular expression.</param>
    public RegularExpressionValidator(Regex regex)
    {
        ArgumentNullException.ThrowIfNull(regex);

        Expression = regex.ToString();
        _regexFunc = _ => regex;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RegularExpressionValidator{T}"/> class with a pattern computed from the validated object.
    /// </summary>
    /// <param name="expressionFunc">Computes the regular expression pattern.</param>
    /// <param name="options">The regular expression options.</param>
    public RegularExpressionValidator(Func<T, string> expressionFunc, RegexOptions options = RegexOptions.None)
    {
        ArgumentNullException.ThrowIfNull(expressionFunc);

        _regexFunc = instance => new Regex(expressionFunc(instance), options, MatchTimeout);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RegularExpressionValidator{T}"/> class with a regular expression computed from the validated object.
    /// </summary>
    /// <param name="regexFunc">Computes the regular expression.</param>
    public RegularExpressionValidator(Func<T, Regex> regexFunc)
    {
        ArgumentNullException.ThrowIfNull(regexFunc);

        _regexFunc = regexFunc;
    }

    /// <inheritdoc />
    public override string Name => "RegularExpressionValidator";

    /// <inheritdoc />
    public string? Expression { get; }

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, string? value)
    {
        if (value is null)
        {
            return true;
        }

        var regex = _regexFunc(context.InstanceToValidate);
        if (regex.IsMatch(value))
        {
            return true;
        }

        context.MessageFormatter.AppendArgument("RegularExpression", regex.ToString());
        return false;
    }
}

/// <summary>
/// Checks that a string looks like an email address: it contains exactly one <c>@</c>, which is neither the first nor the last character.
/// This is the same check as ASP.NET Core's <c>EmailAddressAttribute</c>; real validation requires sending an email. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class EmailValidator<T> : PropertyValidator<T, string?>, IEmailValidator
{
    /// <inheritdoc />
    public override string Name => "EmailValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, string? value)
    {
        if (value is null)
        {
            return true;
        }

        var at = value.IndexOf('@');

        return at > 0 && at < value.Length - 1 && at == value.LastIndexOf('@');
    }
}

/// <summary>
/// Checks that a string is a credit card number that passes the Luhn checksum. Spaces and dashes are ignored. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class CreditCardValidator<T> : PropertyValidator<T, string?>
{
    /// <inheritdoc />
    public override string Name => "CreditCardValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, string? value)
    {
        if (value is null)
        {
            return true;
        }

        var sum = 0;
        var doubleDigit = false;

        for (var i = value.Length - 1; i >= 0; i--)
        {
            var character = value[i];
            if (character is ' ' or '-')
            {
                continue;
            }

            if (!char.IsAsciiDigit(character))
            {
                return false;
            }

            var digit = character - '0';
            if (doubleDigit)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            doubleDigit = !doubleDigit;
        }

        return sum % 10 == 0;
    }
}
