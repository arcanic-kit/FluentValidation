using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Gives access to the rule behind a builder, whatever the builder's property type.
/// Builders are covariant in their property type, so the static type of a builder doesn't always match its rule.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
internal interface IRuleBuilderInternal<T>
{
    IValidationRuleInternal<T> Rule { get; }

    AbstractValidator<T> ParentValidator { get; }
}

/// <summary>
/// The builder of a rule. It implements every builder interface; the static type returned to the caller decides which methods are available.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the validated value.</typeparam>
internal sealed class RuleBuilder<T, TProperty> :
    IRuleBuilderOptions<T, TProperty>,
    IRuleBuilderInitial<T, TProperty>,
    IRuleBuilderInitialCollection<T, TProperty>,
    IRuleBuilderOptionsConditions<T, TProperty>,
    IRuleBuilderInternal<T>
{
    public RuleBuilder(RuleBase<T, TProperty> rule, AbstractValidator<T> parentValidator)
    {
        TypedRule = rule;
        ParentValidator = parentValidator;
    }

    public RuleBase<T, TProperty> TypedRule { get; }

    public IValidationRuleInternal<T> Rule => TypedRule;

    public AbstractValidator<T> ParentValidator { get; }

    public IRuleBuilderOptions<T, TProperty> SetValidator(IPropertyValidator<T, TProperty> validator)
    {
        ArgumentNullException.ThrowIfNull(validator);

        TypedRule.AddValidator(validator);
        return this;
    }

    public IRuleBuilderOptions<T, TProperty> SetAsyncValidator(IAsyncPropertyValidator<T, TProperty> validator)
    {
        ArgumentNullException.ThrowIfNull(validator);

        TypedRule.AddAsyncValidator(validator);
        return this;
    }

    public IRuleBuilderOptions<T, TProperty> DependentRules(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        var dependentRules = ParentValidator.CaptureDependentRules(action);
        TypedRule.AddDependentRules(dependentRules);

        return this;
    }

    public IRuleBuilderInitialCollection<T, TProperty> Where(Func<TProperty, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        GetCollectionRule().Filter = predicate;
        return this;
    }

    public IRuleBuilderInitialCollection<T, TProperty> OverrideIndexer(Func<T, IEnumerable<TProperty>, TProperty, int, string> callback)
    {
        ArgumentNullException.ThrowIfNull(callback);

        GetCollectionRule().IndexBuilder = callback;
        return this;
    }

    private CollectionPropertyRule<T, TProperty> GetCollectionRule() =>
        TypedRule as CollectionPropertyRule<T, TProperty>
        ?? throw new InvalidOperationException("This option is only available on rules created with RuleForEach.");
}
