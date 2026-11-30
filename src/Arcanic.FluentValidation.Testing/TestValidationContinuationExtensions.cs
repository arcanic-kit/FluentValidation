using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation.Testing;

/// <summary>
/// Chained assertions on the failures matched by <c>ShouldHaveValidationErrorFor</c>. The <c>With…</c> methods require at least one matched failure
/// to satisfy the condition, and keep only those for the next assertion; the <c>Without…</c> methods require that none does.
/// </summary>
public static class TestValidationContinuationExtensions
{
    /// <summary>
    /// Asserts that at least one matched failure satisfies a predicate, and keeps only those.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="failureMessage">The message of the exception thrown when no failure satisfies the predicate.</param>
    /// <returns>The failures that satisfy the predicate.</returns>
    /// <exception cref="ValidationTestException">No matched failure satisfies the predicate.</exception>
    public static ITestValidationContinuation When(this ITestValidationContinuation continuation, Func<ValidationFailure, bool> predicate, string? failureMessage = null)
    {
        ArgumentNullException.ThrowIfNull(continuation);
        ArgumentNullException.ThrowIfNull(predicate);

        var matched = continuation.MatchedFailures.Where(predicate).ToList();
        if (matched.Count == 0)
        {
            throw new ValidationTestException(failureMessage ?? "Expected a validation error that satisfies the specified condition.", continuation.MatchedFailures.ToList());
        }

        return Narrow(continuation, matched);
    }

    /// <summary>
    /// Asserts that every matched failure satisfies a predicate.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="failureMessage">The message of the exception thrown when a failure doesn't satisfy the predicate.</param>
    /// <returns>The same failures.</returns>
    /// <exception cref="ValidationTestException">A matched failure doesn't satisfy the predicate.</exception>
    public static ITestValidationContinuation WhenAll(this ITestValidationContinuation continuation, Func<ValidationFailure, bool> predicate, string? failureMessage = null)
    {
        ArgumentNullException.ThrowIfNull(continuation);
        ArgumentNullException.ThrowIfNull(predicate);

        var failing = continuation.MatchedFailures.Where(failure => !predicate(failure)).ToList();
        if (failing.Count > 0)
        {
            throw new ValidationTestException(failureMessage ?? "Expected every validation error to satisfy the specified condition.", failing);
        }

        return continuation;
    }

    /// <summary>
    /// Asserts that no matched failure satisfies a predicate.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="predicate">The condition.</param>
    /// <param name="failureMessage">The message of the exception thrown when a failure satisfies the predicate.</param>
    /// <returns>The same failures.</returns>
    /// <exception cref="ValidationTestException">A matched failure satisfies the predicate.</exception>
    public static ITestValidationContinuation WhenNone(this ITestValidationContinuation continuation, Func<ValidationFailure, bool> predicate, string? failureMessage = null)
    {
        ArgumentNullException.ThrowIfNull(continuation);
        ArgumentNullException.ThrowIfNull(predicate);

        var offending = continuation.MatchedFailures.Where(predicate).ToList();
        if (offending.Count > 0)
        {
            throw new ValidationTestException(failureMessage ?? "Expected no validation error to satisfy the specified condition.", offending);
        }

        return continuation;
    }

    /// <summary>
    /// Asserts that a matched failure has a specific error message.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="expectedErrorMessage">The expected message.</param>
    /// <returns>The failures with that message.</returns>
    public static ITestValidationContinuation WithErrorMessage(this ITestValidationContinuation continuation, string expectedErrorMessage) =>
        continuation.When(
            failure => failure.ErrorMessage == expectedErrorMessage,
            $"Expected an error message of '{expectedErrorMessage}'. Actual message was {Describe(continuation, failure => failure.ErrorMessage)}.");

    /// <summary>
    /// Asserts that no matched failure has a specific error message.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="unexpectedErrorMessage">The message that must not appear.</param>
    /// <returns>The same failures.</returns>
    public static ITestValidationContinuation WithoutErrorMessage(this ITestValidationContinuation continuation, string unexpectedErrorMessage) =>
        continuation.WhenNone(failure => failure.ErrorMessage == unexpectedErrorMessage, $"Found an unexpected error message of '{unexpectedErrorMessage}'.");

    /// <summary>
    /// Asserts that a matched failure has a specific error code.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="expectedErrorCode">The expected error code.</param>
    /// <returns>The failures with that code.</returns>
    public static ITestValidationContinuation WithErrorCode(this ITestValidationContinuation continuation, string expectedErrorCode) =>
        continuation.When(
            failure => failure.ErrorCode == expectedErrorCode,
            $"Expected an error code of '{expectedErrorCode}'. Actual error code was {Describe(continuation, failure => failure.ErrorCode)}.");

