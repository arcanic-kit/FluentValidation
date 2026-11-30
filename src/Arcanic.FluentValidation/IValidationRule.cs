using System.Linq.Expressions;
using System.Reflection;

namespace Arcanic.FluentValidation;

/// <summary>
/// A rule of a validator: the validators applied to one property (or to each element of a collection property).
/// </summary>
public interface IValidationRule
{
    /// <summary>
    /// Gets the components of the rule, one per validator, in declaration order.
    /// </summary>
    IEnumerable<IRuleComponent> Components { get; }

    /// <summary>
    /// Gets or sets the names of the rule sets the rule belongs to. Empty when the rule is not in a rule set.
    /// </summary>
    string[] RuleSets { get; set; }

    /// <summary>
    /// Gets or sets the property name used to build failure paths, or <see langword="null"/> if it could not be determined from the expression.
    /// </summary>
    string? PropertyName { get; set; }

    /// <summary>
    /// Gets the member the rule validates, if the expression is a member access.
    /// </summary>
    MemberInfo? Member { get; }

    /// <summary>
    /// Gets the expression that selects the validated property, if any.
    /// </summary>
    LambdaExpression? Expression { get; }

    /// <summary>
    /// Gets the type of the value each component validates.
    /// </summary>
    Type TypeToValidate { get; }

    /// <summary>
    /// Gets a value indicating whether any component has a synchronous condition.
    /// </summary>
    bool HasCondition { get; }

    /// <summary>
    /// Gets a value indicating whether any component has an asynchronous condition.
    /// </summary>
    bool HasAsyncCondition { get; }

    /// <summary>
    /// Gets the rules that run only when this rule succeeds.
    /// </summary>
    IEnumerable<IValidationRule> DependentRules { get; }

    /// <summary>
    /// Gets the display name used in error messages.
    /// </summary>
    /// <param name="context">The current validation context, used by display names set with a function. Can be <see langword="null"/>.</param>
    /// <returns>The display name, or <see langword="null"/> if none could be determined.</returns>
    string? GetDisplayName(IValidationContext? context);
}

/// <summary>
/// A rule of a validator for <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public interface IValidationRule<T> : IValidationRule
{
    /// <summary>
    /// Gets the component of the validator declared last, which is the one configured by <c>WithMessage</c>, <c>WithErrorCode</c> and similar methods.
    /// </summary>
    IRuleComponent<T>? Current { get; }

    /// <summary>
    /// Gets or sets the cascade mode between the components of this rule.
    /// </summary>
    CascadeMode CascadeMode { get; set; }

    /// <summary>
    /// Gets the typed components of the rule.
    /// </summary>
    IEnumerable<IRuleComponent<T>> TypedComponents { get; }

    /// <summary>
    /// Sets a fixed display name.
    /// </summary>
    /// <param name="name">The display name.</param>
    void SetDisplayName(string name);

    /// <summary>
    /// Sets a function that computes the display name from the validation context.
    /// </summary>
    /// <param name="factory">The function that returns the display name.</param>
    void SetDisplayName(Func<ValidationContext<T>, string> factory);

    /// <summary>
    /// Adds a synchronous condition to the components of the rule.
    /// </summary>
    /// <param name="predicate">The condition. The components only run when it returns <see langword="true"/>.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all components or only to the last one.</param>
    void ApplyCondition(Func<ValidationContext<T>, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators);

    /// <summary>
    /// Adds an asynchronous condition to the components of the rule.
    /// </summary>
    /// <param name="predicate">The condition. The components only run when it returns <see langword="true"/>.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all components or only to the last one.</param>
    void ApplyAsyncCondition(Func<ValidationContext<T>, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators);
}
