using System.Linq.Expressions;
using Arcanic.FluentValidation.Internal;

namespace Arcanic.FluentValidation;

/// <summary>
/// The options of rules and validators (<c>WithMessage</c>, <c>WithName</c>, <c>When</c>, ...), as extension methods of the rule builders.
/// </summary>
public static class DefaultValidatorOptions
{
    /// <summary>
    /// Gets the rule behind a rule builder, to configure it directly from a custom extension method.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the validated value.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <returns>The rule.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="ruleBuilder"/> was not created by a validator of this library.</exception>
    public static IValidationRule<T> Configurable<T, TProperty>(IRuleBuilder<T, TProperty> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder is IRuleBuilderInternal<T> builder
            ? builder.Rule
            : throw new InvalidOperationException($"The rule builder '{ruleBuilder.GetType().Name}' was not created by an AbstractValidator.");
    }

    /// <summary>
    /// Sets the cascade mode between the validators of the rule, overriding <see cref="AbstractValidator{T}.RuleLevelCascadeMode"/>.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="cascadeMode">The cascade mode.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderInitial<T, TProperty> Cascade<T, TProperty>(this IRuleBuilderInitial<T, TProperty> ruleBuilder, CascadeMode cascadeMode)
    {
        Configurable(ruleBuilder).CascadeMode = cascadeMode;
        return ruleBuilder;
    }

    /// <summary>
    /// Sets the cascade mode between the validators applied to each element, overriding <see cref="AbstractValidator{T}.RuleLevelCascadeMode"/>.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TElement">The type of the elements.</typeparam>
    /// <param name="ruleBuilder">The rule builder.</param>
    /// <param name="cascadeMode">The cascade mode.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderInitialCollection<T, TElement> Cascade<T, TElement>(this IRuleBuilderInitialCollection<T, TElement> ruleBuilder, CascadeMode cascadeMode)
    {
        Configurable(ruleBuilder).CascadeMode = cascadeMode;
        return ruleBuilder;
    }

    /// <summary>
    /// Sets the error message of the last validator. Placeholders such as <c>{PropertyName}</c> or <c>{PropertyValue}</c> are replaced.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="errorMessage">The message template.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithMessage<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(errorMessage);

