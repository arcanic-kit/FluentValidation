using System.Linq.Expressions;
using System.Reflection;
using Arcanic.FluentValidation.Results;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// The parts of a rule the engine needs to run it.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
internal interface IValidationRuleInternal<T> : IValidationRule<T>
{
    /// <summary>
    /// Runs the rule. In a synchronous validation (<paramref name="useAsync"/> is <see langword="false"/>) the returned task is already completed.
    /// </summary>
    ValueTask ValidateAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation);

    /// <summary>
    /// Adds rules that run only when this rule produces no failure.
    /// </summary>
    void AddDependentRules(IEnumerable<IValidationRuleInternal<T>> rules);
}

/// <summary>
/// Marks the rule created by <c>Include</c>.
/// </summary>
internal interface IIncludeRule;

/// <summary>
/// Base class of the rules: holds the components, the names and the options shared by every kind of rule.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TValue">The type of the value the components check: the property for a property rule, the element for a collection rule.</typeparam>
internal abstract class RuleBase<T, TValue> : IValidationRuleInternal<T>
{
    private readonly List<RuleComponent<T, TValue>> _components = [];
    private readonly string? _resolvedDisplayName;
    private List<IValidationRuleInternal<T>>? _dependentRules;
    private Func<CascadeMode> _cascadeMode;
    private string? _displayName;
    private Func<ValidationContext<T>, string>? _displayNameFactory;
    private string? _splitNameSource;
    private string? _splitName;

    protected RuleBase(MemberInfo? member, LambdaExpression? expression, Func<CascadeMode> cascadeMode, Type typeToValidate)
    {
        Member = member;
        Expression = expression;
        TypeToValidate = typeToValidate;
        _cascadeMode = cascadeMode;
        PropertyName = ValidatorOptions.Global.PropertyNameResolver(typeof(T), member, expression);
        _resolvedDisplayName = ValidatorOptions.Global.DisplayNameResolver(typeof(T), member, expression);
        DisplayNameFunc = GetDisplayName;
    }

    /// <inheritdoc />
    public MemberInfo? Member { get; }

    /// <inheritdoc />
    public LambdaExpression? Expression { get; }

    /// <inheritdoc />
    public Type TypeToValidate { get; }

    /// <inheritdoc />
    public string? PropertyName { get; set; }

    /// <inheritdoc />
    public string[] RuleSets { get; set; } = [];

    /// <inheritdoc />
    public CascadeMode CascadeMode
    {
        get => _cascadeMode();
        set => _cascadeMode = () => value;
    }

    /// <inheritdoc />
    public IEnumerable<IRuleComponent> Components => _components;

    /// <inheritdoc />
    public IEnumerable<IRuleComponent<T>> TypedComponents => _components;

    /// <inheritdoc />
    public IRuleComponent<T>? Current => _components.Count == 0 ? null : _components[^1];

    /// <inheritdoc />
    public bool HasCondition => _components.Exists(component => component.HasCondition);

    /// <inheritdoc />
    public bool HasAsyncCondition => _components.Exists(component => component.HasAsyncCondition);

    /// <inheritdoc />
    public IEnumerable<IValidationRule> DependentRules => _dependentRules ?? Enumerable.Empty<IValidationRule>();

    /// <summary>
    /// Gets the components of the rule.
    /// </summary>
    protected List<RuleComponent<T, TValue>> RuleComponents => _components;

    /// <summary>
    /// Gets a cached delegate of <see cref="GetDisplayName(ValidationContext{T})"/>, handed to the context so it resolves the name on first use.
    /// </summary>
    protected Func<ValidationContext<T>, string?> DisplayNameFunc { get; }

    /// <summary>
    /// Adds a validator. If it also implements <see cref="IAsyncPropertyValidator{T, TProperty}"/>, that implementation is used by <c>ValidateAsync</c>.
    /// </summary>
    public void AddValidator(IPropertyValidator<T, TValue> validator) =>
        _components.Add(new RuleComponent<T, TValue>(validator, validator as IAsyncPropertyValidator<T, TValue>));

    /// <summary>
    /// Adds an asynchronous validator. If it also implements <see cref="IPropertyValidator{T, TProperty}"/>, that implementation is used by <c>Validate</c>.
    /// </summary>
    public void AddAsyncValidator(IAsyncPropertyValidator<T, TValue> validator) =>
        _components.Add(new RuleComponent<T, TValue>(validator as IPropertyValidator<T, TValue>, validator));

    /// <inheritdoc />
    public void AddDependentRules(IEnumerable<IValidationRuleInternal<T>> rules)
    {
        _dependentRules ??= [];
        _dependentRules.AddRange(rules);
    }

