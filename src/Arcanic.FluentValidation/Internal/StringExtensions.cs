using System.Text;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// String helpers used to build display names.
/// </summary>
internal static class StringExtensions
{
    /// <summary>
    /// Splits a PascalCase name into words: <c>FirstName</c> becomes <c>First Name</c>, <c>CustomerID</c> becomes <c>Customer ID</c>,
    /// and the dots of a nested path are replaced by spaces (<c>Address.Line1</c> becomes <c>Address Line1</c>).
    /// </summary>
    /// <param name="input">The name to split.</param>
    /// <returns>The split name.</returns>
    public static string SplitPascalCase(this string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        var builder = new StringBuilder(input.Length + 8);

        for (var i = 0; i < input.Length; i++)
        {
            var current = input[i];
            var hasNext = i + 1 < input.Length;

            if (char.IsUpper(current))
            {
                var previousIsLower = i > 1 && !char.IsUpper(input[i - 1]);
                var nextIsLower = hasNext && !char.IsUpper(input[i + 1]);

                // A capital starts a new word after a lowercase letter, or when it begins a word inside an acronym (HTMLParser).
                if (previousIsLower || nextIsLower)
                {
                    builder.Append(' ');
                }
            }

            // A dot that separates two path segments becomes the word break added before the next capital.
            var isSegmentDot = current == '.' && hasNext && char.IsUpper(input[i + 1]);
            if (!isSegmentDot)
            {
                builder.Append(current);
            }
        }

        return builder.ToString().Trim();
    }
}