        GetCurrent(rule).SetErrorMessage(errorMessage);
        return rule;
    }

    /// <summary>
    /// Sets a function that builds the error message of the last validator from the validated object.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="messageProvider">Builds the message template from the validated object.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithMessage<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, string> messageProvider)
    {
        ArgumentNullException.ThrowIfNull(messageProvider);

        GetCurrent(rule).SetErrorMessage((context, _) => messageProvider(context.InstanceToValidate));
        return rule;
    }

    /// <summary>
    /// Sets a function that builds the error message of the last validator from the validated object and the property value.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="messageProvider">Builds the message template from the validated object and the property value.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithMessage<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, TProperty, string> messageProvider)
    {
        ArgumentNullException.ThrowIfNull(messageProvider);

        GetCurrent(rule).SetErrorMessage((context, value) => messageProvider(context.InstanceToValidate, (TProperty)value!));
        return rule;
    }

    /// <summary>
    /// Sets the error code of the last validator, which replaces the default code (the validator name) in failures.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="errorCode">The error code.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithErrorCode<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, string errorCode)
    {
        ArgumentNullException.ThrowIfNull(errorCode);

        GetCurrent(rule).ErrorCode = errorCode;
        return rule;
    }

    /// <summary>
    /// Sets the display name of the property used in error messages. The property path of failures is unchanged.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="overridePropertyName">The display name.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithName<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, string overridePropertyName)
    {
        ArgumentNullException.ThrowIfNull(overridePropertyName);

        Configurable(rule).SetDisplayName(overridePropertyName);
        return rule;
    }

    /// <summary>
    /// Sets a function that computes the display name of the property from the validated object.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="nameProvider">Computes the display name.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithName<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, string> nameProvider)
    {
        ArgumentNullException.ThrowIfNull(nameProvider);

        Configurable(rule).SetDisplayName(context => nameProvider(context.InstanceToValidate));
        return rule;
    }

    /// <summary>
    /// Replaces the property name used in failure paths (and in messages, unless a display name is set with <c>WithName</c>).
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="propertyName">The property name.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> OverridePropertyName<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, string propertyName)
    {
        ArgumentNullException.ThrowIfNull(propertyName);

        Configurable(rule).PropertyName = propertyName;
        return rule;
    }

    /// <summary>
    /// Replaces the property name used in failure paths with the path of another property.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="expression">Selects the property whose path to use.</param>
    /// <returns>The rule builder.</returns>
    /// <exception cref="ArgumentException"><paramref name="expression"/> is not a member access.</exception>
    public static IRuleBuilderOptions<T, TProperty> OverridePropertyName<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Expression<Func<T, object?>> expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var propertyName = PropertyChain.FromExpression(expression).ToString();
        if (propertyName.Length == 0)
        {
            throw new ArgumentException("Cannot infer a property name from the expression. Use the overload that takes a string.", nameof(expression));
        }

        return rule.OverridePropertyName(propertyName);
    }

    /// <summary>
    /// Runs the validators of the rule only when a condition on the validated object is met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> When<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return rule.When((instance, _) => predicate(instance), applyConditionTo);
    }

    /// <summary>
    /// Runs the validators of the rule only when a condition on the validated object and the context is met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> When<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, ValidationContext<T>, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        Configurable(rule).ApplyCondition(context => predicate(context.InstanceToValidate, context), applyConditionTo);
        return rule;
    }

    /// <summary>
    /// Runs the validators of the rule only when a condition on the validated object is not met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> Unless<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return rule.When((instance, _) => !predicate(instance), applyConditionTo);
    }

    /// <summary>
    /// Runs the validators of the rule only when a condition on the validated object and the context is not met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> Unless<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, ValidationContext<T>, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return rule.When((instance, context) => !predicate(instance, context), applyConditionTo);
    }

    /// <summary>
    /// Runs the validators of the rule only when an asynchronous condition on the validated object is met.
    /// The validator must then be run with <c>ValidateAsync</c>.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WhenAsync<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return rule.WhenAsync((instance, _, cancellation) => predicate(instance, cancellation), applyConditionTo);
    }

    /// <summary>
    /// Runs the validators of the rule only when an asynchronous condition on the validated object and the context is met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WhenAsync<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, ValidationContext<T>, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        Configurable(rule).ApplyAsyncCondition((context, cancellation) => predicate(context.InstanceToValidate, context, cancellation), applyConditionTo);
        return rule;
    }

    /// <summary>
    /// Runs the validators of the rule only when an asynchronous condition on the validated object is not met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> UnlessAsync<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return rule.WhenAsync(async (instance, _, cancellation) => !await predicate(instance, cancellation).ConfigureAwait(false), applyConditionTo);
    }

    /// <summary>
    /// Runs the validators of the rule only when an asynchronous condition on the validated object and the context is not met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> UnlessAsync<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, ValidationContext<T>, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return rule.WhenAsync(async (instance, context, cancellation) => !await predicate(instance, context, cancellation).ConfigureAwait(false), applyConditionTo);
    }

    /// <summary>
    /// Runs the custom validator only when a condition on the validated object is met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptionsConditions<T, TProperty> When<T, TProperty>(this IRuleBuilderOptionsConditions<T, TProperty> rule, Func<T, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        Configurable(rule).ApplyCondition(context => predicate(context.InstanceToValidate), applyConditionTo);
        return rule;
    }

    /// <summary>
    /// Runs the custom validator only when a condition on the validated object is not met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptionsConditions<T, TProperty> Unless<T, TProperty>(this IRuleBuilderOptionsConditions<T, TProperty> rule, Func<T, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        Configurable(rule).ApplyCondition(context => !predicate(context.InstanceToValidate), applyConditionTo);
        return rule;
    }

    /// <summary>
    /// Runs the custom validator only when an asynchronous condition on the validated object is met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptionsConditions<T, TProperty> WhenAsync<T, TProperty>(this IRuleBuilderOptionsConditions<T, TProperty> rule, Func<T, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        Configurable(rule).ApplyAsyncCondition((context, cancellation) => predicate(context.InstanceToValidate, cancellation), applyConditionTo);
        return rule;
    }

    /// <summary>
    /// Runs the custom validator only when an asynchronous condition on the validated object is not met.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="applyConditionTo">Whether the condition applies to all preceding validators of the rule or only to the last one.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptionsConditions<T, TProperty> UnlessAsync<T, TProperty>(this IRuleBuilderOptionsConditions<T, TProperty> rule, Func<T, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        Configurable(rule).ApplyAsyncCondition(async (context, cancellation) => !await predicate(context.InstanceToValidate, cancellation).ConfigureAwait(false), applyConditionTo);
        return rule;
    }

    /// <summary>
    /// Sets the severity of the failures of the last validator.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="severity">The severity.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithSeverity<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Severity severity)
    {
        GetCurrent(rule).SeverityProvider = (_, _) => severity;
        return rule;
    }

    /// <summary>
    /// Sets a function that computes the severity of the failures of the last validator from the validated object.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="severityProvider">Computes the severity.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithSeverity<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, Severity> severityProvider)
    {
        ArgumentNullException.ThrowIfNull(severityProvider);

        GetCurrent(rule).SeverityProvider = (context, _) => severityProvider(context.InstanceToValidate);
        return rule;
    }

    /// <summary>
    /// Sets a function that computes the severity of the failures of the last validator from the validated object and the property value.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="severityProvider">Computes the severity.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithSeverity<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, TProperty, Severity> severityProvider)
    {
        ArgumentNullException.ThrowIfNull(severityProvider);

        GetCurrent(rule).SeverityProvider = (context, value) => severityProvider(context.InstanceToValidate, (TProperty)value!);
        return rule;
    }

    /// <summary>
    /// Attaches custom state, computed from the validated object, to the failures of the last validator.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="stateProvider">Computes the state.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithState<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, object?> stateProvider)
    {
        ArgumentNullException.ThrowIfNull(stateProvider);

        GetCurrent(rule).CustomStateProvider = (context, _) => stateProvider(context.InstanceToValidate);
        return rule;
    }

    /// <summary>
    /// Attaches custom state, computed from the validated object and the property value, to the failures of the last validator.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="stateProvider">Computes the state.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, TProperty> WithState<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, Func<T, TProperty, object?> stateProvider)
    {
        ArgumentNullException.ThrowIfNull(stateProvider);

        GetCurrent(rule).CustomStateProvider = (context, value) => stateProvider(context.InstanceToValidate, (TProperty)value!);
        return rule;
    }

    private static IRuleComponent<T> GetCurrent<T, TProperty>(IRuleBuilder<T, TProperty> ruleBuilder) =>
        Configurable(ruleBuilder).Current
        ?? throw new InvalidOperationException("This option must follow a validator, such as NotEmpty() or Must(...).");
}
