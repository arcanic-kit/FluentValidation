using System.Collections;

namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Checks that the value is not empty: not <see langword="null"/>, not an empty or whitespace string, not an empty collection,
/// and not the default value of its type.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class NotEmptyValidator<T, TProperty> : PropertyValidator<T, TProperty>, INotEmptyValidator
{
    /// <inheritdoc />
    public override string Name => "NotEmptyValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, TProperty value) => !EmptyValues.IsEmpty(value);
}

/// <summary>
/// Checks that the value is empty: <see langword="null"/>, an empty or whitespace string, an empty collection, or the default value of its type.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The type of the property.</typeparam>
public class EmptyValidator<T, TProperty> : PropertyValidator<T, TProperty>
{
    /// <inheritdoc />
    public override string Name => "EmptyValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, TProperty value) => EmptyValues.IsEmpty(value);
}

/// <summary>
/// Defines what an empty value is for <see cref="NotEmptyValidator{T, TProperty}"/> and <see cref="EmptyValidator{T, TProperty}"/>.
/// </summary>
internal static class EmptyValues
{
    public static bool IsEmpty<TProperty>(TProperty value) => value switch
    {
        null => true,
        string text => string.IsNullOrWhiteSpace(text),
        ICollection collection => collection.Count == 0,
        IEnumerable enumerable => !HasAny(enumerable),
        _ => EqualityComparer<TProperty>.Default.Equals(value, default!),
    };

    private static bool HasAny(IEnumerable enumerable)
    {
        var enumerator = enumerable.GetEnumerator();

        try
        {
            return enumerator.MoveNext();
        }
        finally
        {
            (enumerator as IDisposable)?.Dispose();
        }
    }
}
