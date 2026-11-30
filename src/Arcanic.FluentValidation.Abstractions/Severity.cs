namespace Arcanic.FluentValidation;

/// <summary>
/// Specifies the severity of a validation failure.
/// </summary>
public enum Severity
{
    /// <summary>
    /// The failure is an error. This is the default severity.
    /// </summary>
    Error = 0,

    /// <summary>
    /// The failure is a warning.
    /// </summary>
    Warning = 1,

    /// <summary>
    /// The failure is informational.
    /// </summary>
    Info = 2,
}
