using Ours = Arcanic.FluentValidation;
using Theirs = global::FluentValidation;

namespace Arcanic.FluentValidation.ParityTests;

/// <summary>
/// Compares the failures of the two libraries.
/// </summary>
internal static class Parity
{
    public static void AssertSameFailures(Ours.Results.ValidationResult ours, Theirs.Results.ValidationResult theirs)
    {
        var expected = theirs.Errors.Select(f => Describe(f.PropertyName, f.ErrorCode, f.Severity.ToString(), f.ErrorMessage, f.AttemptedValue)).ToList();
        var actual = ours.Errors.Select(f => Describe(f.PropertyName, f.ErrorCode, f.Severity.ToString(), f.ErrorMessage, f.AttemptedValue)).ToList();

        Assert.Equal(expected, actual);
    }

    public static void AssertSameResult(Ours.Results.ValidationResult ours, Theirs.Results.ValidationResult theirs)
    {
        AssertSameFailures(ours, theirs);
        Assert.Equal(theirs.RuleSetsExecuted, ours.RuleSetsExecuted);
    }

    private static string Describe(string propertyName, string? errorCode, string severity, string message, object? attemptedValue) =>
        $"{propertyName} | {errorCode} | {severity} | {message} | {attemptedValue}";
}
