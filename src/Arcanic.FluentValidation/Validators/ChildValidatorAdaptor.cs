namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Runs another validator on the property value (<c>SetValidator</c>). The child's failures are added to the current validation,
/// with paths prefixed by the property path. <see langword="null"/> values are skipped.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class ChildValidatorAdaptor<T, TProperty> : IPropertyValidator<T, TProperty>, IAsyncPropertyValidator<T, TProperty>, IChildValidatorAdaptor
{
    private readonly IValidator? _validator;
    private readonly Func<ValidationContext<T>, TProperty, IValidator?>? _validatorProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChildValidatorAdaptor{T, TProperty}"/> class with a validator instance.
    /// </summary>
    /// <param name="validator">The validator of the property value.</param>
    /// <param name="validatorType">The type of the validator.</param>
    public ChildValidatorAdaptor(IValidator<TProperty> validator, Type validatorType)
        : this(validatorType)
    {
        ArgumentNullException.ThrowIfNull(validator);

        _validator = validator;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ChildValidatorAdaptor{T, TProperty}"/> class with a function that provides the validator.
    /// </summary>
    /// <param name="validatorProvider">Returns the validator from the context and the property value. Returning <see langword="null"/> skips validation.</param>
    /// <param name="validatorType">The type of the validator.</param>
    public ChildValidatorAdaptor(Func<ValidationContext<T>, TProperty, IValidator<TProperty>?> validatorProvider, Type validatorType)
        : this(validatorType)
    {
        ArgumentNullException.ThrowIfNull(validatorProvider);

        _validatorProvider = validatorProvider;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ChildValidatorAdaptor{T, TProperty}"/> class for a derived class that overrides
    /// <see cref="GetValidator"/>.
    /// </summary>
    /// <param name="validatorType">The type of the validator.</param>
    protected ChildValidatorAdaptor(Type validatorType)
    {
        ArgumentNullException.ThrowIfNull(validatorType);

        ValidatorType = validatorType;
    }

    /// <inheritdoc />
    public virtual string Name => "ChildValidatorAdaptor";

    /// <inheritdoc />
    public Type ValidatorType { get; }

    /// <summary>
    /// Gets or sets the rule sets of the child validator to run. Empty or <see langword="null"/> runs the rules selected by the current validation.
    /// </summary>
    public string[]? RuleSets { get; set; }

    /// <inheritdoc />
    public virtual string GetDefaultMessageTemplate(string errorCode) => string.Empty;

    /// <inheritdoc />
    public virtual bool IsValid(ValidationContext<T> context, TProperty value)
    {
        if (value is null)
        {
            return true;
        }

        var validator = GetValidator(context, value);
        validator?.Validate(CreateChildContext(context, value, GetRuleSets(context, value)));

        // The child's failures are already in the shared list: the adaptor itself never fails.
        return true;
    }

    /// <inheritdoc />
    public virtual async Task<bool> IsValidAsync(ValidationContext<T> context, TProperty value, CancellationToken cancellation)
    {
        if (value is null)
        {
            return true;
        }

        var validator = GetValidator(context, value);
        if (validator is not null)
        {
            await validator.ValidateAsync(CreateChildContext(context, value, GetRuleSets(context, value)), cancellation).ConfigureAwait(false);
        }

        return true;
    }

    /// <summary>
    /// Gets the validator of a property value.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="value">The property value, never <see langword="null"/>.</param>
    /// <returns>The validator, or <see langword="null"/> to skip validation.</returns>
    protected virtual IValidator? GetValidator(ValidationContext<T> context, TProperty value) =>
        _validatorProvider is not null ? _validatorProvider(context, value) : _validator;

    /// <summary>
    /// Gets the rule sets of the child validator to run for a property value.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="value">The property value, never <see langword="null"/>.</param>
    /// <returns>The rule sets, or <see langword="null"/> or empty to use the current selection.</returns>
    protected virtual string[]? GetRuleSets(ValidationContext<T> context, TProperty value) => RuleSets;

    /// <summary>
    /// Creates the context of the child validator. It shares the failures of the current validation, and its property chain ends with the property.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="value">The property value.</param>
    /// <param name="ruleSets">The rule sets of the child validator to run.</param>
    /// <returns>The child context.</returns>
    protected ValidationContext<TProperty> CreateChildContext(ValidationContext<T> context, TProperty value, string[]? ruleSets)
    {
        ArgumentNullException.ThrowIfNull(context);

        var selector = ruleSets is { Length: > 0 }
            ? ValidatorOptions.Global.ValidatorSelectors.RulesetValidatorSelectorFactory(ruleSets)
            : null;

        var childContext = context.CloneForChildValidator(value, preserveParentContext: true, selector);

        // A collection rule has already added the element's path ("Orders[0]") to the chain.
        if (context.IsValidatingCollectionElement)
        {
            childContext.IsChildCollectionContext = true;
        }
        else
        {
            childContext.PropertyChain.Add(context.RawPropertyName);
        }

        return childContext;
    }
}
