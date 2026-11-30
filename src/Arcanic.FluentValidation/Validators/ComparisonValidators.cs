using System.Reflection;

namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Base class of the validators that compare the property with a value or another property using its <see cref="IComparable{T}"/> implementation.
/// <see langword="null"/> property values, and <see langword="null"/> comparison values, are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public abstract class AbstractComparisonValidator<T, TProperty> : PropertyValidator<T, TProperty>, IComparisonValidator
    where TProperty : IComparable<TProperty>, IComparable
{
    private readonly Func<T, (bool HasValue, TProperty Value)>? _valueToCompareFunc;
    private readonly string? _comparisonMemberDisplayName;

    /// <summary>
    /// Initializes a new instance of the <see cref="AbstractComparisonValidator{T, TProperty}"/> class that compares with a fixed value.
    /// </summary>
    /// <param name="valueToCompare">The value to compare with.</param>
    protected AbstractComparisonValidator(TProperty valueToCompare)
    {
        ArgumentNullException.ThrowIfNull(valueToCompare);

        ValueToCompare = valueToCompare;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AbstractComparisonValidator{T, TProperty}"/> class that compares with a value computed from the validated object.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the value to compare with; <c>HasValue</c> is <see langword="false"/> when there is nothing to compare with.</param>
    /// <param name="member">The member the value comes from, if any.</param>
    /// <param name="memberDisplayName">The display name of that member, used by the <c>{ComparisonProperty}</c> placeholder.</param>
    protected AbstractComparisonValidator(Func<T, (bool HasValue, TProperty Value)> valueToCompareFunc, MemberInfo? member, string? memberDisplayName)
    {
        ArgumentNullException.ThrowIfNull(valueToCompareFunc);

        _valueToCompareFunc = valueToCompareFunc;
        _comparisonMemberDisplayName = memberDisplayName;
        MemberToCompare = member;
    }

    /// <inheritdoc />
    public abstract Comparison Comparison { get; }

    /// <inheritdoc />
    public MemberInfo? MemberToCompare { get; }

    /// <summary>
    /// Gets the fixed value the property is compared with, or the default value when it is compared with a computed value.
    /// </summary>
    public TProperty? ValueToCompare { get; }

    /// <inheritdoc />
    object? IComparisonValidator.ValueToCompare => _valueToCompareFunc is null ? ValueToCompare : null;

    /// <inheritdoc />
    public sealed override bool IsValid(ValidationContext<T> context, TProperty value)
    {
        if (value is null)
        {
            return true;
        }

        var (hasValue, valueToCompare) = _valueToCompareFunc is null
            ? (true, ValueToCompare!)
            : _valueToCompareFunc(context.InstanceToValidate);

        if (!hasValue || valueToCompare is null || IsValid(value, valueToCompare))
        {
            return true;
        }

        context.MessageFormatter
            .AppendArgument("ComparisonValue", valueToCompare)
            .AppendArgument("ComparisonProperty", _comparisonMemberDisplayName ?? string.Empty);

        return false;
    }

    /// <summary>
    /// Compares the property value with the comparison value.
    /// </summary>
    /// <param name="value">The property value.</param>
    /// <param name="valueToCompare">The comparison value.</param>
    /// <returns><see langword="true"/> if the comparison holds; otherwise <see langword="false"/>.</returns>
    public abstract bool IsValid(TProperty value, TProperty valueToCompare);
}

/// <summary>
/// Checks that the property is greater than a value.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class GreaterThanValidator<T, TProperty> : AbstractComparisonValidator<T, TProperty>
    where TProperty : IComparable<TProperty>, IComparable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GreaterThanValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="value">The value the property must be greater than.</param>
    public GreaterThanValidator(TProperty value)
        : base(value)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GreaterThanValidator{T, TProperty}"/> class with a computed comparison value.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the comparison value.</param>
    /// <param name="member">The member the value comes from.</param>
    /// <param name="memberDisplayName">The display name of that member.</param>
    public GreaterThanValidator(Func<T, (bool HasValue, TProperty Value)> valueToCompareFunc, MemberInfo? member, string? memberDisplayName)
        : base(valueToCompareFunc, member, memberDisplayName)
    {
    }

    /// <inheritdoc />
    public override string Name => "GreaterThanValidator";

    /// <inheritdoc />
    public override Comparison Comparison => Comparison.GreaterThan;

    /// <inheritdoc />
    public override bool IsValid(TProperty value, TProperty valueToCompare) => value.CompareTo(valueToCompare) > 0;
}

