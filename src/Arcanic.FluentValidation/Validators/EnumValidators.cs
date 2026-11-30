namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Checks that an enum value is one of the values defined by the enum. For a <see cref="FlagsAttribute"/> enum,
/// any combination of defined flags is valid. <see langword="null"/> values are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
/// <typeparam name="TProperty">The enum type, or a nullable enum type.</typeparam>
public class EnumValidator<T, TProperty> : PropertyValidator<T, TProperty>
{
    private static readonly Type EnumType = Nullable.GetUnderlyingType(typeof(TProperty)) ?? typeof(TProperty);

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumValidator{T, TProperty}"/> class.
    /// </summary>
    /// <exception cref="InvalidOperationException"><typeparamref name="TProperty"/> is not an enum type.</exception>
    public EnumValidator()
    {
        if (!EnumType.IsEnum)
        {
            throw new InvalidOperationException($"IsInEnum can only be used on enum properties, but the property type is '{typeof(TProperty).Name}'.");
        }
    }

    /// <inheritdoc />
    public override string Name => "EnumValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, TProperty value)
    {
        if (value is null)
        {
            return true;
        }

        if (!EnumType.IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            return Enum.IsDefined(EnumType, value);
        }

        var allFlags = 0UL;
        foreach (var defined in Enum.GetValuesAsUnderlyingType(EnumType))
        {
            allFlags |= ToBits(defined);
        }

        return (ToBits(value) & ~allFlags) == 0;
    }

    private static ulong ToBits(object value) => Type.GetTypeCode(Enum.GetUnderlyingType(EnumType)) switch
    {
        TypeCode.SByte or TypeCode.Int16 or TypeCode.Int32 or TypeCode.Int64 => unchecked((ulong)Convert.ToInt64(value, null)),
        _ => Convert.ToUInt64(value, null),
    };
}

/// <summary>
/// Checks that a string is the name of a value of an enum. <see langword="null"/> strings are valid.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class StringEnumValidator<T> : PropertyValidator<T, string?>
{
    private readonly string[] _names;
    private readonly StringComparison _comparison;

    /// <summary>
    /// Initializes a new instance of the <see cref="StringEnumValidator{T}"/> class.
    /// </summary>
    /// <param name="enumType">The enum type.</param>
    /// <param name="caseSensitive">Whether the names are compared case-sensitively.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="enumType"/> is not an enum type.</exception>
    public StringEnumValidator(Type enumType, bool caseSensitive)
    {
        ArgumentNullException.ThrowIfNull(enumType);

        if (!enumType.IsEnum)
        {
            throw new ArgumentOutOfRangeException(nameof(enumType), $"The type '{enumType.Name}' should be an enum and can't be a nullable type.");
        }

        _names = Enum.GetNames(enumType);
        _comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
    }

    /// <inheritdoc />
    public override string Name => "StringEnumValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, string? value) =>
        value is null || Array.Exists(_names, name => string.Equals(name, value, _comparison));

    /// <inheritdoc />
    public override string GetDefaultMessageTemplate(string errorCode) => Localized(errorCode, "EnumValidator");
}
