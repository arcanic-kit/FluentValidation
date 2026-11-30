namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Validates a property with a validator chosen from the runtime type of its value (<c>SetInheritanceValidator</c>).
/// Values whose exact type has no registered validator are not validated.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TBaseClass">The declared type of the property.</typeparam>
public class PolymorphicValidator<T, TBaseClass> : ChildValidatorAdaptor<T, TBaseClass>
{
    private readonly Dictionary<Type, (Func<ValidationContext<T>, TBaseClass, IValidator?> Provider, string[] RuleSets)> _validators = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="PolymorphicValidator{T, TBaseClass}"/> class.
    /// </summary>
    public PolymorphicValidator()
        : base(typeof(IValidator<TBaseClass>))
    {
    }

    /// <summary>
    /// Registers the validator of a derived type.
    /// </summary>
    /// <typeparam name="TDerived">The derived type.</typeparam>
    /// <param name="derivedValidator">The validator of the derived type.</param>
    /// <param name="ruleSets">The rule sets of the validator to run.</param>
    /// <returns>This validator.</returns>
    public PolymorphicValidator<T, TBaseClass> Add<TDerived>(IValidator<TDerived> derivedValidator, params string[] ruleSets)
        where TDerived : TBaseClass
    {
        ArgumentNullException.ThrowIfNull(derivedValidator);

        return Add(typeof(TDerived), derivedValidator, ruleSets);
    }

    /// <summary>
    /// Registers a function that creates the validator of a derived type from the validated object.
    /// </summary>
    /// <typeparam name="TDerived">The derived type.</typeparam>
    /// <param name="validatorFactory">Creates the validator from the validated object.</param>
    /// <param name="ruleSets">The rule sets of the validator to run.</param>
    /// <returns>This validator.</returns>
    public PolymorphicValidator<T, TBaseClass> Add<TDerived>(Func<T, IValidator<TDerived>> validatorFactory, params string[] ruleSets)
        where TDerived : TBaseClass
    {
        ArgumentNullException.ThrowIfNull(validatorFactory);

        _validators[typeof(TDerived)] = ((context, _) => validatorFactory(context.InstanceToValidate), ruleSets);
        return this;
    }

    /// <summary>
    /// Registers a function that creates the validator of a derived type from the validated object and the property value.
    /// </summary>
    /// <typeparam name="TDerived">The derived type.</typeparam>
    /// <param name="validatorFactory">Creates the validator from the validated object and the property value.</param>
    /// <param name="ruleSets">The rule sets of the validator to run.</param>
    /// <returns>This validator.</returns>
    public PolymorphicValidator<T, TBaseClass> Add<TDerived>(Func<T, TDerived, IValidator<TDerived>> validatorFactory, params string[] ruleSets)
        where TDerived : TBaseClass
    {
        ArgumentNullException.ThrowIfNull(validatorFactory);

        _validators[typeof(TDerived)] = ((context, value) => validatorFactory(context.InstanceToValidate, (TDerived)value!), ruleSets);
        return this;
    }

    /// <summary>
    /// Registers the validator of a derived type given as a <see cref="Type"/>.
    /// </summary>
    /// <param name="subclassType">The derived type.</param>
    /// <param name="validator">The validator of the derived type.</param>
    /// <param name="ruleSets">The rule sets of the validator to run.</param>
    /// <returns>This validator.</returns>
    protected PolymorphicValidator<T, TBaseClass> Add(Type subclassType, IValidator validator, params string[] ruleSets)
    {
        ArgumentNullException.ThrowIfNull(subclassType);
        ArgumentNullException.ThrowIfNull(validator);

        if (!validator.CanValidateInstancesOfType(subclassType))
        {
            throw new InvalidOperationException($"The validator '{validator.GetType().Name}' can't validate instances of type '{subclassType.Name}'.");
        }

        _validators[subclassType] = ((_, _) => validator, ruleSets);
        return this;
    }

    /// <inheritdoc />
    protected override IValidator? GetValidator(ValidationContext<T> context, TBaseClass value) =>
        value is not null && _validators.TryGetValue(value.GetType(), out var entry) ? entry.Provider(context, value) : null;

    /// <inheritdoc />
    protected override string[]? GetRuleSets(ValidationContext<T> context, TBaseClass value) =>
        value is not null && _validators.TryGetValue(value.GetType(), out var entry) ? entry.RuleSets : null;
}