    /// <summary>
    /// Asserts that no matched failure has a specific error code.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="unexpectedErrorCode">The error code that must not appear.</param>
    /// <returns>The same failures.</returns>
    public static ITestValidationContinuation WithoutErrorCode(this ITestValidationContinuation continuation, string unexpectedErrorCode) =>
        continuation.WhenNone(failure => failure.ErrorCode == unexpectedErrorCode, $"Found an unexpected error code of '{unexpectedErrorCode}'.");

    /// <summary>
    /// Asserts that a matched failure has a specific severity.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="expectedSeverity">The expected severity.</param>
    /// <returns>The failures with that severity.</returns>
    public static ITestValidationContinuation WithSeverity(this ITestValidationContinuation continuation, Severity expectedSeverity) =>
        continuation.When(
            failure => failure.Severity == expectedSeverity,
            $"Expected a severity of '{expectedSeverity}'. Actual severity was {Describe(continuation, failure => failure.Severity)}.");

    /// <summary>
    /// Asserts that no matched failure has a specific severity.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="unexpectedSeverity">The severity that must not appear.</param>
    /// <returns>The same failures.</returns>
    public static ITestValidationContinuation WithoutSeverity(this ITestValidationContinuation continuation, Severity unexpectedSeverity) =>
        continuation.WhenNone(failure => failure.Severity == unexpectedSeverity, $"Found an unexpected severity of '{unexpectedSeverity}'.");

    /// <summary>
    /// Asserts that a matched failure has specific custom state.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="expectedCustomState">The expected state.</param>
    /// <param name="comparer">Compares the states, or <see langword="null"/> for <see cref="object.Equals(object, object)"/>.</param>
    /// <returns>The failures with that state.</returns>
    public static ITestValidationContinuation WithCustomState(this ITestValidationContinuation continuation, object? expectedCustomState, IEqualityComparer<object?>? comparer = null)
    {
        comparer ??= EqualityComparer<object?>.Default;

        return continuation.When(
            failure => comparer.Equals(failure.CustomState, expectedCustomState),
            $"Expected custom state of '{expectedCustomState}'. Actual state was {Describe(continuation, failure => failure.CustomState)}.");
    }

    /// <summary>
    /// Asserts that no matched failure has specific custom state.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="unexpectedCustomState">The state that must not appear.</param>
    /// <param name="comparer">Compares the states, or <see langword="null"/> for <see cref="object.Equals(object, object)"/>.</param>
    /// <returns>The same failures.</returns>
    public static ITestValidationContinuation WithoutCustomState(this ITestValidationContinuation continuation, object? unexpectedCustomState, IEqualityComparer<object?>? comparer = null)
    {
        comparer ??= EqualityComparer<object?>.Default;

        return continuation.WhenNone(failure => comparer.Equals(failure.CustomState, unexpectedCustomState), $"Found unexpected custom state of '{unexpectedCustomState}'.");
    }

    /// <summary>
    /// Asserts that a matched failure has a specific attempted value.
    /// </summary>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="expectedAttemptedValue">The expected value.</param>
    /// <returns>The failures with that attempted value.</returns>
    public static ITestValidationContinuation WithAttemptedValue(this ITestValidationContinuation continuation, object? expectedAttemptedValue) =>
        continuation.When(
            failure => Equals(failure.AttemptedValue, expectedAttemptedValue),
            $"Expected an attempted value of '{expectedAttemptedValue}'. Actual value was {Describe(continuation, failure => failure.AttemptedValue)}.");

    /// <summary>
    /// Asserts that a matched failure's message was built with a specific placeholder value, such as <c>MaxLength</c> = 10.
    /// </summary>
    /// <typeparam name="TArgument">The type of the placeholder value.</typeparam>
    /// <param name="continuation">The matched failures.</param>
    /// <param name="argumentKey">The placeholder name, without braces.</param>
    /// <param name="argumentValue">The expected value.</param>
    /// <returns>The failures with that placeholder value.</returns>
    public static ITestValidationContinuation WithMessageArgument<TArgument>(this ITestValidationContinuation continuation, string argumentKey, TArgument argumentValue)
    {
        ArgumentNullException.ThrowIfNull(argumentKey);

        return continuation.When(
            failure => failure.FormattedMessagePlaceholderValues is { } values
                && values.TryGetValue(argumentKey, out var value)
                && Equals(value, argumentValue),
            $"Expected message argument '{argumentKey}' with value '{argumentValue}'.");
    }

    private static ITestValidationContinuation Narrow(ITestValidationContinuation continuation, IEnumerable<ValidationFailure> matched) =>
        continuation is TestValidationContinuation known
            ? known.Narrow(matched)
            : new TestValidationContinuation(continuation.MatchedFailures.Concat(continuation.UnmatchedFailures), matched);

    private static string Describe(ITestValidationContinuation continuation, Func<ValidationFailure, object?> selector)
    {
        var values = continuation.MatchedFailures.Select(failure => $"'{selector(failure)}'").ToList();

        return values.Count == 0 ? "(none)" : string.Join(", ", values);
    }
}
