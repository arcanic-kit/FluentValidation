using System.Linq.Expressions;
using System.Reflection;
using Arcanic.FluentValidation.Internal;
using Arcanic.FluentValidation.Resources;
using Arcanic.FluentValidation.Results;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation;

/// <summary>
/// Global settings that apply to every validator. Accessed through <see cref="ValidatorOptions.Global"/>.
/// </summary>
public class ValidatorConfiguration
{
    private ILanguageManager _languageManager = new LanguageManager();
    private string _propertyChainSeparator = ".";
    private Func<MessageFormatter> _messageFormatterFactory = () => new MessageFormatter();
    private Func<Type, MemberInfo?, LambdaExpression?, string?> _propertyNameResolver = DefaultPropertyNameResolver;
    private Func<Type, MemberInfo?, LambdaExpression?, string?> _displayNameResolver = DefaultDisplayNameResolver;
    private Func<IPropertyValidator, string> _errorCodeResolver = DefaultErrorCodeResolver;
    private Func<ValidationFailure, IValidationContext, object?, IValidationRule, IRuleComponent, ValidationFailure> _onFailureCreated = DefaultOnFailureCreated;

    /// <summary>
    /// Gets or sets the default cascade mode between the rules of a validator. Defaults to <see cref="CascadeMode.Continue"/>.
    /// </summary>
    public CascadeMode DefaultClassLevelCascadeMode { get; set; } = CascadeMode.Continue;

    /// <summary>
    /// Gets or sets the default cascade mode between the validators of a rule. Defaults to <see cref="CascadeMode.Continue"/>.
    /// </summary>
    public CascadeMode DefaultRuleLevelCascadeMode { get; set; } = CascadeMode.Continue;

    /// <summary>
    /// Gets or sets the default severity of validation failures. Defaults to <see cref="Severity.Error"/>.
    /// </summary>
    public Severity Severity { get; set; } = Severity.Error;

    /// <summary>
    /// Gets or sets the separator placed between the segments of a nested property path. Defaults to <c>.</c>.
    /// </summary>
    public string PropertyChainSeparator
    {
        get => _propertyChainSeparator;
        set => _propertyChainSeparator = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the language manager used to look up default error messages.
    /// </summary>
    public ILanguageManager LanguageManager
    {
        get => _languageManager;
        set => _languageManager = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets the factories that create the validator selectors used to filter rules by rule set or property.
    /// </summary>
    public ValidatorSelectorOptions ValidatorSelectors { get; } = new();

    /// <summary>
    /// Gets or sets the factory that creates the message formatter of each validation context.
    /// </summary>
    public Func<MessageFormatter> MessageFormatterFactory
    {
        get => _messageFormatterFactory;
        set => _messageFormatterFactory = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the function that determines a rule's property name (used in property paths) from the validated type, member and expression.
    /// The default uses the member chain of the expression, for example <c>Address.Line1</c>.
    /// </summary>
    public Func<Type, MemberInfo?, LambdaExpression?, string?> PropertyNameResolver
    {
        get => _propertyNameResolver;
        set => _propertyNameResolver = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the function that determines a rule's display name (used in messages) from the validated type, member and expression.
    /// Return <see langword="null"/> to fall back to the property name split into words. The default always returns <see langword="null"/>.
    /// </summary>
    public Func<Type, MemberInfo?, LambdaExpression?, string?> DisplayNameResolver
    {
        get => _displayNameResolver;
        set => _displayNameResolver = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the function that determines the error code of a failure when none was set with <c>WithErrorCode</c>.
    /// The default uses the validator's <see cref="IPropertyValidator.Name"/>.
    /// </summary>
    public Func<IPropertyValidator, string> ErrorCodeResolver
    {
        get => _errorCodeResolver;
        set => _errorCodeResolver = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets a function called for every failure created by a property validator, which can modify or replace the failure.
    /// It receives the failure, the validation context, the property value, the rule and the rule component.
    /// </summary>
    public Func<ValidationFailure, IValidationContext, object?, IValidationRule, IRuleComponent, ValidationFailure> OnFailureCreated
    {
        get => _onFailureCreated;
        set => _onFailureCreated = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets a value indicating whether compiled property accessors are cached and shared between validator instances.
    /// Defaults to <see langword="false"/> (the cache is enabled).
    /// </summary>
    public bool DisableAccessorCache { get; set; }

    private static string? DefaultPropertyNameResolver(Type type, MemberInfo? member, LambdaExpression? expression)
    {
        if (expression is not null)
        {
            var chain = PropertyChain.FromExpression(expression);
            if (chain.Count > 0)
            {
                return chain.ToString();
            }
        }

        return member?.Name;
    }

    private static string? DefaultDisplayNameResolver(Type type, MemberInfo? member, LambdaExpression? expression) => null;

    private static string DefaultErrorCodeResolver(IPropertyValidator validator) => validator.Name;

    private static ValidationFailure DefaultOnFailureCreated(ValidationFailure failure, IValidationContext context, object? value, IValidationRule rule, IRuleComponent component) => failure;
}
