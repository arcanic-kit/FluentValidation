namespace Arcanic.FluentValidation;

/// <summary>
/// A validator found by assembly scanning, passed to the filter of <c>AddValidatorsFromAssembly</c>.
/// </summary>
/// <param name="InterfaceType">The validator interface it is registered as, for example <c>IValidator&lt;Customer&gt;</c>.</param>
/// <param name="ValidatorType">The validator class.</param>
public sealed record AssemblyScanResult(Type InterfaceType, Type ValidatorType);
