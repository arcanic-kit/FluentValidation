using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace Arcanic.FluentValidation.Testing;

/// <summary>
/// Converts a property expression to the property path used in failures, including indexers: <c>x =&gt; x.Orders[0].Total</c> gives <c>Orders[0].Total</c>.
/// </summary>
internal static class MemberPath
{
    public static string From<T, TProperty>(Expression<Func<T, TProperty>> expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        // Expressions without indexers go through the configured resolver, like the rules themselves.
        if (IsMemberChain(expression.Body))
        {
            var member = (Unwrap(expression.Body) as MemberExpression)?.Member;
            return ValidatorOptions.Global.PropertyNameResolver(typeof(T), member, expression) ?? string.Empty;
        }

        var segments = new Stack<string>();
        var current = expression.Body;

        while (true)
        {
            current = Unwrap(current);

            switch (current)
            {
                case ParameterExpression:
                    return Join(segments);

                case MemberExpression { Expression: not null } member:
                    segments.Push(ValidatorOptions.Global.PropertyChainSeparator + member.Member.Name);
                    current = member.Expression;
                    break;

                case MethodCallExpression { Method.Name: "get_Item", Object: not null, Arguments.Count: 1 } indexer:
                    segments.Push($"[{Evaluate(indexer.Arguments[0])}]");
                    current = indexer.Object;
                    break;

                case BinaryExpression { NodeType: ExpressionType.ArrayIndex } arrayIndex:
                    segments.Push($"[{Evaluate(arrayIndex.Right)}]");
                    current = arrayIndex.Left;
                    break;

                default:
                    throw new ArgumentException(
                        $"Cannot determine a property path from the expression '{expression}'. Use the overload that takes the path as a string.",
                        nameof(expression));
            }
        }
    }

    private static bool IsMemberChain(Expression expression)
    {
        var current = Unwrap(expression);

        while (current is MemberExpression { Expression: not null } member)
        {
            current = Unwrap(member.Expression);
        }

        return current is ParameterExpression;
    }

    private static string Join(Stack<string> segments)
    {
        var builder = new StringBuilder();
        foreach (var segment in segments)
        {
            builder.Append(segment);
        }

        var separator = ValidatorOptions.Global.PropertyChainSeparator;
        var path = builder.ToString();

        return path.StartsWith(separator, StringComparison.Ordinal) ? path[separator.Length..] : path;
    }

    private static string Evaluate(Expression expression)
    {
        var value = expression is ConstantExpression constant
            ? constant.Value
            : Expression.Lambda(expression).Compile(preferInterpretation: true).DynamicInvoke();

        return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static Expression Unwrap(Expression expression)
    {
        while (expression is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
        {
            expression = unary.Operand;
        }

        return expression;
    }
}
