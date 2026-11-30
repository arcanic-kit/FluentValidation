namespace Arcanic.FluentValidation;

/// <summary>
/// Specifies which validators of a rule a <c>When</c> or <c>Unless</c> condition applies to.
/// </summary>
public enum ApplyConditionTo
{
    /// <summary>
    /// The condition applies to every validator declared before it in the rule. This is the default.
    /// </summary>
    AllValidators = 0,

    /// <summary>
    /// The condition applies only to the validator declared immediately before it.
    /// </summary>
    CurrentValidator = 1,
}
