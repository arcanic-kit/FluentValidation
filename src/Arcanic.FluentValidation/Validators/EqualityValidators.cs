using System.Reflection;

namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Base class of <see cref="EqualValidator{T, TProperty}"/> and <see cref="NotEqualValidator{T, TProperty}"/>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public abstract class EqualityValidatorBase<T, TProperty> : PropertyValidator<T, TProperty>, IComparisonValidator
{
    private readonly Func<T, TProperty>? _valueToCompareFunc;
    private readonly string? _comparisonMemberDisplayName;
    private readonly IEqualityComparer<TProperty> _comparer;

    /// <summary>
    /// Initializes a new instance of the <see cref="EqualityValidatorBase{T, TProperty}"/> class that compares with a fixed value.
    /// </summary>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    protected EqualityValidatorBase(TProperty valueToCompare, IEqualityComparer<TProperty>? comparer)
    {
        ValueToCompare = valueToCompare;
        _comparer = comparer ?? EqualityComparer<TProperty>.Default;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EqualityValidatorBase{T, TProperty}"/> class that compares with a value computed from the validated object.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the value to compare with.</param>
    /// <param name="member">The member the value comes from, if any.</param>
    /// <param name="memberDisplayName">The display name of that member, used by the <c>{ComparisonProperty}</c> placeholder.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    protected EqualityValidatorBase(Func<T, TProperty> valueToCompareFunc, MemberInfo? member, string? memberDisplayName, IEqualityComparer<TProperty>? comparer)
    {
        ArgumentNullException.ThrowIfNull(valueToCompareFunc);

        _valueToCompareFunc = valueToCompareFunc;
        _comparisonMemberDisplayName = memberDisplayName;
        _comparer = comparer ?? EqualityComparer<TProperty>.Default;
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

    /// <summary>
    /// Gets a value indicating whether the property must be equal to the comparison value (<see langword="true"/>) or different from it.
    /// </summary>
    protected abstract bool ExpectEqual { get; }

    /// <inheritdoc />
    public sealed override bool IsValid(ValidationContext<T> context, TProperty value)
    {
        var valueToCompare = _valueToCompareFunc is null ? ValueToCompare : _valueToCompareFunc(context.InstanceToValidate);

        if (_comparer.Equals(value, valueToCompare!) == ExpectEqual)
        {
            return true;
        }

        context.MessageFormatter
            .AppendArgument("ComparisonValue", valueToCompare)
            .AppendArgument("ComparisonProperty", _comparisonMemberDisplayName ?? string.Empty);

        return false;
    }
}

/// <summary>
/// Checks that the property is equal to a value.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class EqualValidator<T, TProperty> : EqualityValidatorBase<T, TProperty>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EqualValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="valueToCompare">The expected value.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    public EqualValidator(TProperty valueToCompare, IEqualityComparer<TProperty>? comparer = null)
        : base(valueToCompare, comparer)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EqualValidator{T, TProperty}"/> class with a computed expected value.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the expected value.</param>
    /// <param name="member">The member the value comes from.</param>
    /// <param name="memberDisplayName">The display name of that member.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    public EqualValidator(Func<T, TProperty> valueToCompareFunc, MemberInfo? member, string? memberDisplayName, IEqualityComparer<TProperty>? comparer = null)
        : base(valueToCompareFunc, member, memberDisplayName, comparer)
    {
    }

    /// <inheritdoc />
    public override string Name => "EqualValidator";

    /// <inheritdoc />
    public override Comparison Comparison => Comparison.Equal;

    /// <inheritdoc />
    protected override bool ExpectEqual => true;
}

/// <summary>
/// Checks that the property is not equal to a value.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class NotEqualValidator<T, TProperty> : EqualityValidatorBase<T, TProperty>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotEqualValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="valueToCompare">The forbidden value.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    public NotEqualValidator(TProperty valueToCompare, IEqualityComparer<TProperty>? comparer = null)
        : base(valueToCompare, comparer)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotEqualValidator{T, TProperty}"/> class with a computed forbidden value.
    /// </summary>
    /// <param name="valueToCompareFunc">Computes the forbidden value.</param>
    /// <param name="member">The member the value comes from.</param>
    /// <param name="memberDisplayName">The display name of that member.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    public NotEqualValidator(Func<T, TProperty> valueToCompareFunc, MemberInfo? member, string? memberDisplayName, IEqualityComparer<TProperty>? comparer = null)
        : base(valueToCompareFunc, member, memberDisplayName, comparer)
    {
    }

    /// <inheritdoc />
    public override string Name => "NotEqualValidator";

    /// <inheritdoc />
    public override Comparison Comparison => Comparison.NotEqual;

    /// <inheritdoc />
    protected override bool ExpectEqual => false;
}
