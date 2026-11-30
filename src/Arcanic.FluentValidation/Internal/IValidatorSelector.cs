namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Decides which rules run during a validation, for example only the rules of a rule set or of specific properties.
/// </summary>
public interface IValidatorSelector
{
    /// <summary>
    /// Determines whether a rule runs.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="propertyPath">The full path of the property the rule validates.</param>
    /// <param name="context">The validation context.</param>
    /// <returns><see langword="true"/> if the rule runs; otherwise <see langword="false"/>.</returns>
    bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context);
}
