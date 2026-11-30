namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// The selector used when no rule set or property is requested: runs the rules that are not in a rule set, and the rules of the <c>default</c> rule set.
/// </summary>
public class DefaultValidatorSelector : IValidatorSelector
{
    /// <inheritdoc />
    public bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(rule);

        return rule.RuleSets.Length == 0
            || rule.RuleSets.Contains(RulesetValidatorSelector.DefaultRuleSetName, StringComparer.OrdinalIgnoreCase);
    }
}
