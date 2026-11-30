using Arcanic.FluentValidation.Internal;

namespace Arcanic.FluentValidation;

/// <summary>
/// Factories that create the validator selectors used to decide which rules run.
/// </summary>
public class ValidatorSelectorOptions
{
    private static readonly IValidatorSelector DefaultSelector = new DefaultValidatorSelector();

    private Func<IValidatorSelector> _defaultValidatorSelectorFactory = () => DefaultSelector;
    private Func<IEnumerable<string>, IValidatorSelector> _memberNameValidatorSelectorFactory = memberNames => new MemberNameValidatorSelector(memberNames);
    private Func<IEnumerable<string>, IValidatorSelector> _rulesetValidatorSelectorFactory = ruleSets => new RulesetValidatorSelector(ruleSets);
    private Func<IEnumerable<IValidatorSelector>, IValidatorSelector> _compositeValidatorSelectorFactory = selectors => new CompositeValidatorSelector(selectors);

    /// <summary>
    /// Gets or sets the factory of the selector used when no rule set or property is specified. It runs the rules that are not in a rule set.
    /// </summary>
    public Func<IValidatorSelector> DefaultValidatorSelectorFactory
    {
        get => _defaultValidatorSelectorFactory;
        set => _defaultValidatorSelectorFactory = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the factory of the selector that only runs the rules of specific properties.
    /// </summary>
    public Func<IEnumerable<string>, IValidatorSelector> MemberNameValidatorSelectorFactory
    {
        get => _memberNameValidatorSelectorFactory;
        set => _memberNameValidatorSelectorFactory = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the factory of the selector that only runs the rules of specific rule sets.
    /// </summary>
    public Func<IEnumerable<string>, IValidatorSelector> RulesetValidatorSelectorFactory
    {
        get => _rulesetValidatorSelectorFactory;
        set => _rulesetValidatorSelectorFactory = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the factory of the selector that combines several selectors.
    /// </summary>
    public Func<IEnumerable<IValidatorSelector>, IValidatorSelector> CompositeValidatorSelectorFactory
    {
        get => _compositeValidatorSelectorFactory;
        set => _compositeValidatorSelectorFactory = value ?? throw new ArgumentNullException(nameof(value));
    }
}
