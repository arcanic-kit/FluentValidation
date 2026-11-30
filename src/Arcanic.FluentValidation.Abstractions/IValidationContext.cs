namespace Arcanic.FluentValidation;

/// <summary>
/// Describes a single validation run: the instance being validated and the state shared by the rules that validate it.
/// </summary>
public interface IValidationContext
{
    /// <summary>
    /// Gets the object being validated.
    /// </summary>
    object? InstanceToValidate { get; }

    /// <summary>
    /// Gets additional data that is shared by every rule and child validator of the validation run.
    /// </summary>
    IDictionary<string, object?> RootContextData { get; }

    /// <summary>
    /// Gets the context of the parent validator when this context belongs to a child validator; otherwise <see langword="null"/>.
    /// </summary>
    IValidationContext? ParentContext { get; }

    /// <summary>
    /// Gets a value indicating whether this context belongs to a child validator.
    /// </summary>
    bool IsChildContext { get; }

    /// <summary>
    /// Gets a value indicating whether this context belongs to a child validator that validates an element of a collection.
    /// </summary>
    bool IsChildCollectionContext { get; }

    /// <summary>
    /// Gets a value indicating whether the validation runs asynchronously.
    /// </summary>
    bool IsAsync { get; }

    /// <summary>
    /// Gets a value indicating whether a <see cref="ValidationException"/> is thrown when validation fails.
    /// </summary>
    bool ThrowOnFailures { get; }
}
