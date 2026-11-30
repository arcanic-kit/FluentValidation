namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Checks that the length of a string is within a range. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class LengthValidator<T> : PropertyValidator<T, string?>, ILengthValidator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LengthValidator{T}"/> class.
    /// </summary>
    /// <param name="min">The minimum length.</param>
    /// <param name="max">The maximum length, or <c>-1</c> for no maximum.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> is less than <paramref name="min"/>.</exception>
    public LengthValidator(int min, int max)
    {
        if (max != -1 && max < min)
        {
            throw new ArgumentOutOfRangeException(nameof(max), "Max should be larger than min.");
        }

        Min = min;
        Max = max;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LengthValidator{T}"/> class with bounds computed from the validated object.
    /// </summary>
    /// <param name="min">Computes the minimum length.</param>
    /// <param name="max">Computes the maximum length, or <c>-1</c> for no maximum.</param>
    public LengthValidator(Func<T, int> min, Func<T, int> max)
    {
        ArgumentNullException.ThrowIfNull(min);
        ArgumentNullException.ThrowIfNull(max);

        MinFunc = min;
        MaxFunc = max;
    }

    /// <inheritdoc />
    public override string Name => "LengthValidator";

    /// <inheritdoc />
    public int Min { get; }

    /// <inheritdoc />
    public int Max { get; }

    /// <summary>
    /// Gets the function that computes the minimum length, if the bounds depend on the validated object.
    /// </summary>
    public Func<T, int>? MinFunc { get; }

    /// <summary>
    /// Gets the function that computes the maximum length, if the bounds depend on the validated object.
    /// </summary>
    public Func<T, int>? MaxFunc { get; }

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, string? value)
    {
        if (value is null)
        {
            return true;
        }

        var min = MinFunc?.Invoke(context.InstanceToValidate) ?? Min;
        var max = MaxFunc?.Invoke(context.InstanceToValidate) ?? Max;
        var length = value.Length;

        if (length >= min && (max == -1 || length <= max))
        {
            return true;
        }

        context.MessageFormatter
            .AppendArgument("MinLength", min)
            .AppendArgument("MaxLength", max)
            .AppendArgument("TotalLength", length);

        return false;
    }
}

/// <summary>
/// Checks that a string has an exact length. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class ExactLengthValidator<T> : LengthValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExactLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="length">The expected length.</param>
    public ExactLengthValidator(int length)
        : base(length, length)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExactLengthValidator{T}"/> class with a length computed from the validated object.
    /// </summary>
    /// <param name="length">Computes the expected length.</param>
    public ExactLengthValidator(Func<T, int> length)
        : base(length, length)
    {
    }

    /// <inheritdoc />
    public override string Name => "ExactLengthValidator";
}

/// <summary>
/// Checks that a string is not longer than a maximum length. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class MaximumLengthValidator<T> : LengthValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MaximumLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="max">The maximum length.</param>
    public MaximumLengthValidator(int max)
        : base(0, max)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MaximumLengthValidator{T}"/> class with a maximum computed from the validated object.
    /// </summary>
    /// <param name="max">Computes the maximum length.</param>
    public MaximumLengthValidator(Func<T, int> max)
        : base(_ => 0, max)
    {
    }

    /// <inheritdoc />
    public override string Name => "MaximumLengthValidator";
}

/// <summary>
/// Checks that a string is at least a minimum length. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class MinimumLengthValidator<T> : LengthValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MinimumLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="min">The minimum length.</param>
    public MinimumLengthValidator(int min)
        : base(min, -1)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MinimumLengthValidator{T}"/> class with a minimum computed from the validated object.
    /// </summary>
    /// <param name="min">Computes the minimum length.</param>
    public MinimumLengthValidator(Func<T, int> min)
        : base(min, _ => -1)
    {
    }

    /// <inheritdoc />
    public override string Name => "MinimumLengthValidator";
}
