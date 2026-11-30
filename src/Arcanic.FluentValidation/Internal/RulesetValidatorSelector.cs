namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Runs only the rules of the requested rule sets, and records the rule sets of the rules that ran
/// (reported by <see cref="Results.ValidationResult.RuleSetsExecuted"/>).
/// </summary>
public class RulesetValidatorSelector : IValidatorSelector
{
    /// <summary>
    /// The name that designates the rules that are not in a rule set.
    /// </summary>
    public const string DefaultRuleSetName = "default";

    /// <summary>
    /// The name that designates every rule, whatever its rule set.
    /// </summary>
    public const string WildcardRuleSetName = "*";

    /// <summary>
    /// The key, in <see cref="IValidationContext.RootContextData"/>, of the list of executed rule sets.
    /// </summary>
    internal const string RuleSetsExecutedKey = "_Arcanic_FluentValidation_RuleSetsExecuted";

    private readonly string[] _ruleSetsToExecute;

    /// <summary>
    /// Initializes a new instance of the <see cref="RulesetValidatorSelector"/> class.
    /// </summary>
    /// <param name="ruleSetsToExecute">The names of the rule sets to run. Use <see cref="DefaultRuleSetName"/> for the rules
    /// that are not in a rule set and <see cref="WildcardRuleSetName"/> for every rule.</param>
    public RulesetValidatorSelector(IEnumerable<string> ruleSetsToExecute)
    {
        ArgumentNullException.ThrowIfNull(ruleSetsToExecute);

        _ruleSetsToExecute = ruleSetsToExecute.Where(name => !string.IsNullOrWhiteSpace(name)).Select(name => name.Trim()).ToArray();
    }

    /// <summary>
    /// Gets the names of the rule sets to run.
    /// </summary>
    public IEnumerable<string> RuleSets => _ruleSetsToExecute;

    /// <inheritdoc />
    public virtual bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(context);

        var executed = GetExecutedRuleSets(context);
        var ruleIsInRuleSet = rule.RuleSets.Length > 0;

        if (!ruleIsInRuleSet)
        {
            if (_ruleSetsToExecute.Length == 0
                || _ruleSetsToExecute.Contains(DefaultRuleSetName, StringComparer.OrdinalIgnoreCase)
                || _ruleSetsToExecute.Contains(WildcardRuleSetName))
            {
                Record(executed, DefaultRuleSetName);
                return true;
            }

            // An Include declared outside any rule set always runs: the rules of the included validator are filtered on their own.
            return rule is IIncludeRule;
        }

        if (_ruleSetsToExecute.Contains(WildcardRuleSetName))
        {
            Record(executed, rule.RuleSets);
            return true;
        }

        var matching = rule.RuleSets.Intersect(_ruleSetsToExecute, StringComparer.OrdinalIgnoreCase).ToList();
        if (matching.Count == 0)
        {
            return false;
        }

        Record(executed, matching);
        return true;
    }

    /// <summary>
    /// Gets the rule sets executed so far by the validation run of a context, in the order they first ran.
    /// </summary>
    internal static List<string> GetExecutedRuleSets(IValidationContext context)
    {
        if (context.RootContextData.TryGetValue(RuleSetsExecutedKey, out var value) && value is List<string> executed)
        {
            return executed;
        }

        executed = [];
        context.RootContextData[RuleSetsExecutedKey] = executed;

        return executed;
    }

    private static void Record(List<string> executed, IEnumerable<string> ruleSets)
    {
        foreach (var ruleSet in ruleSets)
        {
            Record(executed, ruleSet);
        }
    }

    private static void Record(List<string> executed, string ruleSet)
    {
        if (!executed.Contains(ruleSet, StringComparer.OrdinalIgnoreCase))
        {
            executed.Add(ruleSet);
        }
    }
}
