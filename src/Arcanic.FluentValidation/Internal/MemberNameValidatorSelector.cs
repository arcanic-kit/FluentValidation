using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Runs only the rules of the requested properties. Paths can target nested properties (<c>Address.Line1</c>),
/// one collection element (<c>Orders[0].Total</c>) or every element (<c>Orders[].Total</c>).
/// </summary>
public partial class MemberNameValidatorSelector : IValidatorSelector
{
    private readonly string[] _memberNames;

    /// <summary>
    /// Initializes a new instance of the <see cref="MemberNameValidatorSelector"/> class.
    /// </summary>
    /// <param name="memberNames">The paths of the properties to validate.</param>
    public MemberNameValidatorSelector(IEnumerable<string> memberNames)
    {
        ArgumentNullException.ThrowIfNull(memberNames);

        _memberNames = memberNames.Where(name => name is not null).ToArray();
    }

    /// <summary>
    /// Gets the paths of the properties to validate.
    /// </summary>
    public IEnumerable<string> MemberNames => _memberNames;

    /// <summary>
    /// Creates a selector from property expressions.
    /// </summary>
    /// <typeparam name="T">The type of object being validated.</typeparam>
    /// <param name="propertyExpressions">Expressions that select the properties to validate.</param>
    /// <returns>The selector.</returns>
    public static MemberNameValidatorSelector FromExpressions<T>(params Expression<Func<T, object?>>[] propertyExpressions)
    {
        ArgumentNullException.ThrowIfNull(propertyExpressions);

        return new MemberNameValidatorSelector(MemberNamesFromExpressions(propertyExpressions));
    }

    /// <summary>
    /// Gets the property paths of property expressions.
    /// </summary>
    /// <typeparam name="T">The type the expressions start from.</typeparam>
    /// <param name="propertyExpressions">The expressions.</param>
    /// <returns>The property paths.</returns>
    public static string[] MemberNamesFromExpressions<T>(params Expression<Func<T, object?>>[] propertyExpressions)
    {
        ArgumentNullException.ThrowIfNull(propertyExpressions);

        return propertyExpressions.Select(expression => PropertyChain.FromExpression(expression).ToString()).ToArray();
    }

    /// <inheritdoc />
    public bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(rule);

        // An Include validates the same object: let it through, its own rules are filtered by this selector.
        if (rule is IIncludeRule)
        {
            return true;
        }

        propertyPath ??= string.Empty;
        string? wildcardPath = null;

        foreach (var memberName in _memberNames)
        {
            if (Matches(memberName, propertyPath))
            {
                return true;
            }

            if (memberName.Contains("[]", StringComparison.Ordinal))
            {
                wildcardPath ??= IndexerPattern().Replace(propertyPath, "[]");
                if (Matches(memberName, wildcardPath))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool Matches(string memberName, string propertyPath)
    {
        if (string.Equals(memberName, propertyPath, StringComparison.Ordinal))
        {
            return true;
        }

        // The requested member is nested inside the property: run the rule so that child validators are reached.
        if (IsPrefix(propertyPath, memberName))
        {
            return true;
        }

        // The property is nested inside the requested member: validate the whole member.
        return IsPrefix(memberName, propertyPath);
    }

    private static bool IsPrefix(string prefix, string path)
    {
        if (prefix.Length == 0 || path.Length <= prefix.Length || !path.StartsWith(prefix, StringComparison.Ordinal))
        {
            return false;
        }

        var next = path[prefix.Length];
        return next == '[' || path.AsSpan(prefix.Length).StartsWith(ValidatorOptions.Global.PropertyChainSeparator, StringComparison.Ordinal);
    }

    [GeneratedRegex(@"\[[^\]]*\]")]
    private static partial Regex IndexerPattern();
}
