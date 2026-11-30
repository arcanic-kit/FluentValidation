namespace Arcanic.FluentValidation.Results;

/// <summary>
/// The result of running a validator.
/// </summary>
public class ValidationResult
{
    private List<ValidationFailure> _errors;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationResult"/> class with no errors.
    /// </summary>
    public ValidationResult()
    {
        _errors = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationResult"/> class with the specified failures.
    /// </summary>
    /// <param name="failures">The validation failures. <see langword="null"/> entries are ignored.</param>
    public ValidationResult(IEnumerable<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(failures);

        _errors = failures.Where(failure => failure is not null).ToList();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationResult"/> class that uses the specified list as its errors, without copying it.
    /// Failures added to the list later (for example by the remaining rules of a validation run) are part of the result.
    /// </summary>
    /// <param name="errors">The list of failures.</param>
    internal ValidationResult(List<ValidationFailure> errors)
    {
        _errors = errors;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationResult"/> class that combines several results.
    /// </summary>
    /// <param name="otherResults">The results to combine. Their errors and executed rule sets are merged.</param>
    public ValidationResult(IEnumerable<ValidationResult> otherResults)
    {
        ArgumentNullException.ThrowIfNull(otherResults);

        var results = otherResults.ToList();
        _errors = results.SelectMany(result => result.Errors).ToList();
        RuleSetsExecuted = results
            .Where(result => result.RuleSetsExecuted is not null)
            .SelectMany(result => result.RuleSetsExecuted!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>
    /// Gets a value indicating whether validation succeeded, that is, whether there are no errors.
    /// </summary>
    public virtual bool IsValid => _errors.Count == 0;

    /// <summary>
    /// Gets or sets the validation failures.
    /// </summary>
    public List<ValidationFailure> Errors
    {
        get => _errors;
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            _errors = value.Where(failure => failure is not null).ToList();
        }
    }

    /// <summary>
    /// Gets or sets the names of the rule sets that were executed.
    /// </summary>
    public string[] RuleSetsExecuted { get; set; } = [];

    /// <summary>
    /// Returns the error messages, one per line.
    /// </summary>
    /// <returns>The error messages separated by <see cref="Environment.NewLine"/>.</returns>
    public override string ToString() => ToString(Environment.NewLine);

    /// <summary>
    /// Returns the error messages separated by the specified separator.
    /// </summary>
    /// <param name="separator">The separator to put between messages.</param>
    /// <returns>The error messages.</returns>
    public string ToString(string separator) => string.Join(separator, _errors.Select(failure => failure.ErrorMessage));

    /// <summary>
    /// Groups the error messages by property path.
    /// </summary>
    /// <returns>A dictionary from property path to that property's error messages, in the order they occurred.</returns>
    public IDictionary<string, string[]> ToDictionary() => _errors
        .GroupBy(failure => failure.PropertyName)
        .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).ToArray());
}
