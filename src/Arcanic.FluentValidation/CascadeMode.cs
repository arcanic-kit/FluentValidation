namespace Arcanic.FluentValidation;

/// <summary>
/// Specifies whether validation continues after a failure.
/// </summary>
public enum CascadeMode
{
    /// <summary>
    /// Keep executing the remaining validators (or rules) after a failure. This is the default.
    /// </summary>
    Continue = 0,

    /// <summary>
    /// Stop executing the remaining validators of a rule (rule level), or the remaining rules of a validator (class level), after the first failure.
    /// </summary>
    Stop = 2,
}
