namespace Arcanic.FluentValidation.Validators;

/// <summary>
/// Checks that a decimal fits a SQL-style <c>decimal(precision, scale)</c>: at most <see cref="Scale"/> digits after the decimal point and
/// at most <see cref="Precision"/> - <see cref="Scale"/> digits before it.
/// </summary>
/// <typeparam name="T">The type of object being validated.</typeparam>
public class ScalePrecisionValidator<T> : PropertyValidator<T, decimal>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScalePrecisionValidator{T}"/> class.
    /// </summary>
    /// <param name="precision">The maximum total number of digits.</param>
    /// <param name="scale">The maximum number of digits after the decimal point.</param>
    /// <param name="ignoreTrailingZeros">Whether trailing zeros after the decimal point are ignored, so that <c>1.50</c> has a scale of 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">The scale is negative, the precision is not positive, or the scale is greater than the precision.</exception>
    public ScalePrecisionValidator(int precision, int scale, bool ignoreTrailingZeros = false)
    {
        if (scale < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scale), $"Scale must be a positive integer. [value:{scale}].");
        }

        if (precision <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(precision), $"Precision must be greater than zero. [value:{precision}].");
        }

        if (scale > precision)
        {
            throw new ArgumentOutOfRangeException(nameof(scale), $"Scale must be less than precision. [scale:{scale}, precision:{precision}].");
        }

        Precision = precision;
        Scale = scale;
        IgnoreTrailingZeros = ignoreTrailingZeros;
    }

    /// <inheritdoc />
    public override string Name => "ScalePrecisionValidator";

    /// <summary>
    /// Gets the maximum total number of digits.
    /// </summary>
    public int Precision { get; }

    /// <summary>
    /// Gets the maximum number of digits after the decimal point.
    /// </summary>
    public int Scale { get; }

    /// <summary>
    /// Gets a value indicating whether trailing zeros after the decimal point are ignored.
    /// </summary>
    public bool IgnoreTrailingZeros { get; }

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, decimal value)
    {
        var (digits, scale) = Measure(value);
        var integerDigits = digits - scale;

        if (scale <= Scale && integerDigits <= Precision - Scale)
        {
            return true;
        }

        // Report the value as if it were padded with zeros up to the expected scale, so that, for a decimal(3, 2),
        // "123" reads as 5 digits with 2 decimals instead of 3 digits with 0 decimals (which would look valid).
        var reportedScale = Math.Max(scale, Scale);
        var reportedDigits = Math.Max(integerDigits, 1) + reportedScale;

        context.MessageFormatter
            .AppendArgument("ExpectedPrecision", Precision)
            .AppendArgument("ExpectedScale", Scale)
            .AppendArgument("Digits", reportedDigits)
            .AppendArgument("ActualScale", reportedScale);

        return false;
    }

    private (int Digits, int Scale) Measure(decimal value)
    {
        Span<int> bits = stackalloc int[4];
        decimal.GetBits(value, bits);

        var mantissa = ((UInt128)(uint)bits[2] << 64) | ((UInt128)(uint)bits[1] << 32) | (uint)bits[0];
        var scale = (bits[3] >> 16) & 0xFF;

        if (IgnoreTrailingZeros)
        {
            while (scale > 0 && mantissa % 10 == 0)
            {
                mantissa /= 10;
                scale--;
            }
        }

        var digits = 0;
        while (mantissa > 0)
        {
            mantissa /= 10;
            digits++;
        }

        return (digits, scale);
    }
}
