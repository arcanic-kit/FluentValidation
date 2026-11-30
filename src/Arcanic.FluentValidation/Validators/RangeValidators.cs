namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Base class of the validators that check that the property is between two bounds. <see langword="null"/> values are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public abstract class RangeValidator<T, TProperty> : PropertyValidator<T, TProperty>, IBetweenValidator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RangeValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="from">The lower bound.</param>
    /// <param name="to">The upper bound.</param>
    /// <param name="comparer">Compares values with the bounds.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="to"/> is less than <paramref name="from"/>.</exception>
    protected RangeValidator(TProperty from, TProperty to, IComparer<TProperty> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        if (comparer.Compare(to, from) < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(to), "To should be larger than from.");
        }

        From = from;
        To = to;
        Comparer = comparer;
    }

    /// <summary>
    /// Gets the lower bound.
    /// </summary>
    public TProperty From { get; }

    /// <summary>
    /// Gets the upper bound.
    /// </summary>
    public TProperty To { get; }

    /// <inheritdoc />
    object? IBetweenValidator.From => From;

    /// <inheritdoc />
    object? IBetweenValidator.To => To;

    /// <summary>
    /// Gets the comparer used to compare values with the bounds.
    /// </summary>
    protected IComparer<TProperty> Comparer { get; }

    /// <inheritdoc />
    public sealed override bool IsValid(ValidationContext<T> context, TProperty value)
    {
        if (value is null || IsInRange(value))
        {
            return true;
        }

        context.MessageFormatter
            .AppendArgument("From", From)
            .AppendArgument("To", To);

        return false;
    }

    /// <summary>
    /// Determines whether a value is within the bounds.
    /// </summary>
    /// <param name="value">The value, never <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the value is within the bounds; otherwise <see langword="false"/>.</returns>
    protected abstract bool IsInRange(TProperty value);
}

/// <summary>
/// Checks that the property is between two bounds, bounds included.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class InclusiveBetweenValidator<T, TProperty> : RangeValidator<T, TProperty>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InclusiveBetweenValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="from">The lower bound.</param>
    /// <param name="to">The upper bound.</param>
    /// <param name="comparer">Compares values with the bounds, or <see langword="null"/> for the default comparer.</param>
    public InclusiveBetweenValidator(TProperty from, TProperty to, IComparer<TProperty>? comparer = null)
        : base(from, to, comparer ?? Comparer<TProperty>.Default)
    {
    }

    /// <inheritdoc />
    public override string Name => "InclusiveBetweenValidator";

    /// <inheritdoc />
    protected override bool IsInRange(TProperty value) => Comparer.Compare(value, From) >= 0 && Comparer.Compare(value, To) <= 0;
}

/// <summary>
/// Checks that the property is between two bounds, bounds excluded.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class ExclusiveBetweenValidator<T, TProperty> : RangeValidator<T, TProperty>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExclusiveBetweenValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="from">The lower bound.</param>
    /// <param name="to">The upper bound.</param>
    /// <param name="comparer">Compares values with the bounds, or <see langword="null"/> for the default comparer.</param>
    public ExclusiveBetweenValidator(TProperty from, TProperty to, IComparer<TProperty>? comparer = null)
        : base(from, to, comparer ?? Comparer<TProperty>.Default)
    {
    }

    /// <inheritdoc />
    public override string Name => "ExclusiveBetweenValidator";

    /// <inheritdoc />
    protected override bool IsInRange(TProperty value) => Comparer.Compare(value, From) > 0 && Comparer.Compare(value, To) < 0;
}