    /// <inheritdoc />
    public void SetDisplayName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        _displayName = name;
        _displayNameFactory = null;
    }

    /// <inheritdoc />
    public void SetDisplayName(Func<ValidationContext<T>, string> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        _displayNameFactory = factory;
    }

    /// <inheritdoc />
    public string? GetDisplayName(IValidationContext? context) => GetDisplayName(context as ValidationContext<T>);

    /// <summary>
    /// Gets the display name: the name set with <c>WithName</c>, otherwise the one from <see cref="ValidatorConfiguration.DisplayNameResolver"/>,
    /// otherwise the property name split into words.
    /// </summary>
    public string? GetDisplayName(ValidationContext<T>? context)
    {
        if (_displayNameFactory is not null && context is not null)
        {
            return _displayNameFactory(context);
        }

        return _displayName ?? _resolvedDisplayName ?? GetSplitPropertyName();
    }

    /// <inheritdoc />
    public void ApplyCondition(Func<ValidationContext<T>, bool> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        if (applyConditionTo == ApplyConditionTo.CurrentValidator)
        {
            GetCurrentComponent().ApplyCondition(predicate);
            return;
        }

        foreach (var component in _components)
        {
            component.ApplyCondition(predicate);
        }

        foreach (var rule in _dependentRules ?? [])
        {
            rule.ApplyCondition(predicate, applyConditionTo);
        }
    }

    /// <inheritdoc />
    public void ApplyAsyncCondition(Func<ValidationContext<T>, CancellationToken, Task<bool>> predicate, ApplyConditionTo applyConditionTo = ApplyConditionTo.AllValidators)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        if (applyConditionTo == ApplyConditionTo.CurrentValidator)
        {
            GetCurrentComponent().ApplyAsyncCondition(predicate);
            return;
        }

        foreach (var component in _components)
        {
            component.ApplyAsyncCondition(predicate);
        }

        foreach (var rule in _dependentRules ?? [])
        {
            rule.ApplyAsyncCondition(predicate, applyConditionTo);
        }
    }

    /// <inheritdoc />
    public abstract ValueTask ValidateAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation);

    /// <summary>
    /// Gets the name used to build the property path, or throws when neither a property name nor a display name is available.
    /// Only collection rules need one: a property rule without a name is a model-level rule.
    /// </summary>
    protected string GetPropertyNameOrThrow(ValidationContext<T> context)
    {
        var name = PropertyName ?? GetDisplayName(context);

        return name ?? throw new InvalidOperationException(
            $"Property name could not be automatically determined for expression {Expression}. Please specify either a custom property name by calling 'WithName'.");
    }

    /// <summary>
    /// Creates the failure of a component that rejected a value, and lets <see cref="ValidatorConfiguration.OnFailureCreated"/> change it.
    /// </summary>
    protected ValidationFailure CreateValidationFailure(ValidationContext<T> context, TValue value, RuleComponent<T, TValue> component)
    {
        var errorCode = component.ErrorCode ?? ValidatorOptions.Global.ErrorCodeResolver(component.Validator);
        var formatter = context.MessageFormatter;

        formatter.AppendPropertyName(context.DisplayName);
        formatter.AppendPropertyValue(value);
        formatter.AppendArgument(MessageFormatter.PropertyPath, context.PropertyPath);

        var failure = new ValidationFailure(context.PropertyPath, component.GetErrorMessage(context, value, errorCode), value)
        {
            FormattedMessagePlaceholderValues = new Dictionary<string, object?>(formatter.PlaceholderValues),
            ErrorCode = errorCode,
            Severity = component.SeverityProvider?.Invoke(context, value) ?? ValidatorOptions.Global.Severity,
            CustomState = component.CustomStateProvider?.Invoke(context, value),
        };

        return ValidatorOptions.Global.OnFailureCreated(failure, context, value, this, component);
    }

    /// <summary>
    /// Runs the dependent rules.
    /// </summary>
    protected async ValueTask ValidateDependentRulesAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation)
    {
        if (_dependentRules is null)
        {
            return;
        }

        foreach (var rule in _dependentRules)
        {
            cancellation.ThrowIfCancellationRequested();
            await rule.ValidateAsync(context, useAsync, cancellation).ConfigureAwait(false);
        }
    }

    private RuleComponent<T, TValue> GetCurrentComponent() => _components.Count > 0
        ? _components[^1]
        : throw new InvalidOperationException("A condition can only be applied after a validator has been added to the rule.");

    private string? GetSplitPropertyName()
    {
        var propertyName = PropertyName;
        if (propertyName is null)
        {
            return null;
        }

        if (!ReferenceEquals(propertyName, _splitNameSource))
        {
            _splitName = propertyName.SplitPascalCase();
            _splitNameSource = propertyName;
        }

        return _splitName;
    }
}
