using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// The nested validator created by <c>ChildRules</c> and <c>ForEach</c>. Its rules belong to the rule sets of the rule that declared it,
/// so that they run whenever that rule runs.
/// </summary>
/// <typeparam name="T">The type of object the nested validator validates.</typeparam>
internal sealed class ChildRulesContainer<T> : InlineValidator<T>
{
    private readonly IValidationRule _parentRule;
    private volatile bool _ruleSetsSynchronized;

    public ChildRulesContainer(IValidationRule parentRule)
    {
        _parentRule = parentRule;
    }

    /// <inheritdoc />
    protected override bool PreValidate(ValidationContext<T> context, ValidationResult result)
    {
        // The parent rule only gets its rule sets once the enclosing RuleSet block has run, after this container was built:
        // copy them on first use.
        if (!_ruleSetsSynchronized)
        {
            foreach (var rule in this)
            {
                rule.RuleSets = rule.RuleSets.Union(_parentRule.RuleSets, StringComparer.OrdinalIgnoreCase).ToArray();
            }

            _ruleSetsSynchronized = true;
        }

        return true;
    }
}
