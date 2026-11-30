using System.Reflection;

namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Checks a property with a predicate (<c>Must</c>).
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class PredicateValidator<T, TProperty> : PropertyValidator<T, TProperty>
{
    private readonly Func<T, TProperty, ValidationContext<T>, bool> _predicate;

    /// <summary>
    /// Initializes a new instance of the <see cref="PredicateValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="predicate">Returns <see langword="true"/> when the value is valid. Receives the validated object, the value and the context.</param>
    public PredicateValidator(Func<T, TProperty, ValidationContext<T>, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        _predicate = predicate;
    }

    /// <inheritdoc />
    public override string Name => "PredicateValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, TProperty value) => _predicate(context.InstanceToValidate, value, context);
}

/// <summary>
/// Checks a property with an asynchronous predicate (<c>MustAsync</c>).
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class AsyncPredicateValidator<T, TProperty> : AsyncPropertyValidator<T, TProperty>
{
    private readonly Func<T, TProperty, ValidationContext<T>, CancellationToken, Task<bool>> _predicate;

    /// <summary>
    /// Initializes a new instance of the <see cref="AsyncPredicateValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="predicate">Returns <see langword="true"/> when the value is valid. Receives the validated object, the value, the context and a cancellation token.</param>
    public AsyncPredicateValidator(Func<T, TProperty, ValidationContext<T>, CancellationToken, Task<bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        _predicate = predicate;
    }

    /// <inheritdoc />
    public override string Name => "AsyncPredicateValidator";

    /// <inheritdoc />
    public override Task<bool> IsValidAsync(ValidationContext<T> context, TProperty value, CancellationToken cancellation) =>
        _predicate(context.InstanceToValidate, value, context, cancellation);
}

/// <summary>
/// Runs custom validation logic that adds its own failures with <see cref="ValidationContext{T}.AddFailure(string)"/> (<c>Custom</c>).
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class CustomValidator<T, TProperty> : PropertyValidator<T, TProperty>
{
    private readonly Action<TProperty, ValidationContext<T>> _action;

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="action">The validation logic. It receives the value and the context.</param>
    public CustomValidator(Action<TProperty, ValidationContext<T>> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        _action = action;
    }

    /// <inheritdoc />
    public override string Name => "CustomValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, TProperty value)
    {
        _action(value, context);
        return true;
    }
}

/// <summary>
/// Runs asynchronous custom validation logic that adds its own failures with <see cref="ValidationContext{T}.AddFailure(string)"/> (<c>CustomAsync</c>).
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class AsyncCustomValidator<T, TProperty> : AsyncPropertyValidator<T, TProperty>
{
    private readonly Func<TProperty, ValidationContext<T>, CancellationToken, Task> _action;

    /// <summary>
    /// Initializes a new instance of the <see cref="AsyncCustomValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="action">The validation logic. It receives the value, the context and a cancellation token.</param>
    public AsyncCustomValidator(Func<TProperty, ValidationContext<T>, CancellationToken, Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        _action = action;
    }

    /// <inheritdoc />
    public override string Name => "AsyncCustomValidator";

    /// <inheritdoc />
    public override async Task<bool> IsValidAsync(ValidationContext<T> context, TProperty value, CancellationToken cancellation)
    {
        await _action(value, context, cancellation).ConfigureAwait(false);
        return true;
    }
}

/// <summary>
/// Applies a validator of a value type to a nullable property of that type: <see langword="null"/> values are valid,
/// other values are checked by the inner validator.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The value type.</typeparam>
public sealed class NullableValueValidator<T, TProperty> : IPropertyValidator<T, TProperty?>
    where TProperty : struct
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NullableValueValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="innerValidator">The validator of non-null values.</param>
    public NullableValueValidator(IPropertyValidator<T, TProperty> innerValidator)
    {
        ArgumentNullException.ThrowIfNull(innerValidator);

        InnerValidator = innerValidator;
    }

    /// <summary>
    /// Gets the validator of non-null values.
    /// </summary>
    public IPropertyValidator<T, TProperty> InnerValidator { get; }

    /// <inheritdoc />
    public string Name => InnerValidator.Name;

    /// <inheritdoc />
    public string GetDefaultMessageTemplate(string errorCode) => InnerValidator.GetDefaultMessageTemplate(errorCode);

    /// <inheritdoc />
    public bool IsValid(ValidationContext<T> context, TProperty? value) => !value.HasValue || InnerValidator.IsValid(context, value.Value);
}

/// <summary>
/// Applies a comparison validator to a nullable property, and exposes the comparison (<see cref="IComparisonValidator"/>) of the inner validator.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The value type.</typeparam>
internal sealed class NullableComparisonValidator<T, TProperty> : IPropertyValidator<T, TProperty?>, IComparisonValidator
    where TProperty : struct
{
    private readonly NullableValueValidator<T, TProperty> _nullable;
    private readonly IComparisonValidator _comparison;

    /// <summary>
    /// Initializes a new instance of the <see cref="NullableComparisonValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="innerValidator">The comparison validator of non-null values.</param>
    /// <exception cref="ArgumentException"><paramref name="innerValidator"/> doesn't implement <see cref="IComparisonValidator"/>.</exception>
    public NullableComparisonValidator(IPropertyValidator<T, TProperty> innerValidator)
    {
        _nullable = new NullableValueValidator<T, TProperty>(innerValidator);
        _comparison = innerValidator as IComparisonValidator
            ?? throw new ArgumentException($"The validator must implement {nameof(IComparisonValidator)}.", nameof(innerValidator));
    }

    public string Name => _nullable.Name;

    public Comparison Comparison => _comparison.Comparison;

    public MemberInfo? MemberToCompare => _comparison.MemberToCompare;

    public object? ValueToCompare => _comparison.ValueToCompare;

    public string GetDefaultMessageTemplate(string errorCode) => _nullable.GetDefaultMessageTemplate(errorCode);

    public bool IsValid(ValidationContext<T> context, TProperty? value) => _nullable.IsValid(context, value);
}

/// <summary>
/// Applies a range validator to a nullable property, and exposes the bounds (<see cref="IBetweenValidator"/>) of the inner validator.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The value type.</typeparam>
internal sealed class NullableRangeValidator<T, TProperty> : IPropertyValidator<T, TProperty?>, IBetweenValidator
    where TProperty : struct
{
    private readonly NullableValueValidator<T, TProperty> _nullable;
    private readonly IBetweenValidator _range;

    /// <summary>
    /// Initializes a new instance of the <see cref="NullableRangeValidator{T, TProperty}"/> class.
    /// </summary>
    /// <param name="innerValidator">The range validator of non-null values.</param>
    /// <exception cref="ArgumentException"><paramref name="innerValidator"/> doesn't implement <see cref="IBetweenValidator"/>.</exception>
    public NullableRangeValidator(IPropertyValidator<T, TProperty> innerValidator)
    {
        _nullable = new NullableValueValidator<T, TProperty>(innerValidator);
        _range = innerValidator as IBetweenValidator
            ?? throw new ArgumentException($"The validator must implement {nameof(IBetweenValidator)}.", nameof(innerValidator));
    }

    public string Name => _nullable.Name;

    public object? From => _range.From;

    public object? To => _range.To;

    public string GetDefaultMessageTemplate(string errorCode) => _nullable.GetDefaultMessageTemplate(errorCode);

    public bool IsValid(ValidationContext<T> context, TProperty? value) => _nullable.IsValid(context, value);
}
