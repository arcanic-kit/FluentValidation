using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

/// <summary>
/// The built-in validators, as extension methods of <see cref="IRuleBuilder{T, TProperty}"/>.
/// </summary>
public static partial class DefaultValidatorExtensions
{
    /// <summary>
    /// Checks that the property is not <see langword="null"/>. Default message: <c>'{PropertyName}' must not be empty.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> NotNull<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NotNullValidator<T, TProperty>());
    }

    /// <summary>
    /// Checks that the property is <see langword="null"/>. Default message: <c>'{PropertyName}' must be empty.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> Null<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullValidator<T, TProperty>());
    }

    /// <summary>
    /// Checks that the property is not <see langword="null"/>, an empty or whitespace string, an empty collection, or the default value of its type.
    /// Default message: <c>'{PropertyName}' must not be empty.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> NotEmpty<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NotEmptyValidator<T, TProperty>());
    }

    /// <summary>
    /// Checks that the property is <see langword="null"/>, an empty or whitespace string, an empty collection, or the default value of its type.
    /// Default message: <c>'{PropertyName}' must be empty.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> Empty<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new EmptyValidator<T, TProperty>());
    }

    /// <summary>
    /// Checks the property with a predicate. Default message: <c>The specified condition was not met for '{PropertyName}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="predicate">Returns <see langword="true"/> when the property value is valid.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> Must<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Func<TProperty, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return ruleBuilder.Must((_, value, _) => predicate(value));
    }

    /// <summary>
    /// Checks the property with a predicate that also receives the validated object.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="predicate">Returns <see langword="true"/> when the property value is valid. Receives the validated object and the value.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> Must<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Func<T, TProperty, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return ruleBuilder.Must((instance, value, _) => predicate(instance, value));
    }

    /// <summary>
    /// Checks the property with a predicate that also receives the validated object and the validation context.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="predicate">Returns <see langword="true"/> when the property value is valid. Receives the validated object, the value and the context.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> Must<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Func<T, TProperty, ValidationContext<T>, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new PredicateValidator<T, TProperty>(predicate));
    }

    /// <summary>
    /// Checks the property with an asynchronous predicate. The validator must be run with <c>ValidateAsync</c>.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="predicate">Returns <see langword="true"/> when the property value is valid.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> MustAsync<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Func<TProperty, CancellationToken, Task<bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return ruleBuilder.MustAsync((_, value, _, cancellation) => predicate(value, cancellation));
    }

    /// <summary>
    /// Checks the property with an asynchronous predicate that also receives the validated object.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="predicate">Returns <see langword="true"/> when the property value is valid.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> MustAsync<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Func<T, TProperty, CancellationToken, Task<bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return ruleBuilder.MustAsync((instance, value, _, cancellation) => predicate(instance, value, cancellation));
    }

    /// <summary>
    /// Checks the property with an asynchronous predicate that also receives the validated object and the validation context.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="predicate">Returns <see langword="true"/> when the property value is valid.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> MustAsync<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Func<T, TProperty, ValidationContext<T>, CancellationToken, Task<bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetAsyncValidator(new AsyncPredicateValidator<T, TProperty>(predicate));
    }

    /// <summary>
    /// Runs custom validation logic that reports failures itself, with <see cref="ValidationContext{T}.AddFailure(string)"/>.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="action">The validation logic. It receives the property value and the context.</param>
    /// <returns>A builder to add conditions.</returns>
    public static IRuleBuilderOptionsConditions<T, TProperty> Custom<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Action<TProperty, ValidationContext<T>> action)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return (IRuleBuilderOptionsConditions<T, TProperty>)ruleBuilder.SetValidator(new CustomValidator<T, TProperty>(action));
    }

    /// <summary>
    /// Runs asynchronous custom validation logic that reports failures itself, with <see cref="ValidationContext{T}.AddFailure(string)"/>.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="action">The validation logic. It receives the property value, the context and a cancellation token.</param>
    /// <returns>A builder to add conditions.</returns>
    public static IRuleBuilderOptionsConditions<T, TProperty> CustomAsync<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Func<TProperty, ValidationContext<T>, CancellationToken, Task> action)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return (IRuleBuilderOptionsConditions<T, TProperty>)ruleBuilder.SetAsyncValidator(new AsyncCustomValidator<T, TProperty>(action));
    }

    /// <summary>
    /// Checks that an enum property holds a value defined by the enum (any combination of defined flags for a flags enum).
    /// Default message: <c>'{PropertyName}' has a range of values which does not include '{PropertyValue}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The enum type, or a nullable enum type.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> IsInEnum<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new EnumValidator<T, TProperty>());
    }

    /// <summary>
    /// Checks that a decimal fits a SQL-style <c>decimal(precision, scale)</c>.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="precision">The maximum total number of digits.</param>
    /// <param name="scale">The maximum number of digits after the decimal point.</param>
    /// <param name="ignoreTrailingZeros">Whether trailing zeros after the decimal point are ignored.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, decimal> PrecisionScale<T>(this IRuleBuilder<T, decimal> ruleBuilder, int precision, int scale, bool ignoreTrailingZeros)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new ScalePrecisionValidator<T>(precision, scale, ignoreTrailingZeros));
    }

    /// <summary>
    /// Checks that a nullable decimal fits a SQL-style <c>decimal(precision, scale)</c>. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="precision">The maximum total number of digits.</param>
    /// <param name="scale">The maximum number of digits after the decimal point.</param>
    /// <param name="ignoreTrailingZeros">Whether trailing zeros after the decimal point are ignored.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, decimal?> PrecisionScale<T>(this IRuleBuilder<T, decimal?> ruleBuilder, int precision, int scale, bool ignoreTrailingZeros)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullableValueValidator<T, decimal>(new ScalePrecisionValidator<T>(precision, scale, ignoreTrailingZeros)));
    }
}
