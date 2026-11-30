using Arcanic.FluentValidation.Internal;
using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation;

/// <summary>
/// The state of a validation run of an instance of <typeparamref name="T"/>: the instance, the failures found so far, the property
/// currently validated and the selector that decides which rules run.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class ValidationContext<T> : IValidationContextInternal
{
    private Func<ValidationContext<T>, string?>? _displayNameFactory;
    private string? _displayName;
    private bool _displayNameResolved;
    private Dictionary<object, bool>? _sharedConditionResults;
    private IDictionary<string, object?>? _rootContextData;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationContext{T}"/> class that runs the default rules.
    /// </summary>
    /// <param name="instanceToValidate">The instance to validate.</param>
    public ValidationContext(T instanceToValidate)
        : this(instanceToValidate, null, ValidatorOptions.Global.ValidatorSelectors.DefaultValidatorSelectorFactory())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationContext{T}"/> class.
    /// </summary>
    /// <param name="instanceToValidate">The instance to validate.</param>
    /// <param name="propertyChain">The path of the instance inside its root object, or <see langword="null"/> for a root object. It is copied.</param>
    /// <param name="validatorSelector">The selector that decides which rules run.</param>
    public ValidationContext(T instanceToValidate, PropertyChain? propertyChain, IValidatorSelector validatorSelector)
        : this(instanceToValidate, propertyChain, validatorSelector, [], ValidatorOptions.Global.MessageFormatterFactory())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationContext{T}"/> class that adds its failures to an existing list.
    /// </summary>
    /// <param name="instanceToValidate">The instance to validate.</param>
    /// <param name="propertyChain">The path of the instance inside its root object, or <see langword="null"/> for a root object. It is copied.</param>
    /// <param name="validatorSelector">The selector that decides which rules run.</param>
    /// <param name="failures">The list the failures are added to.</param>
    /// <param name="messageFormatter">The formatter used to build error messages.</param>
    public ValidationContext(T instanceToValidate, PropertyChain? propertyChain, IValidatorSelector validatorSelector, List<ValidationFailure> failures, MessageFormatter messageFormatter)
    {
        ArgumentNullException.ThrowIfNull(validatorSelector);
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(messageFormatter);

        InstanceToValidate = instanceToValidate;
        PropertyChain = new PropertyChain(propertyChain);
        Selector = validatorSelector;
        Failures = failures;
        MessageFormatter = messageFormatter;
    }

    /// <summary>
    /// Gets the instance being validated.
    /// </summary>
    public T InstanceToValidate { get; }

    /// <inheritdoc />
    object? IValidationContext.InstanceToValidate => InstanceToValidate;

    /// <inheritdoc />
    public IDictionary<string, object?> RootContextData
    {
        // Created on first use: child contexts receive their parent's dictionary instead.
        get => _rootContextData ??= new Dictionary<string, object?>();
        internal set => _rootContextData = value;
    }

    /// <summary>
    /// Gets the path of the instance inside the root object. Empty for the root object.
    /// </summary>
    public PropertyChain PropertyChain { get; internal set; }

    /// <summary>
    /// Gets the selector that decides which rules run.
    /// </summary>
    public IValidatorSelector Selector { get; }

    /// <summary>
    /// Gets the failures found so far. Child validators add their failures to the same list.
    /// </summary>
    public List<ValidationFailure> Failures { get; }

    /// <summary>
    /// Gets the formatter used to build the error message of the validator currently running.
    /// Validators add their placeholder values to it.
    /// </summary>
    public MessageFormatter MessageFormatter { get; }

    /// <inheritdoc />
    public IValidationContext? ParentContext { get; internal set; }

    /// <inheritdoc />
    public bool IsChildContext { get; internal set; }

    /// <inheritdoc />
    public bool IsChildCollectionContext { get; internal set; }

    /// <inheritdoc />
    public bool IsAsync { get; internal set; }

    /// <inheritdoc />
    public bool ThrowOnFailures { get; internal set; }

    /// <summary>
    /// Gets the full path of the property currently being validated, such as <c>Address.Line1</c> or <c>Orders[2]</c>.
    /// </summary>
    public string PropertyPath { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the display name of the property currently being validated.
    /// </summary>
    public string? DisplayName
    {
        get
        {
            if (!_displayNameResolved)
            {
                _displayName = _displayNameFactory?.Invoke(this);
                _displayNameResolved = true;
            }

            return _displayName;
        }
    }

    /// <summary>
    /// Gets the property name of the rule currently running, before the property chain is prepended.
    /// </summary>
    internal string? RawPropertyName { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether a collection rule is currently validating one of its elements,
    /// in which case the element's path is already part of <see cref="PropertyChain"/>.
    /// </summary>
    internal bool IsValidatingCollectionElement { get; set; }

    /// <summary>
    /// Gets or sets the type of the validator running this context, reported by <see cref="AsyncValidatorInvokedSynchronouslyException"/>.
    /// </summary>
    internal Type? ValidatorType { get; set; }

    /// <summary>
    /// Creates a context from a configuration of the validation, for example to run specific rule sets or properties.
    /// </summary>
    /// <param name="instanceToValidate">The instance to validate.</param>
    /// <param name="options">Configures the validation.</param>
    /// <returns>The validation context.</returns>
    public static ValidationContext<T> CreateWithOptions(T instanceToValidate, Action<ValidationStrategy<T>> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var strategy = new ValidationStrategy<T>();
        options(strategy);

        return strategy.BuildContext(instanceToValidate);
    }

    /// <summary>
    /// Gets a <see cref="ValidationContext{T}"/> from a context of another type. The returned context shares the failures,
    /// property chain, selector and root data of <paramref name="context"/>.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <returns><paramref name="context"/> itself if it already has the right type; otherwise an equivalent context.</returns>
    /// <exception cref="InvalidOperationException">The instance of <paramref name="context"/> is not a <typeparamref name="T"/>.</exception>
    /// <exception cref="NotSupportedException"><paramref name="context"/> was not created by this library.</exception>
    public static ValidationContext<T> GetFromNonGenericContext(IValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context is ValidationContext<T> typed)
        {
            return typed;
        }

        if (context.InstanceToValidate is not null and not T)
        {
            throw new InvalidOperationException(
                $"Cannot validate instances of type '{context.InstanceToValidate.GetType().Name}'. This validator can only validate instances of type '{typeof(T).Name}'.");
        }

        if (context is not IValidationContextInternal source)
        {
            throw new NotSupportedException($"Validation contexts of type '{context.GetType().Name}' are not supported. Use ValidationContext<T>.");
        }

        return new ValidationContext<T>((T)context.InstanceToValidate!, source.PropertyChain, source.Selector, source.Failures, ValidatorOptions.Global.MessageFormatterFactory())
        {
            RootContextData = context.RootContextData,
            ParentContext = context.ParentContext,
            IsChildContext = context.IsChildContext,
            IsChildCollectionContext = context.IsChildCollectionContext,
            IsAsync = context.IsAsync,
            ThrowOnFailures = context.ThrowOnFailures,
        };
    }

    /// <summary>
    /// Creates the context of a child validator that validates <paramref name="instanceToValidate"/>. The child context shares the failures,
    /// root data and message formatter of this context and starts from a copy of its property chain.
    /// </summary>
    /// <typeparam name="TChild">The type of the child instance.</typeparam>
    /// <param name="instanceToValidate">The child instance.</param>
    /// <param name="preserveParentContext">Whether the child context's <see cref="ParentContext"/> is this context.</param>
    /// <param name="selector">The selector of the child context, or <see langword="null"/> to use this context's selector.</param>
    /// <returns>The child context.</returns>
    public ValidationContext<TChild> CloneForChildValidator<TChild>(TChild instanceToValidate, bool preserveParentContext = false, IValidatorSelector? selector = null)
    {
        // The formatter is reset before each validator runs, so the parent and its children can use the same one.
        return new ValidationContext<TChild>(instanceToValidate, PropertyChain, selector ?? Selector, Failures, MessageFormatter)
        {
            IsChildContext = true,
            RootContextData = RootContextData,
            ParentContext = preserveParentContext ? this : null,
            IsAsync = IsAsync,
        };
    }

    /// <summary>
    /// Adds a failure.
    /// </summary>
    /// <param name="failure">The failure.</param>
    public void AddFailure(ValidationFailure failure)
    {
        ArgumentNullException.ThrowIfNull(failure);

        Failures.Add(failure);
    }

    /// <summary>
    /// Adds a failure for a property of the object at the end of <see cref="PropertyChain"/>. Placeholders in the message are replaced
    /// with the values added to <see cref="MessageFormatter"/>; append <c>PropertyName</c> yourself to use <c>{PropertyName}</c>.
    /// </summary>
    /// <param name="propertyName">The property name, relative to the object being validated.</param>
    /// <param name="errorMessage">The error message.</param>
    public void AddFailure(string propertyName, string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(errorMessage);

        AddFailureWithPath(PropertyChain.BuildPropertyPath(propertyName), errorMessage);
    }

    /// <summary>
    /// Adds a failure for the property currently being validated. Placeholders in the message are replaced
    /// with the values added to <see cref="MessageFormatter"/>; append <c>PropertyName</c> yourself to use <c>{PropertyName}</c>.
    /// </summary>
    /// <param name="errorMessage">The error message.</param>
    public void AddFailure(string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(errorMessage);

        AddFailureWithPath(PropertyPath, errorMessage);
    }

    /// <summary>
    /// Prepares the context before the validators of a rule run.
    /// </summary>
    /// <param name="propertyPath">The full path of the property.</param>
    /// <param name="displayNameFactory">Computes the display name of the property, on first use.</param>
    /// <param name="rawPropertyName">The property name of the rule.</param>
    internal void InitializeForPropertyValidator(string propertyPath, Func<ValidationContext<T>, string?>? displayNameFactory, string? rawPropertyName)
    {
        PropertyPath = propertyPath;
        _displayNameFactory = displayNameFactory;
        _displayName = null;
        _displayNameResolved = false;
        RawPropertyName = rawPropertyName;
    }

    /// <summary>
    /// Evaluates a condition shared by several rules (a top-level <c>When</c> block) once per validation context.
    /// </summary>
    /// <param name="key">Identifies the condition.</param>
    /// <param name="condition">The condition.</param>
    /// <returns>The result of the condition.</returns>
    internal bool EvaluateSharedCondition(object key, Func<ValidationContext<T>, bool> condition)
    {
        _sharedConditionResults ??= new Dictionary<object, bool>(ReferenceEqualityComparer.Instance);

        if (!_sharedConditionResults.TryGetValue(key, out var result))
        {
            result = condition(this);
            _sharedConditionResults[key] = result;
        }

        return result;
    }

    /// <summary>
    /// Evaluates an asynchronous condition shared by several rules (a top-level <c>WhenAsync</c> block) once per validation context.
    /// </summary>
    /// <param name="key">Identifies the condition.</param>
    /// <param name="condition">The condition.</param>
    /// <param name="cancellation">A token to cancel the evaluation.</param>
    /// <returns>A task whose result is the result of the condition.</returns>
    internal async Task<bool> EvaluateSharedConditionAsync(object key, Func<ValidationContext<T>, CancellationToken, Task<bool>> condition, CancellationToken cancellation)
    {
        _sharedConditionResults ??= new Dictionary<object, bool>(ReferenceEqualityComparer.Instance);

        if (!_sharedConditionResults.TryGetValue(key, out var result))
        {
            result = await condition(this, cancellation).ConfigureAwait(false);
            _sharedConditionResults[key] = result;
        }

        return result;
    }

    private void AddFailureWithPath(string propertyPath, string errorMessage) =>
        Failures.Add(new ValidationFailure(propertyPath, MessageFormatter.BuildMessage(errorMessage)));
}

/// <summary>
/// The members shared by every <see cref="ValidationContext{T}"/>, whatever its type argument.
/// </summary>
internal interface IValidationContextInternal : IValidationContext
{
    PropertyChain PropertyChain { get; }

    IValidatorSelector Selector { get; }

    List<ValidationFailure> Failures { get; }
}
