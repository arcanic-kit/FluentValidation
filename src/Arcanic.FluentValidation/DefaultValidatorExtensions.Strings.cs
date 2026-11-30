using System.Text.RegularExpressions;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

// The string validators accept both string and string? properties: their signatures are nullable-oblivious, so neither
// kind of property produces a nullability warning, and the rest of the chain keeps the property's own annotation.
#nullable disable annotations

public static partial class DefaultValidatorExtensions
{
    /// <summary>
    /// Checks that the length of a string is within a range. <see langword="null"/> strings are valid.
    /// Default message: <c>'{PropertyName}' must be between {MinLength} and {MaxLength} characters. You entered {TotalLength} characters.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="min">The minimum length.</param>
    /// <param name="max">The maximum length.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Length<T>(this IRuleBuilder<T, string> ruleBuilder, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new LengthValidator<T>(min, max));
    }

    /// <summary>
    /// Checks that the length of a string is within a range computed from the validated object. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="min">Computes the minimum length.</param>
    /// <param name="max">Computes the maximum length.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Length<T>(this IRuleBuilder<T, string> ruleBuilder, Func<T, int> min, Func<T, int> max)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new LengthValidator<T>(min, max));
    }

    /// <summary>
    /// Checks that a string has an exact length. <see langword="null"/> strings are valid.
    /// Default message: <c>'{PropertyName}' must be {MaxLength} characters in length. You entered {TotalLength} characters.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="exactLength">The expected length.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Length<T>(this IRuleBuilder<T, string> ruleBuilder, int exactLength)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new ExactLengthValidator<T>(exactLength));
    }

    /// <summary>
    /// Checks that a string has an exact length computed from the validated object. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="exactLength">Computes the expected length.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Length<T>(this IRuleBuilder<T, string> ruleBuilder, Func<T, int> exactLength)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new ExactLengthValidator<T>(exactLength));
    }

    /// <summary>
    /// Checks that a string is at least a minimum length. <see langword="null"/> strings are valid.
    /// Default message: <c>The length of '{PropertyName}' must be at least {MinLength} characters. You entered {TotalLength} characters.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="minimumLength">The minimum length.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> MinimumLength<T>(this IRuleBuilder<T, string> ruleBuilder, int minimumLength)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new MinimumLengthValidator<T>(minimumLength));
    }

    /// <summary>
    /// Checks that a string is not longer than a maximum length. <see langword="null"/> strings are valid.
    /// Default message: <c>The length of '{PropertyName}' must be {MaxLength} characters or fewer. You entered {TotalLength} characters.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="maximumLength">The maximum length.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> MaximumLength<T>(this IRuleBuilder<T, string> ruleBuilder, int maximumLength)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new MaximumLengthValidator<T>(maximumLength));
    }

    /// <summary>
    /// Checks that a string matches a regular expression. <see langword="null"/> strings are valid.
    /// Default message: <c>'{PropertyName}' is not in the correct format.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">The regular expression pattern.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Matches<T>(this IRuleBuilder<T, string> ruleBuilder, string expression)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new RegularExpressionValidator<T>(expression));
    }

    /// <summary>
    /// Checks that a string matches a regular expression with options. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">The regular expression pattern.</param>
    /// <param name="options">The regular expression options.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Matches<T>(this IRuleBuilder<T, string> ruleBuilder, string expression, RegexOptions options)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new RegularExpressionValidator<T>(expression, options));
    }

    /// <summary>
    /// Checks that a string matches a regular expression. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="regex">The regular expression.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Matches<T>(this IRuleBuilder<T, string> ruleBuilder, Regex regex)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new RegularExpressionValidator<T>(regex));
    }

    /// <summary>
    /// Checks that a string matches a regular expression pattern computed from the validated object. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Computes the regular expression pattern.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Matches<T>(this IRuleBuilder<T, string> ruleBuilder, Func<T, string> expression)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new RegularExpressionValidator<T>(expression));
    }

    /// <summary>
    /// Checks that a string matches a regular expression pattern computed from the validated object, with options. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Computes the regular expression pattern.</param>
    /// <param name="options">The regular expression options.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Matches<T>(this IRuleBuilder<T, string> ruleBuilder, Func<T, string> expression, RegexOptions options)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new RegularExpressionValidator<T>(expression, options));
    }

    /// <summary>
    /// Checks that a string matches a regular expression computed from the validated object. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="regex">Computes the regular expression.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> Matches<T>(this IRuleBuilder<T, string> ruleBuilder, Func<T, Regex> regex)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new RegularExpressionValidator<T>(regex));
    }

    /// <summary>
    /// Checks that a string looks like an email address: exactly one <c>@</c>, which is neither the first nor the last character.
    /// <see langword="null"/> strings are valid. Default message: <c>'{PropertyName}' is not a valid email address.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> EmailAddress<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new EmailValidator<T>());
    }

    /// <summary>
    /// Checks that a string is a credit card number that passes the Luhn checksum. <see langword="null"/> strings are valid.
    /// Default message: <c>'{PropertyName}' is not a valid credit card number.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> CreditCard<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new CreditCardValidator<T>());
    }

    /// <summary>
    /// Checks that a string is the name of a value of an enum. <see langword="null"/> strings are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="enumType">The enum type.</param>
    /// <param name="caseSensitive">Whether the names are compared case-sensitively.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, string> IsEnumName<T>(this IRuleBuilder<T, string> ruleBuilder, Type enumType, bool caseSensitive = true)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new StringEnumValidator<T>(enumType, caseSensitive));
    }
}
