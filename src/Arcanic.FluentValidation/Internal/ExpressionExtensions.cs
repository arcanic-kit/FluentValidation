using System.Linq.Expressions;
using System.Reflection;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Helpers to inspect property expressions.
/// </summary>
internal static class ExpressionExtensions
{
    /// <summary>
    /// Gets the member accessed by the body of a lambda expression, ignoring conversions, or <see langword="null"/> if the body is not a member access.
    /// </summary>
    public static MemberInfo? GetMember(this LambdaExpression expression)
    {
        var body = expression.Body;

        while (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
        {
            body = unary.Operand;
        }

        return (body as MemberExpression)?.Member;
    }
}
