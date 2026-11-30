using System.Collections;
using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation.Testing;

/// <summary>
/// The failures matched by an assertion so far. Chained assertions such as <c>WithErrorMessage</c> narrow them further.
/// </summary>
public interface ITestValidationContinuation : IEnumerable<ValidationFailure>
{
    /// <summary>
    /// Gets the failures that match every assertion so far.
    /// </summary>
    IEnumerable<ValidationFailure> MatchedFailures { get; }

    /// <summary>
    /// Gets the failures of the result that don't match the assertions.
    /// </summary>
    IEnumerable<ValidationFailure> UnmatchedFailures { get; }

    /// <summary>
    /// Asserts that the result has no failure other than the matched ones.
    /// </summary>
    /// <returns>This continuation.</returns>
    /// <exception cref="ValidationTestException">The result has other failures.</exception>
    ITestValidationContinuation Only();
}

/// <summary>
/// The failures of a property, returned by <c>ShouldHaveValidationErrorFor</c>.
/// </summary>
public interface ITestValidationWith : ITestValidationContinuation;

/// <summary>
/// The default implementation of <see cref="ITestValidationWith"/>.
/// </summary>
internal sealed class TestValidationContinuation : ITestValidationWith
{
    private readonly IReadOnlyList<ValidationFailure> _allFailures;
    private readonly IReadOnlyList<ValidationFailure> _matchedFailures;

    public TestValidationContinuation(IEnumerable<ValidationFailure> allFailures, IEnumerable<ValidationFailure> matchedFailures)
    {
        _allFailures = allFailures.ToList();
        _matchedFailures = matchedFailures.ToList();
    }

    public IEnumerable<ValidationFailure> MatchedFailures => _matchedFailures;

    public IEnumerable<ValidationFailure> UnmatchedFailures =>
        _allFailures.Where(failure => !_matchedFailures.Contains(failure, ReferenceEqualityComparer.Instance));

    public ITestValidationContinuation Only()
    {
        var unmatched = UnmatchedFailures.ToList();
        if (unmatched.Count > 0)
        {
            throw new ValidationTestException(
                $"Expected only the matched validation errors, but found others.{TestValidationResult<object>.DescribeMessages(unmatched)}",
                unmatched);
        }

        return this;
    }

    public TestValidationContinuation Narrow(IEnumerable<ValidationFailure> matchedFailures) => new(_allFailures, matchedFailures);

    public IEnumerator<ValidationFailure> GetEnumerator() => _matchedFailures.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