/// <summary>
/// Checks that the property is greater than or equal to a value.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class GreaterThanOrEqualValidator<T, TProperty> : AbstractComparisonValidator<T, TProperty>
    where TProperty : IComparable<TProperty>, IComparable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GreaterThanOrEqualValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="value">The value the property must be greater than or equal to.</param>
    public GreaterThanOrEqualValidator(TProperty value)
        : base(value)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GreaterThanOrEqualValidator{T, TProperty}"/> class with a computed comparison value.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the comparison value.</param>
    /// <param name="member">The member the value comes from.</param>
    /// <param name="memberDisplayName">The display name of that member.</param>
    public GreaterThanOrEqualValidator(Func<T, (bool HasValue, TProperty Value)> valueToCompareFunc, MemberInfo? member, string? memberDisplayName)
        : base(valueToCompareFunc, member, memberDisplayName)
    {
    }

    /// <inheritdoc />
    public override string Name => "GreaterThanOrEqualValidator";

    /// <inheritdoc />
    public override Comparison Comparison => Comparison.GreaterThanOrEqual;

    /// <inheritdoc />
    public override bool IsValid(TProperty value, TProperty valueToCompare) => value.CompareTo(valueToCompare) >= 0;
}

/// <summary>
/// Checks that the property is less than a value.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class LessThanValidator<T, TProperty> : AbstractComparisonValidator<T, TProperty>
    where TProperty : IComparable<TProperty>, IComparable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LessThanValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="value">The value the property must be less than.</param>
    public LessThanValidator(TProperty value)
        : base(value)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LessThanValidator{T, TProperty}"/> class with a computed comparison value.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the comparison value.</param>
    /// <param name="member">The member the value comes from.</param>
    /// <param name="memberDisplayName">The display name of that member.</param>
    public LessThanValidator(Func<T, (bool HasValue, TProperty Value)> valueToCompareFunc, MemberInfo? member, string? memberDisplayName)
        : base(valueToCompareFunc, member, memberDisplayName)
    {
    }

    /// <inheritdoc />
    public override string Name => "LessThanValidator";

    /// <inheritdoc />
    public override Comparison Comparison => Comparison.LessThan;

    /// <inheritdoc />
    public override bool IsValid(TProperty value, TProperty valueToCompare) => value.CompareTo(valueToCompare) < 0;
}

/// <summary>
/// Checks that the property is less than or equal to a value.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class LessThanOrEqualValidator<T, TProperty> : AbstractComparisonValidator<T, TProperty>
    where TProperty : IComparable<TProperty>, IComparable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LessThanOrEqualValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="value">The value the property must be less than or equal to.</param>
    public LessThanOrEqualValidator(TProperty value)
        : base(value)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LessThanOrEqualValidator{T, TProperty}"/> class with a computed comparison value.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the comparison value.</param>
    /// <param name="member">The member the value comes from.</param>
    /// <param name="memberDisplayName">The display name of that member.</param>
    public LessThanOrEqualValidator(Func<T, (bool HasValue, TProperty Value)> valueToCompareFunc, MemberInfo? member, string? memberDisplayName)
        : base(valueToCompareFunc, member, memberDisplayName)
    {
    }

    /// <inheritdoc />
    public override string Name => "LessThanOrEqualValidator";

    /// <inheritdoc />
    public override Comparison Comparison => Comparison.LessThanOrEqual;

    /// <inheritdoc />
    public override bool IsValid(TProperty value, TProperty valueToCompare) => value.CompareTo(valueToCompare) <= 0;
}
