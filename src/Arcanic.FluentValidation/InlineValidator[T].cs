namespace Arcanic.FluentValidation;

/// <summary>
/// A validator whose rules are declared from outside the class, without writing a derived class.
/// </summary>
/// <typeparam name="T">The type of object to validate.</typeparam>
/// <example>
/// <code>
/// var validator = new InlineValidator&lt;Customer&gt;();
/// validator.RuleFor(x =&gt; x.Name).NotEmpty();
/// </code>
/// </example>
public class InlineValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Declares a rule with a function that receives this validator.
    /// </summary>
    /// <typeparam name="TProperty">The type of the validated property.</typeparam>
    /// <param name="ruleCreator">Declares the rule.</param>
    public void Add<TProperty>(Func<InlineValidator<T>, IRuleBuilderOptions<T, TProperty>> ruleCreator)
    {
        ArgumentNullException.ThrowIfNull(ruleCreator);

        ruleCreator(this);
    }
}
