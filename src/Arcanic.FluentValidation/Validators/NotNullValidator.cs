namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Checks that the value is not <see langword="null"/>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class NotNullValidator<T, TProperty> : PropertyValidator<T, TProperty>, INotNullValidator
{
    /// <inheritdoc />
    public override string Name => "NotNullValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, TProperty value) => value is not null;
}

/// <summary>
/// Checks that the value is <see langword="null"/>.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class NullValidator<T, TProperty> : PropertyValidator<T, TProperty>
{
    /// <inheritdoc />
    public override string Name => "NullValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, TProperty value) => value is null;
}
