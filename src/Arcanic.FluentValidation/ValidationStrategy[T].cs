using System.Linq.Expressions;
using Arcanic.FluentValidation.Internal;

namespace Arcanic.FluentValidation;

/// <summary>
/// Configures a validation: which rule sets and properties to validate, and whether to throw on failure.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class ValidationStrategy<T>
{
    private readonly List<string> _properties = [];
    private readonly List<string> _ruleSets = [];
    private IValidatorSelector? _customSelector;
    private bool _throw;

    internal ValidationStrategy()
    {
    }

    /// <summary>
    /// Only validates the specified properties.
    /// </summary>
    /// <param name="properties">The property paths, such as <c>Name</c>, <c>Address.Line1</c> or <c>Orders[0].Total</c>.</param>
    /// <returns>This strategy.</returns>
    public ValidationStrategy<T> IncludeProperties(params string[] properties)
    {
        ArgumentNullException.ThrowIfNull(properties);

        _properties.AddRange(properties);
        return this;
    }

    /// <summary>
    /// Only validates the specified properties.
    /// </summary>
    /// <param name="propertyExpressions">Expressions that select the properties.</param>
    /// <returns>This strategy.</returns>
    public ValidationStrategy<T> IncludeProperties(params Expression<Func<T, object?>>[] propertyExpressions)
    {
        ArgumentNullException.ThrowIfNull(propertyExpressions);

        _properties.AddRange(MemberNameValidatorSelector.MemberNamesFromExpressions(propertyExpressions));
        return this;
    }

    /// <summary>
    /// Also runs the rules that are not in a rule set.
    /// </summary>
    /// <returns>This strategy.</returns>
    public ValidationStrategy<T> IncludeRulesNotInRuleSet()
    {
        _ruleSets.Add(RulesetValidatorSelector.DefaultRuleSetName);
        return this;
    }

    /// <summary>
    /// Runs every rule, whatever its rule set.
    /// </summary>
    /// <returns>This strategy.</returns>
    public ValidationStrategy<T> IncludeAllRuleSets()
    {
        _ruleSets.Add(RulesetValidatorSelector.WildcardRuleSetName);
        return this;
    }

    /// <summary>
    /// Runs the rules of the specified rule sets.
    /// </summary>
    /// <param name="ruleSets">The rule set names.</param>
    /// <returns>This strategy.</returns>
    public ValidationStrategy<T> IncludeRuleSets(params string[] ruleSets)
    {
        ArgumentNullException.ThrowIfNull(ruleSets);

        _ruleSets.AddRange(ruleSets.Where(name => !string.IsNullOrWhiteSpace(name)));
        return this;
    }

    /// <summary>
    /// Uses a custom selector to decide which rules run.
    /// </summary>
    /// <param name="selector">The selector.</param>
    /// <returns>This strategy.</returns>
    public ValidationStrategy<T> UseCustomSelector(IValidatorSelector selector)
    {
        ArgumentNullException.ThrowIfNull(selector);

        _customSelector = selector;
        return this;
    }

    /// <summary>
    /// Throws a <see cref="ValidationException"/> when validation fails.
    /// </summary>
    /// <returns>This strategy.</returns>
    public ValidationStrategy<T> ThrowOnFailures()
    {
        _throw = true;
        return this;
    }

    internal ValidationContext<T> BuildContext(T instance) => new(instance, null, GetSelector())
    {
        ThrowOnFailures = _throw,
    };

    private IValidatorSelector GetSelector()
    {
        var selectors = ValidatorOptions.Global.ValidatorSelectors;
        var selected = new List<IValidatorSelector>(3);

        if (_properties.Count > 0)
        {
            selected.Add(selectors.MemberNameValidatorSelectorFactory(_properties));
        }

        if (_ruleSets.Count > 0)
        {
            selected.Add(selectors.RulesetValidatorSelectorFactory(_ruleSets));
        }

        if (_customSelector is not null)
        {
            selected.Add(_customSelector);
        }

        return selected.Count switch
        {
            0 => selectors.DefaultValidatorSelectorFactory(),
            1 => selected[0],
            _ => selectors.CompositeValidatorSelectorFactory(selected),
        };
    }
}
