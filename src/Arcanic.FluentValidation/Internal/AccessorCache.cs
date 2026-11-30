using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// Caches the compiled delegates of property expressions, so that creating a validator instance doesn't compile them again.
/// </summary>
/// <typeparam name="T">The type the expressions start from.</typeparam>
internal static class AccessorCache<T>
{
    private static readonly ConcurrentDictionary<AccessorKey, Delegate> Cache = new();

    /// <summary>
    /// Gets the compiled delegate of an expression, compiling it on first use.
    /// Only expressions that are a plain chain of member accesses (and conversions) from the parameter are cached; any other expression
    /// (method calls, captured variables, ...) is compiled every time, because two such expressions can look alike and still differ.
    /// </summary>
    /// <typeparam name="TProperty">The type the expression returns.</typeparam>
    /// <param name="expression">The expression to compile.</param>
    /// <param name="cachePrefix">Separates entries of different kinds of rules for the same expression.</param>
    /// <returns>The compiled delegate.</returns>
    public static Func<T, TProperty> GetCachedAccessor<TProperty>(Expression<Func<T, TProperty>> expression, string cachePrefix = "")
    {
        ArgumentNullException.ThrowIfNull(expression);

        if (ValidatorOptions.Global.DisableAccessorCache || !TryBuildKey(expression, cachePrefix, out var key))
        {
            return expression.Compile();
        }

        return (Func<T, TProperty>)Cache.GetOrAdd(key, static (_, expr) => expr.Compile(), expression);
    }

    /// <summary>
    /// Removes every cached delegate.
    /// </summary>
    public static void Clear() => Cache.Clear();

    private static bool TryBuildKey<TProperty>(Expression<Func<T, TProperty>> expression, string cachePrefix, out AccessorKey key)
    {
        // The path is collected from the innermost node outwards; the order is the same for equal expressions, which is all the key needs.
        var path = new List<object>(4);
        var current = expression.Body;

        while (true)
        {
            switch (current)
            {
                case ParameterExpression:
                    key = new AccessorKey(typeof(TProperty), cachePrefix, path.ToArray());
                    return true;

                case MemberExpression { Expression: not null } member:
                    path.Add(member.Member);
                    current = member.Expression;
                    break;

                case UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } convert:
                    path.Add(convert.Type);
                    current = convert.Operand;
                    break;

                default:
                    key = default;
                    return false;
            }
        }
    }

    /// <summary>
    /// Identifies an expression by its result type and the members and conversions it goes through.
    /// </summary>
    private readonly struct AccessorKey(Type propertyType, string prefix, object[] path) : IEquatable<AccessorKey>
    {
        private readonly Type _propertyType = propertyType;
        private readonly string _prefix = prefix;
        private readonly object[] _path = path;

        public bool Equals(AccessorKey other) =>
            _propertyType == other._propertyType
            && string.Equals(_prefix, other._prefix, StringComparison.Ordinal)
            && _path.AsSpan().SequenceEqual(other._path);

        public override bool Equals(object? obj) => obj is AccessorKey other && Equals(other);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_propertyType);
            hash.Add(_prefix, StringComparer.Ordinal);

            foreach (var segment in _path)
            {
                hash.Add(segment);
            }

            return hash.ToHashCode();
        }
    }
}
