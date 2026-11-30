using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

/// <summary>
/// Builds a rule by adding validators to it. The built-in validators (<c>NotNull</c>, <c>Length</c>, ...) are extension methods of this interface.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the validated value.</typeparam>
public interface IRuleBuilder<T, out TProperty>
{
    /// <summary>
    /// Adds a property validator to the rule.
    /// </summary>
    /// <param name="validator">The validator.</param>
    /// <returns>A builder to configure the validator.</returns>
    IRuleBuilderOptions<T, TProperty> SetValidator(IPropertyValidator<T, TProperty> validator);

    /// <summary>
    /// Adds an asynchronous property validator to the rule.
    /// </summary>
    /// <param name="validator">The validator.</param>
    /// <returns>A builder to configure the validator.</returns>
    IRuleBuilderOptions<T, TProperty> SetAsyncValidator(IAsyncPropertyValidator<T, TProperty> validator);
}

/// <summary>
/// The builder returned by <c>RuleFor</c>, before any validator is added.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public interface IRuleBuilderInitial<T, out TProperty> : IRuleBuilder<T, TProperty>;

/// <summary>
/// The builder returned after a validator is added. Options such as <c>WithMessage</c> or <c>When</c> configure that validator.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the validated value.</typeparam>
public interface IRuleBuilderOptions<T, out TProperty> : IRuleBuilder<T, TProperty>
{
    /// <summary>
    /// Declares rules that run only when this rule produces no failure.
    /// </summary>
    /// <param name="action">Declares the dependent rules, with <c>RuleFor</c> and the other rule methods of the validator.</param>
    /// <returns>This builder.</returns>
    IRuleBuilderOptions<T, TProperty> DependentRules(Action action);
}

/// <summary>
/// The builder returned by <c>Custom</c>: only conditions can be added, since the custom validator creates its own failures.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the validated value.</typeparam>
public interface IRuleBuilderOptionsConditions<T, out TProperty> : IRuleBuilder<T, TProperty>;

/// <summary>
/// The builder returned by <c>RuleForEach</c>, before any validator is added. Validators check each element of the collection.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TElement">The type of the elements.</typeparam>
public interface IRuleBuilderInitialCollection<T, out TElement> : IRuleBuilder<T, TElement>
{
    /// <summary>
    /// Only validates the elements that match a predicate. Failure paths still use each element's index in the whole collection.
    /// </summary>
    /// <param name="predicate">The filter.</param>
    /// <returns>This builder.</returns>
    IRuleBuilderInitialCollection<T, TElement> Where(Func<TElement, bool> predicate);

    /// <summary>
    /// Replaces the default <c>[index]</c> of failure paths, for example with a key.
    /// </summary>
    /// <param name="callback">Builds the indexer from the validated object, the collection, the element and its index.
    /// Its result is appended to the property name as is, so include the brackets.</param>
    /// <returns>This builder.</returns>
    IRuleBuilderInitialCollection<T, TElement> OverrideIndexer(Func<T, IEnumerable<TElement>, TElement, int, string> callback);
}

/// <summary>
/// Adds an <c>Otherwise</c> block to a <c>When</c> or <c>Unless</c> block.
/// </summary>
public interface IConditionBuilder
{
    /// <summary>
    /// Declares rules that run when the condition of the preceding block is not met.
    /// </summary>
    /// <param name="action">Declares the rules.</param>
    void Otherwise(Action action);
}
