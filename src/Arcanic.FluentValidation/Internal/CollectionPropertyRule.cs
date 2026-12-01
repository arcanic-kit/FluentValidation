using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// A rule created with <c>RuleForEach</c>: its validators check each element of a collection property.
/// Failures are reported with the element's index, as in <c>Orders[2]</c>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TElement">The type of the elements.</typeparam>
internal sealed class CollectionPropertyRule<T, TElement> : RuleBase<T, TElement>
{
    /// <summary>
    /// The name of the placeholder that holds the index of the element.
    /// </summary>
    public const string CollectionIndexPlaceholder = "CollectionIndex";

    public CollectionPropertyRule(MemberInfo? member, Func<T, IEnumerable<TElement>?> collectionFunc, LambdaExpression? expression, Func<CascadeMode> cascadeMode)
        : base(member, expression, cascadeMode, typeof(TElement))
    {
        CollectionFunc = collectionFunc;
    }

    /// <summary>
    /// Gets the function that reads the collection from the validated object.
    /// </summary>
    public Func<T, IEnumerable<TElement>?> CollectionFunc { get; }

    /// <summary>
    /// Gets or sets a filter: only the elements it accepts are validated. Indexes still count every element.
    /// </summary>
    public Func<TElement, bool>? Filter { get; set; }

    /// <summary>
    /// Gets or sets the function that builds the indexer of an element's path, replacing the default <c>[index]</c>.
    /// It receives the validated object, the collection, the element and its index.
    /// </summary>
    public Func<T, IEnumerable<TElement>, TElement, int, string>? IndexBuilder { get; set; }

    /// <summary>
    /// Creates a rule from a collection expression.
    /// </summary>
    public static CollectionPropertyRule<T, TElement> Create(Expression<Func<T, IEnumerable<TElement>?>> expression, Func<CascadeMode> cascadeMode)
    {
        var accessor = AccessorCache<T>.GetCachedAccessor(expression, "ForEach");

        return new CollectionPropertyRule<T, TElement>(expression.GetMember(), accessor, expression, cascadeMode);
    }

    /// <inheritdoc />
    public override async ValueTask ValidateAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation)
    {
        var propertyName = GetPropertyNameOrThrow(context);
        var propertyPath = context.PropertyChain.BuildPropertyPath(propertyName);

        if (!context.Selector.CanExecute(this, propertyPath, context))
        {
            return;
        }

        // Conditions refer to the validated object, not to the elements: evaluate them once for the whole collection.
        var components = RuleComponents;
        if (HasCondition || HasAsyncCondition)
        {
            components = new List<RuleComponent<T, TElement>>(RuleComponents.Count);
            foreach (var component in RuleComponents)
            {
                if (await component.InvokeConditionsAsync(context, useAsync, cancellation).ConfigureAwait(false))
                {
                    components.Add(component);
                }
            }
        }

        if (components.Count == 0)
        {
            return;
        }

        var failuresBefore = context.Failures.Count;
        var collection = CollectionFunc(context.InstanceToValidate);

        if (collection is not null)
        {
            await ValidateElementsAsync(context, collection, propertyName, components, useAsync, cancellation).ConfigureAwait(false);
        }

        if (context.Failures.Count == failuresBefore)
        {
            await ValidateDependentRulesAsync(context, useAsync, cancellation).ConfigureAwait(false);
        }
    }

    private async ValueTask ValidateElementsAsync(
        ValidationContext<T> context,
        IEnumerable<TElement> collection,
        string propertyName,
        List<RuleComponent<T, TElement>> components,
        bool useAsync,
        CancellationToken cancellation)
    {
        var cascadeMode = CascadeMode;
        var parentChain = context.PropertyChain;
        var ruleFailuresBefore = context.Failures.Count;
        var index = -1;

        foreach (var element in collection)
        {
            index++;

            // With CascadeMode.Stop, the first failing element stops the whole rule.
            if (cascadeMode == CascadeMode.Stop && context.Failures.Count > ruleFailuresBefore)
            {
                break;
            }

            if (Filter is not null && !Filter(element))
            {
                continue;
            }

            cancellation.ThrowIfCancellationRequested();

            var elementChain = new PropertyChain(parentChain);
            elementChain.Add(propertyName);

            if (IndexBuilder is null)
            {
                elementChain.AddIndexer(index.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                elementChain.AddIndexer(IndexBuilder(context.InstanceToValidate, collection, element, index), surroundWithBrackets: false);
            }

            context.PropertyChain = elementChain;
            context.IsValidatingCollectionElement = true;
            context.InitializeForPropertyValidator(elementChain.ToString(), DisplayNameFunc, PropertyName);

            try
            {
                foreach (var component in components)
                {
                    context.MessageFormatter.Reset();
                    context.MessageFormatter.AppendArgument(CollectionIndexPlaceholder, index);

                    var isValid = await component.ValidateAsync(context, element, useAsync, cancellation).ConfigureAwait(false);
                    if (!isValid)
                    {
                        context.Failures.Add(CreateValidationFailure(context, element, component));
                    }

                    if (cascadeMode == CascadeMode.Stop && context.Failures.Count > ruleFailuresBefore)
                    {
                        break;
                    }
                }
            }
            finally
            {
                context.PropertyChain = parentChain;
                context.IsValidatingCollectionElement = false;
            }
        }
    }
}
