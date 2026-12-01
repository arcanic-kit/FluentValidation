using System.Linq.Expressions;
using System.Reflection;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// A rule created with <c>RuleFor</c> or <c>Transform</c>: its validators check the value of one property.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
internal sealed class PropertyRule<T, TProperty> : RuleBase<T, TProperty>
{
    public PropertyRule(MemberInfo? member, Func<T, TProperty> propertyFunc, LambdaExpression? expression, Func<CascadeMode> cascadeMode)
        : base(member, expression, cascadeMode, typeof(TProperty))
    {
        PropertyFunc = propertyFunc;
    }

    /// <summary>
    /// Gets the function that reads the property value from the validated object.
    /// </summary>
    public Func<T, TProperty> PropertyFunc { get; }

    /// <summary>
    /// Creates a rule from a property expression.
    /// </summary>
    public static PropertyRule<T, TProperty> Create(Expression<Func<T, TProperty>> expression, Func<CascadeMode> cascadeMode)
    {
        var accessor = AccessorCache<T>.GetCachedAccessor(expression);

        return new PropertyRule<T, TProperty>(expression.GetMember(), accessor, expression, cascadeMode);
    }

    /// <inheritdoc />
    public override async ValueTask ValidateAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation)
    {
        // A rule with no name, such as RuleFor(x => x) or RuleFor(x => x.ToString()), is a model-level rule:
        // its failures take the path of the validated object itself (empty at the root, the parent's path in a child validator).
        var propertyName = PropertyName ?? GetDisplayName(context) ?? string.Empty;
        var propertyPath = context.PropertyChain.BuildPropertyPath(propertyName);

        if (!context.Selector.CanExecute(this, propertyPath, context))
        {
            return;
        }

        var cascadeMode = CascadeMode;
        var failuresBefore = context.Failures.Count;
        var valueRead = false;
        TProperty value = default!;

        context.InitializeForPropertyValidator(propertyPath, DisplayNameFunc, PropertyName);

        foreach (var component in RuleComponents)
        {
            context.MessageFormatter.Reset();

            if (!await component.InvokeConditionsAsync(context, useAsync, cancellation).ConfigureAwait(false))
            {
                continue;
            }

            // The property is read only once a validator actually runs: conditions often guard against values that can't be read,
            // as in When(x => x.Address != null, () => RuleFor(x => x.Address.Line1)...).
            if (!valueRead)
            {
                value = PropertyFunc(context.InstanceToValidate);
                valueRead = true;
            }

            var isValid = await component.ValidateAsync(context, value, useAsync, cancellation).ConfigureAwait(false);
            if (!isValid)
            {
                context.Failures.Add(CreateValidationFailure(context, value, component));
            }

            if (cascadeMode == CascadeMode.Stop && context.Failures.Count > failuresBefore)
            {
                break;
            }
        }

        if (context.Failures.Count == failuresBefore)
        {
            await ValidateDependentRulesAsync(context, useAsync, cancellation).ConfigureAwait(false);
        }
    }
}
