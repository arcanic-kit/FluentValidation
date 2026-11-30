using Arcanic.FluentValidation.Internal;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

/// <summary>
/// Describes the rules and validators of a validator, by member. Useful to generate client-side validation or documentation.
/// </summary>
public interface IValidatorDescriptor
{
    /// <summary>
    /// Gets the display name of a property.
    /// </summary>
    /// <param name="property">The property name.</param>
    /// <returns>The display name, or <see langword="null"/> if the validator has no rule for the property.</returns>
    string? GetName(string property);

    /// <summary>
    /// Gets the validators of each member, grouped by property name.
    /// </summary>
    /// <returns>The validators of each member, with their rule component.</returns>
    ILookup<string, (IPropertyValidator Validator, IRuleComponent Options)> GetMembersWithValidators();

    /// <summary>
    /// Gets the validators of a member.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <returns>The validators of the member, with their rule component.</returns>
    IEnumerable<(IPropertyValidator Validator, IRuleComponent Options)> GetValidatorsForMember(string name);

    /// <summary>
    /// Gets the rules of a member.
    /// </summary>
    /// <param name="name">The property name.</param>
    /// <returns>The rules of the member.</returns>
    IEnumerable<IValidationRule> GetRulesForMember(string name);
}

/// <summary>
/// The descriptor of an <see cref="AbstractValidator{T}"/>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
internal sealed class ValidatorDescriptor<T> : IValidatorDescriptor
{
    private readonly IReadOnlyList<IValidationRule> _rules;

    public ValidatorDescriptor(IEnumerable<IValidationRuleInternal<T>> rules)
    {
        _rules = rules.Cast<IValidationRule>().ToList();
    }

    public string? GetName(string property) =>
        _rules.FirstOrDefault(rule => rule.PropertyName == property)?.GetDisplayName(null);

    public ILookup<string, (IPropertyValidator Validator, IRuleComponent Options)> GetMembersWithValidators() =>
        _rules
            .Where(rule => rule.PropertyName is not null)
            .SelectMany(rule => rule.Components.Select(component => (Name: rule.PropertyName!, Entry: (component.Validator, component))))
            .ToLookup(pair => pair.Name, pair => pair.Entry);

    public IEnumerable<(IPropertyValidator Validator, IRuleComponent Options)> GetValidatorsForMember(string name) =>
        GetMembersWithValidators()[name];

    public IEnumerable<IValidationRule> GetRulesForMember(string name) =>
        _rules.Where(rule => rule.PropertyName == name);
}
