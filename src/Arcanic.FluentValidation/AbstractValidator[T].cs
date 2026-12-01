using System.Collections;
using System.Diagnostics;
using System.Linq.Expressions;
using Arcanic.FluentValidation.Internal;
using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation;

/// <summary>
/// Base class of validators. Declare the rules in the constructor of a derived class with <see cref="RuleFor{TProperty}"/>,
/// <see cref="RuleForEach{TElement}"/> and the other rule methods.
/// </summary>
/// <typeparam name="T">The type of object to validate.</typeparam>
/// <example>
/// <code>
/// public class CustomerValidator : AbstractValidator&lt;Customer&gt;
/// {
///     public CustomerValidator()
///     {
///         RuleFor(x =&gt; x.Name).NotEmpty().MaximumLength(100);
///         RuleFor(x =&gt; x.Email).EmailAddress().When(x =&gt; x.Email != null);
///     }
/// }
/// </code>
/// </example>
public abstract class AbstractValidator<T> : IValidator<T>, IEnumerable<IValidationRule>
{
    private readonly List<IValidationRuleInternal<T>> _rules = [];
    private readonly List<List<IValidationRuleInternal<T>>> _captures = [];
    private List<IValidationRuleInternal<T>>? _ruleTarget;
    private Func<CascadeMode> _classLevelCascadeMode = () => ValidatorOptions.Global.DefaultClassLevelCascadeMode;
    private Func<CascadeMode> _ruleLevelCascadeMode = () => ValidatorOptions.Global.DefaultRuleLevelCascadeMode;

    /// <summary>
    /// Gets or sets the cascade mode between the rules of this validator: with <see cref="CascadeMode.Stop"/>,
    /// the remaining rules are skipped after the first rule that fails.
    /// Defaults to <see cref="ValidatorConfiguration.DefaultClassLevelCascadeMode"/>.
    /// </summary>
    public CascadeMode ClassLevelCascadeMode
    {
        get => _classLevelCascadeMode();
        set => _classLevelCascadeMode = () => value;
    }

    /// <summary>
    /// Gets or sets the default cascade mode between the validators of each rule of this validator: with <see cref="CascadeMode.Stop"/>,
    /// the remaining validators of a rule are skipped after the first one that fails. A rule can override it with <c>Cascade</c>.
    /// Defaults to <see cref="ValidatorConfiguration.DefaultRuleLevelCascadeMode"/>.
    /// </summary>
    public CascadeMode RuleLevelCascadeMode
    {
        get => _ruleLevelCascadeMode();
        set => _ruleLevelCascadeMode = () => value;
    }

    /// <inheritdoc />
    public ValidationResult Validate(T instance) => Validate(new ValidationContext<T>(instance));

    /// <inheritdoc />
    public Task<ValidationResult> ValidateAsync(T instance, CancellationToken cancellation = default) =>
        ValidateAsync(new ValidationContext<T>(instance), cancellation);

    /// <inheritdoc />
    ValidationResult IValidator.Validate(IValidationContext context) =>
        Validate(ValidationContext<T>.GetFromNonGenericContext(context));

    /// <inheritdoc />
    Task<ValidationResult> IValidator.ValidateAsync(IValidationContext context, CancellationToken cancellation) =>
        ValidateAsync(ValidationContext<T>.GetFromNonGenericContext(context), cancellation);

    /// <summary>
    /// Validates the instance of a validation context.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <returns>The result of the validation.</returns>
    /// <exception cref="AsyncValidatorInvokedSynchronouslyException">A rule or condition that ran is asynchronous.</exception>
    public virtual ValidationResult Validate(ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.IsAsync = false;
        var result = ValidateInternalAsync(context, useAsync: false, CancellationToken.None);

        // Without asynchronous work, the task has already completed.
        Debug.Assert(result.IsCompleted, "A synchronous validation must complete synchronously.");
        return result.GetAwaiter().GetResult();
    }

