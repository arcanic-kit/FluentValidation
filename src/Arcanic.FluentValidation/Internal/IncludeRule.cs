using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// The rule created by <c>Include</c>: runs another validator on the same object, adding its failures to this validation.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
internal sealed class IncludeRule<T> : RuleBase<T, T>, IIncludeRule
{
    public IncludeRule(Func<ValidationContext<T>, IValidator?> validatorProvider, Type validatorType, Func<CascadeMode> cascadeMode)
        : base(null, null, cascadeMode, typeof(T))
    {
        AddValidator(new IncludedValidatorAdaptor(validatorProvider, validatorType));
    }

    /// <inheritdoc />
    public override async ValueTask ValidateAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation)
    {
        if (!context.Selector.CanExecute(this, context.PropertyChain.ToString(), context))
        {
            return;
        }

        foreach (var component in RuleComponents)
        {
            if (await component.InvokeConditionsAsync(context, useAsync, cancellation).ConfigureAwait(false))
            {
                await component.ValidateAsync(context, context.InstanceToValidate, useAsync, cancellation).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Runs the included validator in a context that shares the failures and the property chain of the including validator.
    /// </summary>
    private sealed class IncludedValidatorAdaptor : IPropertyValidator<T, T>, IAsyncPropertyValidator<T, T>, IChildValidatorAdaptor
    {
        private readonly Func<ValidationContext<T>, IValidator?> _validatorProvider;

        public IncludedValidatorAdaptor(Func<ValidationContext<T>, IValidator?> validatorProvider, Type validatorType)
        {
            _validatorProvider = validatorProvider;
            ValidatorType = validatorType;
        }

        public string Name => "IncludeValidator";

        public Type ValidatorType { get; }

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;

        public bool IsValid(ValidationContext<T> context, T value)
        {
            var validator = _validatorProvider(context);
            validator?.Validate(CreateContext(context, value));

            return true;
        }

        public async Task<bool> IsValidAsync(ValidationContext<T> context, T value, CancellationToken cancellation)
        {
            var validator = _validatorProvider(context);
            if (validator is not null)
            {
                await validator.ValidateAsync(CreateContext(context, value), cancellation).ConfigureAwait(false);
            }

            return true;
        }

        private static ValidationContext<T> CreateContext(ValidationContext<T> context, T value)
        {
            var included = context.CloneForChildValidator(value, preserveParentContext: true);
            included.IsChildContext = context.IsChildContext;
            included.IsChildCollectionContext = context.IsChildCollectionContext;
            included.ParentContext = context.ParentContext;

            return included;
        }
    }
}
