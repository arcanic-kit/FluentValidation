using Arcanic.FluentValidation.Internal;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

// The child validator methods extend IRuleBuilder<T, TProperty?>: for a nullable property such as Address?, TProperty is inferred
// as Address, so a validator of Address can be used without a nullability warning. Null values are never passed to child validators.
public static partial class DefaultValidatorExtensions
{
    /// <summary>
    /// Validates the property with another validator. Its failures are reported under the property path, as in <c>Address.Line1</c>.
    /// <see langword="null"/> values are skipped.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="validator">The validator of the property value.</param>
    /// <param name="ruleSets">The rule sets of <paramref name="validator"/> to run. Empty runs the rules selected by the current validation.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> SetValidator<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, IValidator<TProperty> validator, params string[] ruleSets)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(validator);

        var adaptor = new ChildValidatorAdaptor<T, TProperty?>(validator!, validator.GetType()) { RuleSets = ruleSets };

        return ruleBuilder.SetValidator(adaptor);
    }

    /// <summary>
    /// Validates the property with a validator created from the validated object. <see langword="null"/> values are skipped.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <typeparam name="TValidator">The type of the validator.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="validatorProvider">Creates the validator from the validated object.</param>
    /// <param name="ruleSets">The rule sets of the validator to run.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> SetValidator<T, TProperty, TValidator>(this IRuleBuilder<T, TProperty?> ruleBuilder, Func<T, TValidator> validatorProvider, params string[] ruleSets)
        where TValidator : IValidator<TProperty>
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(validatorProvider);

        var adaptor = new ChildValidatorAdaptor<T, TProperty?>((context, _) => validatorProvider(context.InstanceToValidate)!, typeof(TValidator))
        {
            RuleSets = ruleSets,
        };

        return ruleBuilder.SetValidator(adaptor);
    }

    /// <summary>
    /// Validates the property with a validator created from the validated object and the property value. <see langword="null"/> values are skipped.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <typeparam name="TValidator">The type of the validator.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="validatorProvider">Creates the validator from the validated object and the (non-null) property value.</param>
    /// <param name="ruleSets">The rule sets of the validator to run.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> SetValidator<T, TProperty, TValidator>(this IRuleBuilder<T, TProperty?> ruleBuilder, Func<T, TProperty, TValidator> validatorProvider, params string[] ruleSets)
        where TValidator : IValidator<TProperty>
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(validatorProvider);

        var adaptor = new ChildValidatorAdaptor<T, TProperty?>((context, value) => validatorProvider(context.InstanceToValidate, value!)!, typeof(TValidator))
        {
            RuleSets = ruleSets,
        };

        return ruleBuilder.SetValidator(adaptor);
    }

    /// <summary>
    /// Declares rules for the members of a complex property inline, without writing a separate validator class.
    /// Failures are reported under the property path, as in <c>Address.Line1</c>. <see langword="null"/> values are skipped.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="action">Declares the rules on a validator of the property.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty?> ChildRules<T, TProperty>(this IRuleBuilder<T, TProperty?> ruleBuilder, Action<InlineValidator<TProperty>> action)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(action);

        var parentRule = DefaultValidatorOptions.Configurable(ruleBuilder);
        var validator = new ChildRulesContainer<TProperty>(parentRule);
        action(validator);

        return ruleBuilder.SetValidator(validator);
    }

    /// <summary>
    /// Declares validators for each element of a collection property, after validators for the collection itself.
    /// Failures are reported with the element's index, as in <c>Orders[0]</c>. A <see langword="null"/> collection is skipped.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TElement">The type of the elements.</typeparam>
    /// <param name="ruleBuilder">The rule builder of the collection.</param>
    /// <param name="action">Adds validators for the elements.</param>
    /// <returns>A builder to configure the collection rule.</returns>
    public static IRuleBuilderOptions<T, IEnumerable<TElement>?> ForEach<T, TElement>(
        this IRuleBuilder<T, IEnumerable<TElement>?> ruleBuilder,
        Action<IRuleBuilderInitialCollection<IEnumerable<TElement>, TElement>> action)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(action);

        var parentRule = DefaultValidatorOptions.Configurable(ruleBuilder);
        var validator = new ChildRulesContainer<IEnumerable<TElement>>(parentRule);

        // The elements are validated by a collection rule of a nested validator of the collection. The nested validator adds the
        // collection's name to the path, so the collection rule itself adds only the index: Orders + [0].
        var elementRuleBuilder = validator.RuleForEach(collection => collection);
        var elementRule = DefaultValidatorOptions.Configurable(elementRuleBuilder);
        elementRule.PropertyName = string.Empty;
        elementRule.SetDisplayName(context => parentRule.GetDisplayName(context.ParentContext) ?? string.Empty);

        action(elementRuleBuilder);

        return ruleBuilder.SetValidator(validator);
    }

    /// <summary>
    /// Validates a property with a validator chosen from the runtime type of its value. Values whose exact type has no registered validator are not validated.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The declared type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="validatorConfiguration">Registers the validator of each derived type with <see cref="PolymorphicValidator{T, TBaseClass}.Add{TDerived}(IValidator{TDerived}, string[])"/>.</param>
    /// <returns>A builder to configure the validator.</returns>
    public static IRuleBuilderOptions<T, TProperty> SetInheritanceValidator<T, TProperty>(this IRuleBuilder<T, TProperty> ruleBuilder, Action<PolymorphicValidator<T, TProperty>> validatorConfiguration)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(validatorConfiguration);

        var validator = new PolymorphicValidator<T, TProperty>();
        validatorConfiguration(validator);

        return ruleBuilder.SetValidator(validator);
    }
}
