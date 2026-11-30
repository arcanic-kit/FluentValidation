using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// A validator inside a rule, with its options and conditions.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the value the validator checks.</typeparam>
internal sealed class RuleComponent<T, TProperty> : IRuleComponent<T>
{
    private readonly IPropertyValidator<T, TProperty>? _validator;
    private readonly IAsyncPropertyValidator<T, TProperty>? _asyncValidator;
    private string? _errorMessage;
    private Func<ValidationContext<T>, object?, string>? _errorMessageFactory;
    private Func<ValidationContext<T>, bool>? _condition;
    private Func<ValidationContext<T>, CancellationToken, Task<bool>>? _asyncCondition;

    /// <summary>
    /// Initializes a new instance of the <see cref="RuleComponent{T, TProperty}"/> class.
    /// A validator that implements both interfaces runs synchronously with <c>Validate</c> and asynchronously with <c>ValidateAsync</c>.
    /// </summary>
    /// <param name="validator">The synchronous implementation, if any.</param>
    /// <param name="asyncValidator">The asynchronous implementation, if any.</param>
    public RuleComponent(IPropertyValidator<T, TProperty>? validator, IAsyncPropertyValidator<T, TProperty>? asyncValidator)
    {
        if (validator is null && asyncValidator is null)
        {
            throw new ArgumentException("A rule component needs a synchronous or an asynchronous validator.", nameof(validator));
        }

        _validator = validator;
        _asyncValidator = asyncValidator;
    }

    /// <inheritdoc />
    public IPropertyValidator Validator => (IPropertyValidator?)_validator ?? _asyncValidator!;

    /// <inheritdoc />
    public string? ErrorCode { get; set; }

    /// <inheritdoc />
    public Func<ValidationContext<T>, object?, object?>? CustomStateProvider { get; set; }

    /// <inheritdoc />
    public Func<ValidationContext<T>, object?, Severity>? SeverityProvider { get; set; }

    /// <inheritdoc />
    public bool HasCondition => _condition is not null;

    /// <inheritdoc />
    public bool HasAsyncCondition => _asyncCondition is not null;

    /// <inheritdoc />
    public void SetErrorMessage(string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(errorMessage);

        _errorMessage = errorMessage;
        _errorMessageFactory = null;
    }

    /// <inheritdoc />
    public void SetErrorMessage(Func<ValidationContext<T>, object?, string> errorFactory)
    {
        ArgumentNullException.ThrowIfNull(errorFactory);

        _errorMessageFactory = errorFactory;
        _errorMessage = null;
    }

    /// <inheritdoc />
    public void ApplyCondition(Func<ValidationContext<T>, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);

        var existing = _condition;
        _condition = existing is null ? condition : context => existing(context) && condition(context);
    }

    /// <inheritdoc />
    public void ApplyAsyncCondition(Func<ValidationContext<T>, CancellationToken, Task<bool>> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);

        var existing = _asyncCondition;
        _asyncCondition = existing is null
            ? condition
            : async (context, cancellation) => await existing(context, cancellation).ConfigureAwait(false)
                && await condition(context, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public string GetUnformattedErrorMessage() =>
        _errorMessage ?? Validator.GetDefaultMessageTemplate(ErrorCode ?? ValidatorOptions.Global.ErrorCodeResolver(Validator));

    /// <summary>
    /// Evaluates the conditions of the component: the synchronous ones first, then the asynchronous ones.
    /// </summary>
    public async ValueTask<bool> InvokeConditionsAsync(ValidationContext<T> context, bool useAsync, CancellationToken cancellation)
    {
        if (_condition is not null && !_condition(context))
        {
            return false;
        }

        if (_asyncCondition is null)
        {
            return true;
        }

        if (!useAsync)
        {
            throw new AsyncValidatorInvokedSynchronouslyException(context.ValidatorType);
        }

        return await _asyncCondition(context, cancellation).ConfigureAwait(false);
    }

    /// <summary>
    /// Runs the validator. Asynchronous validators run only in an asynchronous validation; in a synchronous one they throw.
    /// </summary>
    public ValueTask<bool> ValidateAsync(ValidationContext<T> context, TProperty value, bool useAsync, CancellationToken cancellation)
    {
        if (_asyncValidator is not null && (useAsync || _validator is null))
        {
            if (!useAsync)
            {
                throw new AsyncValidatorInvokedSynchronouslyException(context.ValidatorType);
            }

            return new ValueTask<bool>(_asyncValidator.IsValidAsync(context, value, cancellation));
        }

        return new ValueTask<bool>(_validator!.IsValid(context, value));
    }

    /// <summary>
    /// Builds the error message of a failure: the custom message or the default one, with its placeholders replaced.
    /// </summary>
    public string GetErrorMessage(ValidationContext<T> context, object? value, string errorCode)
    {
        var template = _errorMessageFactory?.Invoke(context, value)
            ?? _errorMessage
            ?? Validator.GetDefaultMessageTemplate(errorCode);

        return context.MessageFormatter.BuildMessage(template);
    }
}
