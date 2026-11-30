using System.Reflection;

namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// The kind of comparison a comparison validator performs.
/// </summary>
public enum Comparison
{
    /// <summary>Equal to.</summary>
    Equal,

    /// <summary>Not equal to.</summary>
    NotEqual,

    /// <summary>Less than.</summary>
    LessThan,

    /// <summary>Greater than.</summary>
    GreaterThan,

    /// <summary>Greater than or equal to.</summary>
    GreaterThanOrEqual,

    /// <summary>Less than or equal to.</summary>
    LessThanOrEqual,
}

/// <summary>
/// A validator that compares the property with a value or with another property.
/// </summary>
public interface IComparisonValidator : IPropertyValidator
{
    /// <summary>
    /// Gets the kind of comparison.
    /// </summary>
    Comparison Comparison { get; }

    /// <summary>
    /// Gets the member the property is compared with, or <see langword="null"/> when it is compared with a fixed value.
    /// </summary>
    MemberInfo? MemberToCompare { get; }

    /// <summary>
    /// Gets the fixed value the property is compared with, or <see langword="null"/> when it is compared with a member.
    /// </summary>
    object? ValueToCompare { get; }
}

/// <summary>
/// A validator that checks the length of a string.
/// </summary>
public interface ILengthValidator : IPropertyValidator
{
    /// <summary>
    /// Gets the minimum length.
    /// </summary>
    int Min { get; }

    /// <summary>
    /// Gets the maximum length, or <c>-1</c> when there is no maximum.
    /// </summary>
    int Max { get; }
}

/// <summary>
/// A validator that checks that a value is within a range.
/// </summary>
public interface IBetweenValidator : IPropertyValidator
{
    /// <summary>
    /// Gets the lower bound.
    /// </summary>
    object? From { get; }

    /// <summary>
    /// Gets the upper bound.
    /// </summary>
    object? To { get; }
}

/// <summary>
/// A validator that checks a string against a regular expression.
/// </summary>
public interface IRegularExpressionValidator : IPropertyValidator
{
    /// <summary>
    /// Gets the regular expression pattern, or <see langword="null"/> when it is computed per instance.
    /// </summary>
    string? Expression { get; }
}

/// <summary>
/// A validator that checks an email address.
/// </summary>
public interface IEmailValidator : IPropertyValidator;

/// <summary>
/// A validator that checks that a value is not <see langword="null"/>.
/// </summary>
public interface INotNullValidator : IPropertyValidator;

/// <summary>
/// A validator that checks that a value is not empty.
/// </summary>
public interface INotEmptyValidator : IPropertyValidator;

/// <summary>
/// A validator that runs another validator on the property value.
/// </summary>
public interface IChildValidatorAdaptor : IPropertyValidator
{
    /// <summary>
    /// Gets the type of the child validator.
    /// </summary>
    Type ValidatorType { get; }
}
