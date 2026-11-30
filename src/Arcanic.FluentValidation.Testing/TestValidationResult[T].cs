using System.Linq.Expressions;
using System.Text;
using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation.Testing;

/// <summary>
/// A validation result with assertion methods. Failed assertions throw a <see cref="ValidationTestException"/>, which every test framework reports as a failure.
/// </summary>
/// <typeparam name="T">The type of the validated object.</typeparam>
public class TestValidationResult<T> : ValidationResult
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestValidationResult{T}"/> class from a validation result.
    /// </summary>
    /// <param name="validationResult">The validation result.</param>
    public TestValidationResult(ValidationResult validationResult)
        : base(validationResult?.Errors ?? throw new ArgumentNullException(nameof(validationResult)))
    {
        RuleSetsExecuted = validationResult.RuleSetsExecuted;
    }

    /// <summary>
    /// Asserts that there is at least one failure for a property.
    /// </summary>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="memberAccessor">Selects the property, for example <c>x =&gt; x.Name</c>, <c>x =&gt; x.Address.Line1</c> or <c>x =&gt; x.Orders[0].Total</c>.</param>
    /// <returns>The failures of the property, to make further assertions.</returns>
    /// <exception cref="ValidationTestException">The property has no failure.</exception>
    public ITestValidationWith ShouldHaveValidationErrorFor<TProperty>(Expression<Func<T, TProperty>> memberAccessor) =>
        ShouldHaveValidationErrorFor(MemberPath.From(memberAccessor));

    /// <summary>
    /// Asserts that there is at least one failure for a property path.
    /// </summary>
    /// <param name="propertyName">The property path, as it appears in <see cref="ValidationFailure.PropertyName"/>, for example <c>Orders[0].Total</c>.</param>
    /// <returns>The failures of the property, to make further assertions.</returns>
    /// <exception cref="ValidationTestException">The property has no failure.</exception>
    public ITestValidationWith ShouldHaveValidationErrorFor(string propertyName)
    {
        ArgumentNullException.ThrowIfNull(propertyName);

        var matched = Errors.Where(failure => failure.PropertyName == propertyName).ToList();
        if (matched.Count == 0)
        {
            throw new ValidationTestException(
                $"Expected a validation error for property '{propertyName}'.{DescribeProperties(Errors)}",
                Errors);
        }

        return new TestValidationContinuation(Errors, matched);
    }

    /// <summary>
    /// Asserts that there is no failure for a property.
    /// </summary>
    /// <typeparam name="TProperty">The type of the property.</typeparam>
    /// <param name="memberAccessor">Selects the property.</param>
    /// <exception cref="ValidationTestException">The property has a failure.</exception>
    public void ShouldNotHaveValidationErrorFor<TProperty>(Expression<Func<T, TProperty>> memberAccessor) =>
        ShouldNotHaveValidationErrorFor(MemberPath.From(memberAccessor));

    /// <summary>
    /// Asserts that there is no failure for a property path.
    /// </summary>
    /// <param name="propertyName">The property path.</param>
    /// <exception cref="ValidationTestException">The property has a failure.</exception>
    public void ShouldNotHaveValidationErrorFor(string propertyName)
    {
        ArgumentNullException.ThrowIfNull(propertyName);

        var matched = Errors.Where(failure => failure.PropertyName == propertyName).ToList();
        if (matched.Count > 0)
        {
            throw new ValidationTestException(
                $"Expected no validation errors for property '{propertyName}'.{DescribeMessages(matched)}",
                matched);
        }
    }

    /// <summary>
    /// Asserts that validation succeeded.
    /// </summary>
    /// <exception cref="ValidationTestException">There is at least one failure.</exception>
    public void ShouldNotHaveAnyValidationErrors()
    {
        if (Errors.Count > 0)
        {
            throw new ValidationTestException($"Expected no validation errors.{DescribeMessages(Errors)}", Errors);
        }
    }

    /// <summary>
    /// Asserts that validation failed, whatever the property.
    /// </summary>
    /// <returns>Every failure, to make further assertions.</returns>
    /// <exception cref="ValidationTestException">There is no failure.</exception>
    public ITestValidationContinuation ShouldHaveAnyValidationError()
    {
        if (Errors.Count == 0)
        {
            throw new ValidationTestException("Expected at least one validation error, but none were found.");
        }

        return new TestValidationContinuation(Errors, Errors);
    }

    private static string DescribeProperties(IReadOnlyCollection<ValidationFailure> failures)
    {
        if (failures.Count == 0)
        {
            return " There were no validation errors.";
        }

        var builder = new StringBuilder().AppendLine().AppendLine("----").AppendLine("Properties with validation errors:");
        var index = 0;
        foreach (var propertyName in failures.Select(failure => failure.PropertyName).Distinct())
        {
            builder.Append('[').Append(index++).Append("]: ").AppendLine(propertyName.Length == 0 ? "(root)" : propertyName);
        }

        return builder.ToString().TrimEnd();
    }

    internal static string DescribeMessages(IReadOnlyCollection<ValidationFailure> failures)
    {
        var builder = new StringBuilder().AppendLine().AppendLine("----").AppendLine("Validation errors:");
        var index = 0;
        foreach (var failure in failures)
        {
            builder.Append('[').Append(index++).Append("]: ").Append(failure.PropertyName).Append(": ").AppendLine(failure.ErrorMessage);
        }

        return builder.ToString().TrimEnd();
    }
}
