using System.Globalization;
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
        var expected = theirs.Errors.Select(f => Describe(f.PropertyName, f.ErrorCode, f.Severity.ToString(), f.ErrorMessage, f.AttemptedValue, f.CustomState)).ToList();
        var actual = ours.Errors.Select(f => Describe(f.PropertyName, f.ErrorCode, f.Severity.ToString(), f.ErrorMessage, f.AttemptedValue, f.CustomState)).ToList();

        Assert.Equal(expected, actual);

        // The descriptions above compare custom state by its text form, which can hide a difference
        // (an object without its own ToString describes as its type name), so compare it with Equals too.
        Assert.Equal(theirs.Errors.Select(f => f.CustomState), ours.Errors.Select(f => f.CustomState));
    }

    public static void AssertSameResult(Ours.Results.ValidationResult ours, Theirs.Results.ValidationResult theirs)
    {
        AssertSameFailures(ours, theirs);
        Assert.Equal(theirs.RuleSetsExecuted, ours.RuleSetsExecuted);
    }

    /// <summary>
    /// Also compares the placeholder values each failure's message was built with.
    /// </summary>
    public static void AssertSamePlaceholders(Ours.Results.ValidationResult ours, Theirs.Results.ValidationResult theirs)
    {
        AssertSameFailures(ours, theirs);

        var expected = theirs.Errors.Select(f => DescribePlaceholders(f.FormattedMessagePlaceholderValues)).ToList();
        var actual = ours.Errors.Select(f => DescribePlaceholders(f.FormattedMessagePlaceholderValues)).ToList();

        Assert.Equal(expected, actual);
    }

    private static string Describe(string propertyName, string? errorCode, string severity, string message, object? attemptedValue, object? customState) =>
        $"{propertyName} | {errorCode} | {severity} | {message} | {attemptedValue} | {customState}";

    private static string DescribePlaceholders(IDictionary<string, object?>? values) => values is null
        ? "(none)"
        : string.Join(", ", values.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"{pair.Key}={Convert.ToString(pair.Value, CultureInfo.InvariantCulture)}"));
}
