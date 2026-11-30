using System.Linq.Expressions;
using System.Reflection;
using Arcanic.FluentValidation.Internal;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

public static partial class DefaultValidatorExtensions
{
    /// <summary>
    /// Checks that the property is equal to a value. Default message: <c>'{PropertyName}' must be equal to '{ComparisonValue}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="toCompare">The expected value.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> Equal<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty toCompare, IEqualityComparer<TProperty>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new EqualValidator<T, TProperty>(toCompare, comparer));
    }

    /// <summary>
    /// Checks that the property is equal to another property.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> Equal<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression, IEqualityComparer<TProperty>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(expression);

        var accessor = AccessorCache<T>.GetCachedAccessor(expression, "Compare");
        var member = expression.GetMember();

        return ruleBuilder.SetValidator(new EqualValidator<T, TProperty>(accessor, member, GetComparisonDisplayName<T>(member, expression), comparer));
    }

    /// <summary>
    /// Checks that the property is not equal to a value. Default message: <c>'{PropertyName}' must not be equal to '{ComparisonValue}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="toCompare">The forbidden value.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> NotEqual<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty toCompare, IEqualityComparer<TProperty>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NotEqualValidator<T, TProperty>(toCompare, comparer));
    }

    /// <summary>
    /// Checks that the property is not equal to another property.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <param name="comparer">The equality comparer, or <see langword="null"/> for the default comparer.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> NotEqual<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression, IEqualityComparer<TProperty>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(expression);

        var accessor = AccessorCache<T>.GetCachedAccessor(expression, "Compare");
        var member = expression.GetMember();

        return ruleBuilder.SetValidator(new NotEqualValidator<T, TProperty>(accessor, member, GetComparisonDisplayName<T>(member, expression), comparer));
    }

    /// <summary>
    /// Checks that the property is less than a value. Default message: <c>'{PropertyName}' must be less than '{ComparisonValue}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> LessThan<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty valueToCompare)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new LessThanValidator<T, TProperty>(valueToCompare));
    }

    /// <summary>
    /// Checks that a nullable property is less than a value. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> LessThan<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, TProperty valueToCompare)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new LessThanValidator<T, TProperty>(valueToCompare)));
    }

    /// <summary>
    /// Checks that the property is less than another property.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> LessThan<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new LessThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that the property is less than another, nullable property. When the other property is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> LessThan<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new LessThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that a nullable property is less than another property. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> LessThan<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new LessThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that a nullable property is less than another, nullable property. When either is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> LessThan<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new LessThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that the property is less than or equal to a value. Default message: <c>'{PropertyName}' must be less than or equal to '{ComparisonValue}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> LessThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty valueToCompare)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new LessThanOrEqualValidator<T, TProperty>(valueToCompare));
    }

    /// <summary>
    /// Checks that a nullable property is less than or equal to a value. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> LessThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, TProperty valueToCompare)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new LessThanOrEqualValidator<T, TProperty>(valueToCompare)));
    }

    /// <summary>
    /// Checks that the property is less than or equal to another property.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> LessThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new LessThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that the property is less than or equal to another, nullable property. When the other property is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> LessThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new LessThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that a nullable property is less than or equal to another property. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> LessThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new LessThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that a nullable property is less than or equal to another, nullable property. When either is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> LessThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new LessThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that the property is greater than a value. Default message: <c>'{PropertyName}' must be greater than '{ComparisonValue}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> GreaterThan<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty valueToCompare)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new GreaterThanValidator<T, TProperty>(valueToCompare));
    }

    /// <summary>
    /// Checks that a nullable property is greater than a value. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> GreaterThan<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, TProperty valueToCompare)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new GreaterThanValidator<T, TProperty>(valueToCompare)));
    }

    /// <summary>
    /// Checks that the property is greater than another property.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> GreaterThan<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new GreaterThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that the property is greater than another, nullable property. When the other property is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> GreaterThan<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new GreaterThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that a nullable property is greater than another property. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> GreaterThan<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new GreaterThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that a nullable property is greater than another, nullable property. When either is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> GreaterThan<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new GreaterThanValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that the property is greater than or equal to a value. Default message: <c>'{PropertyName}' must be greater than or equal to '{ComparisonValue}'.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> GreaterThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty valueToCompare)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new GreaterThanOrEqualValidator<T, TProperty>(valueToCompare));
    }

    /// <summary>
    /// Checks that a nullable property is greater than or equal to a value. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="valueToCompare">The value to compare with.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> GreaterThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, TProperty valueToCompare)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new GreaterThanOrEqualValidator<T, TProperty>(valueToCompare)));
    }

    /// <summary>
    /// Checks that the property is greater than or equal to another property.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> GreaterThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new GreaterThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that the property is greater than or equal to another, nullable property. When the other property is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> GreaterThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new GreaterThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName));
    }

    /// <summary>
    /// Checks that a nullable property is greater than or equal to another property. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> GreaterThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.From(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new GreaterThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that a nullable property is greater than or equal to another, nullable property. When either is <see langword="null"/>, the value is valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="expression">Selects the other property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> GreaterThanOrEqualTo<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Expression<Func<T, TProperty?>> expression)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        var comparand = Comparand<T>.FromNullable(expression);
        return ruleBuilder.SetValidator(new NullableComparisonValidator<T, TProperty>(new GreaterThanOrEqualValidator<T, TProperty>(comparand.Func, comparand.Member, comparand.DisplayName)));
    }

    /// <summary>
    /// Checks that the property is between two bounds, bounds included. <see langword="null"/> values are valid.
    /// Default message: <c>'{PropertyName}' must be between {From} and {To}. You entered {PropertyValue}.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="from">The lower bound.</param>
    /// <param name="to">The upper bound.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> InclusiveBetween<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty from, TProperty to)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new InclusiveBetweenValidator<T, TProperty>(from, to));
    }

    /// <summary>
    /// Checks that a nullable property is between two bounds, bounds included. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="from">The lower bound.</param>
    /// <param name="to">The upper bound.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> InclusiveBetween<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, TProperty from, TProperty to)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullableRangeValidator<T, TProperty>(new InclusiveBetweenValidator<T, TProperty>(from, to)));
    }

    /// <summary>
    /// Checks that the property is between two bounds, bounds excluded. <see langword="null"/> values are valid.
    /// Default message: <c>'{PropertyName}' must be between {From} and {To} (exclusive). You entered {PropertyValue}.</c>
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="from">The lower bound.</param>
    /// <param name="to">The upper bound.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> ExclusiveBetween<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, TProperty from, TProperty to)
        where TProperty : IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new ExclusiveBetweenValidator<T, TProperty>(from, to));
    }

    /// <summary>
    /// Checks that a nullable property is between two bounds, bounds excluded. <see langword="null"/> values are valid.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The underlying type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="from">The lower bound.</param>
    /// <param name="to">The upper bound.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> ExclusiveBetween<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, TProperty from, TProperty to)
        where TProperty : struct, IComparable<TProperty>, IComparable
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.SetValidator(new NullableRangeValidator<T, TProperty>(new ExclusiveBetweenValidator<T, TProperty>(from, to)));
    }

    private static string GetComparisonDisplayName<T>(MemberInfo? member, LambdaExpression expression) =>
        ValidatorOptions.Global.DisplayNameResolver(typeof(T), member, expression)
        ?? ValidatorOptions.Global.PropertyNameResolver(typeof(T), member, expression)?.SplitPascalCase()
        ?? string.Empty;

    /// <summary>
    /// The other property of a comparison: how to read it, and how to name it in messages.
    /// </summary>
    private readonly record struct ComparandInfo<T, TProperty>(Func<T, (bool HasValue, TProperty Value)> Func, MemberInfo? Member, string DisplayName);

    /// <summary>
    /// Creates the <see cref="ComparandInfo{T, TProperty}"/> of a property expression.
    /// </summary>
    private static class Comparand<T>
    {
        public static ComparandInfo<T, TProperty> From<TProperty>(Expression<Func<T, TProperty>> expression)
        {
            ArgumentNullException.ThrowIfNull(expression);

            var accessor = AccessorCache<T>.GetCachedAccessor(expression, "Compare");
            var member = expression.GetMember();

            return new ComparandInfo<T, TProperty>(instance => (true, accessor(instance)), member, GetComparisonDisplayName<T>(member, expression));
        }

        public static ComparandInfo<T, TProperty> FromNullable<TProperty>(Expression<Func<T, TProperty?>> expression)
            where TProperty : struct
        {
            ArgumentNullException.ThrowIfNull(expression);

            var accessor = AccessorCache<T>.GetCachedAccessor(expression, "Compare");
            var member = expression.GetMember();

            return new ComparandInfo<T, TProperty>(
                instance => accessor(instance) is { } value ? (true, value) : (false, default),
                member,
                GetComparisonDisplayName<T>(member, expression));
        }
    }
}
