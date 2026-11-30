namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Runs a rule when any of the combined selectors would run it.
/// </summary>
public class CompositeValidatorSelector : IValidatorSelector
{
    private readonly IValidatorSelector[] _selectors;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompositeValidatorSelector"/> class.
    /// </summary>
    /// <param name="selectors">The selectors to combine.</param>
    public CompositeValidatorSelector(IEnumerable<IValidatorSelector> selectors)
    {
        ArgumentNullException.ThrowIfNull(selectors);

        _selectors = selectors.ToArray();
    }

    /// <summary>
    /// Gets the combined selectors.
    /// </summary>
    public IEnumerable<IValidatorSelector> Selectors => _selectors;

    /// <inheritdoc />
    public bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context)
    {
        foreach (var selector in _selectors)
        {
            if (selector.CanExecute(rule, propertyPath, context))
            {
                return true;
            }
        }

        return false;
    }
}