    /// <summary>
    /// Asynchronously validates the instance of a validation context.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="cancellation">A token to cancel the validation.</param>
    /// <returns>A task whose result is the result of the validation.</returns>
    public virtual async Task<ValidationResult> ValidateAsync(ValidationContext<T> context, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.IsAsync = true;
        return await ValidateInternalAsync(context, useAsync: true, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public virtual bool CanValidateInstancesOfType(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        return typeof(T).IsAssignableFrom(type);
    }

    /// <summary>
    /// Creates a descriptor that lists the rules and validators of this validator, by member.
    /// </summary>
    /// <returns>The descriptor.</returns>
    public virtual IValidatorDescriptor CreateDescriptor() => new ValidatorDescriptor<T>(_rules);

    /// <summary>
    /// Returns an enumerator over the rules of this validator.
    /// </summary>
    /// <returns>The enumerator.</returns>
    public IEnumerator<IValidationRule> GetEnumerator() => _rules.Cast<IValidationRule>().GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Declares a rule for a property.
    /// </summary>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="expression">Selects the property, for example <c>x =&gt; x.Name</c> or <c>x =&gt; x.Address.Line1</c>.</param>
    /// <returns>A builder to add validators to the rule.</returns>
    public IRuleBuilderInitial<T, TProperty> RuleFor<TProperty>(Expression<Func<T, TProperty>> expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var rule = PropertyRule<T, TProperty>.Create(expression, () => RuleLevelCascadeMode);
        AddRule(rule);

        return new RuleBuilder<T, TProperty>(rule, this);
    }

    /// <summary>
    /// Declares a rule whose validators check each element of a collection property.
    /// </summary>
    /// <typeparam name="TElement">The type of the elements.</typeparam>
    /// <param name="expression">Selects the collection. A <see langword="null"/> collection is skipped.</param>
    /// <returns>A builder to add validators to the rule.</returns>
    public IRuleBuilderInitialCollection<T, TElement> RuleForEach<TElement>(Expression<Func<T, IEnumerable<TElement>?>> expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var rule = CollectionPropertyRule<T, TElement>.Create(expression, () => RuleLevelCascadeMode);
        AddRule(rule);

        return new RuleBuilder<T, TElement>(rule, this);
    }

    /// <summary>
    /// Declares a rule for a value computed from a property. Failures use the property's name and path.
    /// </summary>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <typeparam name="TTransformed">The type of the computed value.</typeparam>
    /// <param name="from">Selects the property.</param>
    /// <param name="to">Computes the value to validate from the property value.</param>
    /// <returns>A builder to add validators to the rule.</returns>
    public IRuleBuilderInitial<T, TTransformed> Transform<TProperty, TTransformed>(Expression<Func<T, TProperty>> from, Func<TProperty, TTransformed> to)
    {
        ArgumentNullException.ThrowIfNull(to);

        return Transform(from, (_, value) => to(value));
    }

    /// <summary>
    /// Declares a rule for a value computed from the validated object and a property. Failures use the property's name and path.
    /// </summary>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <typeparam name="TTransformed">The type of the computed value.</typeparam>
    /// <param name="from">Selects the property.</param>
    /// <param name="to">Computes the value to validate from the validated object and the property value.</param>
    /// <returns>A builder to add validators to the rule.</returns>
    public IRuleBuilderInitial<T, TTransformed> Transform<TProperty, TTransformed>(Expression<Func<T, TProperty>> from, Func<T, TProperty, TTransformed> to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        var accessor = AccessorCache<T>.GetCachedAccessor(from);
        var rule = new PropertyRule<T, TTransformed>(from.GetMember(), instance => to(instance, accessor(instance)), from, () => RuleLevelCascadeMode);
        AddRule(rule);

        return new RuleBuilder<T, TTransformed>(rule, this);
    }

    /// <summary>
    /// Declares a rule for values computed from each element of a collection property.
    /// </summary>
    /// <typeparam name="TElement">The type of the elements.</typeparam>
    /// <typeparam name="TTransformed">The type of the computed values.</typeparam>
    /// <param name="expression">Selects the collection. A <see langword="null"/> collection is skipped.</param>
    /// <param name="to">Computes the value to validate from an element.</param>
    /// <returns>A builder to add validators to the rule.</returns>
    public IRuleBuilderInitialCollection<T, TTransformed> TransformForEach<TElement, TTransformed>(Expression<Func<T, IEnumerable<TElement>?>> expression, Func<TElement, TTransformed> to)
    {
        ArgumentNullException.ThrowIfNull(to);

        return TransformForEach(expression, (_, element) => to(element));
    }

    /// <summary>
    /// Declares a rule for values computed from the validated object and each element of a collection property.
    /// </summary>
    /// <typeparam name="TElement">The type of the elements.</typeparam>
    /// <typeparam name="TTransformed">The type of the computed values.</typeparam>
    /// <param name="expression">Selects the collection. A <see langword="null"/> collection is skipped.</param>
    /// <param name="to">Computes the value to validate from the validated object and an element.</param>
    /// <returns>A builder to add validators to the rule.</returns>
    public IRuleBuilderInitialCollection<T, TTransformed> TransformForEach<TElement, TTransformed>(Expression<Func<T, IEnumerable<TElement>?>> expression, Func<T, TElement, TTransformed> to)
    {
        ArgumentNullException.ThrowIfNull(expression);
        ArgumentNullException.ThrowIfNull(to);

        var accessor = AccessorCache<T>.GetCachedAccessor(expression, "ForEach");
        var rule = new CollectionPropertyRule<T, TTransformed>(
            expression.GetMember(),
            instance => accessor(instance)?.Select(element => to(instance, element)),
            expression,
            () => RuleLevelCascadeMode);
        AddRule(rule);

        return new RuleBuilder<T, TTransformed>(rule, this);
    }

    /// <summary>
    /// Declares rules that belong to one or more rule sets. They only run when the rule set is requested, for example with
    /// <c>validator.Validate(instance, options =&gt; options.IncludeRuleSets("Create"))</c>.
    /// </summary>
    /// <param name="ruleSetName">The name of the rule set. Separate several names with commas.</param>
    /// <param name="action">Declares the rules.</param>
    public void RuleSet(string ruleSetName, Action action)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleSetName);
        ArgumentNullException.ThrowIfNull(action);

        var ruleSetNames = ruleSetName.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var rule in CaptureRules(action))
        {
            rule.RuleSets = rule.RuleSets.Union(ruleSetNames, StringComparer.OrdinalIgnoreCase).ToArray();
        }
    }

    /// <summary>
    /// Declares rules that only run when a condition on the validated object is met.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is not met.</returns>
    public IConditionBuilder When(Func<T, bool> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return When((instance, _) => predicate(instance), action);
    }

    /// <summary>
    /// Declares rules that only run when a condition on the validated object and the context is met.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is not met.</returns>
    public IConditionBuilder When(Func<T, ValidationContext<T>, bool> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(action);

        var key = new object();
        Func<ValidationContext<T>, bool> evaluate = context => predicate(context.InstanceToValidate, context);
        Func<ValidationContext<T>, bool> condition = context => context.EvaluateSharedCondition(key, evaluate);

        foreach (var rule in CaptureRules(action))
        {
            rule.ApplyCondition(condition);
        }

        return new ConditionOtherwiseBuilder(this, context => !condition(context), null);
    }

    /// <summary>
    /// Declares rules that only run when a condition on the validated object is not met.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is met.</returns>
    public IConditionBuilder Unless(Func<T, bool> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return When((instance, _) => !predicate(instance), action);
    }

    /// <summary>
    /// Declares rules that only run when a condition on the validated object and the context is not met.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is met.</returns>
    public IConditionBuilder Unless(Func<T, ValidationContext<T>, bool> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return When((instance, context) => !predicate(instance, context), action);
    }

    /// <summary>
    /// Declares rules that only run when an asynchronous condition on the validated object is met. The validator must then be run with <c>ValidateAsync</c>.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is not met.</returns>
    public IConditionBuilder WhenAsync(Func<T, CancellationToken, Task<bool>> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return WhenAsync((instance, _, cancellation) => predicate(instance, cancellation), action);
    }

    /// <summary>
    /// Declares rules that only run when an asynchronous condition on the validated object and the context is met.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is not met.</returns>
    public IConditionBuilder WhenAsync(Func<T, ValidationContext<T>, CancellationToken, Task<bool>> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(action);

        var key = new object();
        Func<ValidationContext<T>, CancellationToken, Task<bool>> evaluate = (context, cancellation) => predicate(context.InstanceToValidate, context, cancellation);
        Func<ValidationContext<T>, CancellationToken, Task<bool>> condition = (context, cancellation) => context.EvaluateSharedConditionAsync(key, evaluate, cancellation);

        foreach (var rule in CaptureRules(action))
        {
            rule.ApplyAsyncCondition(condition);
        }

        return new ConditionOtherwiseBuilder(this, null, async (context, cancellation) => !await condition(context, cancellation).ConfigureAwait(false));
    }

    /// <summary>
    /// Declares rules that only run when an asynchronous condition on the validated object is not met.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is met.</returns>
    public IConditionBuilder UnlessAsync(Func<T, CancellationToken, Task<bool>> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return WhenAsync(async (instance, _, cancellation) => !await predicate(instance, cancellation).ConfigureAwait(false), action);
    }

    /// <summary>
    /// Declares rules that only run when an asynchronous condition on the validated object and the context is not met.
    /// </summary>
    /// <param name="predicate">The condition.</param>
    /// <param name="action">Declares the rules.</param>
    /// <returns>A builder to declare the rules that run when the condition is met.</returns>
    public IConditionBuilder UnlessAsync(Func<T, ValidationContext<T>, CancellationToken, Task<bool>> predicate, Action action)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return WhenAsync(async (instance, context, cancellation) => !await predicate(instance, context, cancellation).ConfigureAwait(false), action);
    }

    /// <summary>
    /// Runs the rules of another validator of the same type as part of this one.
    /// </summary>
    /// <param name="rulesToInclude">The validator to include.</param>
    public void Include(IValidator<T> rulesToInclude)
    {
        ArgumentNullException.ThrowIfNull(rulesToInclude);

        AddRule(new IncludeRule<T>(_ => rulesToInclude, rulesToInclude.GetType(), () => RuleLevelCascadeMode));
    }

    /// <summary>
    /// Runs the rules of a validator created from the validated object as part of this one.
    /// </summary>
    /// <typeparam name="TValidator">The type of the validator to include.</typeparam>
    /// <param name="rulesToInclude">Creates the validator from the validated object.</param>
    public void Include<TValidator>(Func<T, TValidator> rulesToInclude)
        where TValidator : IValidator<T>
    {
        ArgumentNullException.ThrowIfNull(rulesToInclude);

        AddRule(new IncludeRule<T>(context => rulesToInclude(context.InstanceToValidate), typeof(TValidator), () => RuleLevelCascadeMode));
    }

    /// <summary>
    /// Runs before the rules. Override it to stop validation early, for example when the instance is <see langword="null"/>.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="result">The result of the validation. Failures added to its <see cref="ValidationResult.Errors"/> are reported.</param>
    /// <returns><see langword="true"/> to run the rules; <see langword="false"/> to return <paramref name="result"/> immediately.</returns>
    protected virtual bool PreValidate(ValidationContext<T> context, ValidationResult result) => true;

    /// <summary>
    /// Throws the exception of a failed validation that was asked to throw, for example by <c>ValidateAndThrow</c>.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="result">The failed result.</param>
    /// <exception cref="ValidationException">Always thrown by the default implementation.</exception>
    protected virtual void RaiseValidationException(ValidationContext<T> context, ValidationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        throw new ValidationException(result.Errors);
    }

    /// <summary>
    /// Adds a rule to the validator, or to the dependent rules being declared.
    /// </summary>
    internal void AddRule(IValidationRuleInternal<T> rule)
    {
        (_ruleTarget ?? _rules).Add(rule);

        foreach (var capture in _captures)
        {
            capture.Add(rule);
        }
    }

    /// <summary>
    /// Runs an action that declares rules, and returns the rules it declared. The rules are still added to the validator.
    /// </summary>
    internal List<IValidationRuleInternal<T>> CaptureRules(Action action)
    {
        var captured = new List<IValidationRuleInternal<T>>();
        _captures.Add(captured);

        try
        {
            action();
        }
        finally
        {
            _captures.RemoveAt(_captures.Count - 1);
        }

        return captured;
    }

    /// <summary>
    /// Runs an action that declares dependent rules, and returns them. They are not added to the validator's own rules.
    /// </summary>
    internal List<IValidationRuleInternal<T>> CaptureDependentRules(Action action)
    {
        var previousTarget = _ruleTarget;
        var dependentRules = new List<IValidationRuleInternal<T>>();
        _ruleTarget = dependentRules;

        try
        {
            action();
        }
        finally
        {
            _ruleTarget = previousTarget;
        }

        return dependentRules;
    }

    private async ValueTask<ValidationResult> ValidateInternalAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation)
    {
        context.ValidatorType = GetType();

        var result = new ValidationResult(context.Failures);

        if (!PreValidate(context, result))
        {
            if (!result.IsValid && context.ThrowOnFailures)
            {
                RaiseValidationException(context, result);
            }

            return result;
        }

        if (context.InstanceToValidate is null)
        {
            throw new InvalidOperationException("Cannot pass a null model to Validate/ValidateAsync. The root model must be non-null.");
        }

        var classLevelCascadeMode = ClassLevelCascadeMode;

        foreach (var rule in _rules)
        {
            cancellation.ThrowIfCancellationRequested();

            var failuresBefore = context.Failures.Count;
            await rule.ValidateAsync(context, useAsync, cancellation).ConfigureAwait(false);

            if (classLevelCascadeMode == CascadeMode.Stop && context.Failures.Count > failuresBefore)
            {
                break;
            }
        }

        result.RuleSetsExecuted = GetRuleSetsExecuted(context);

        if (!result.IsValid && context.ThrowOnFailures)
        {
            RaiseValidationException(context, result);
        }

        return result;
    }

    // Rule set selectors record the rule sets of the rules that ran; without one, only the default rules can run.
    private static string[] GetRuleSetsExecuted(ValidationContext<T> context) =>
        context.RootContextData.TryGetValue(RulesetValidatorSelector.RuleSetsExecutedKey, out var value) && value is List<string> executed
            ? executed.ToArray()
            : [RulesetValidatorSelector.DefaultRuleSetName];

    private sealed class ConditionOtherwiseBuilder(
        AbstractValidator<T> validator,
        Func<ValidationContext<T>, bool>? inverseCondition,
        Func<ValidationContext<T>, CancellationToken, Task<bool>>? inverseAsyncCondition) : IConditionBuilder
    {
        public void Otherwise(Action action)
        {
            ArgumentNullException.ThrowIfNull(action);

            foreach (var rule in validator.CaptureRules(action))
            {
                if (inverseCondition is not null)
                {
                    rule.ApplyCondition(inverseCondition);
                }

                if (inverseAsyncCondition is not null)
                {
                    rule.ApplyAsyncCondition(inverseAsyncCondition);
                }
            }
        }
    }
}
