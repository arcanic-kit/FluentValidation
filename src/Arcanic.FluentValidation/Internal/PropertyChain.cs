using System.Linq.Expressions;
using System.Reflection;

namespace Arcanic.FluentValidation.Internal;

/// <summary>
/// The path from the root object to the property being validated, such as <c>Customer</c>, <c>Address</c>, <c>Line1</c>.
/// </summary>
public class PropertyChain
{
    private readonly List<string> _memberNames;

    /// <summary>
    /// Initializes a new, empty instance of the <see cref="PropertyChain"/> class.
    /// </summary>
    public PropertyChain()
    {
        _memberNames = new List<string>(2);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyChain"/> class that copies another chain.
    /// </summary>
    /// <param name="parent">The chain to copy. <see langword="null"/> creates an empty chain.</param>
    public PropertyChain(PropertyChain? parent)
    {
        _memberNames = parent is null ? new List<string>(2) : new List<string>(parent._memberNames);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyChain"/> class from member names.
    /// </summary>
    /// <param name="memberNames">The member names, from the outermost to the innermost.</param>
    public PropertyChain(IEnumerable<string> memberNames)
    {
        ArgumentNullException.ThrowIfNull(memberNames);

        _memberNames = memberNames.Where(name => !string.IsNullOrEmpty(name)).ToList();
    }

    /// <summary>
    /// Gets the number of segments in the chain.
    /// </summary>
    public int Count => _memberNames.Count;

    /// <summary>
    /// Creates a chain from the member accesses of a lambda expression. For <c>x =&gt; x.Address.Line1</c> the chain is <c>Address</c>, <c>Line1</c>.
    /// The walk stops at the first expression that is not a member access, such as a method call.
    /// </summary>
    /// <param name="expression">The lambda expression.</param>
    /// <returns>The chain of member names.</returns>
    public static PropertyChain FromExpression(LambdaExpression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var memberNames = new Stack<string>();
        var current = Unwrap(expression.Body) as MemberExpression;

        while (current is not null)
        {
            memberNames.Push(current.Member.Name);
            current = current.Expression is null ? null : Unwrap(current.Expression) as MemberExpression;
        }

        return new PropertyChain(memberNames);
    }

    /// <summary>
    /// Adds a member to the end of the chain.
    /// </summary>
    /// <param name="member">The member to add.</param>
    public void Add(MemberInfo member)
    {
        ArgumentNullException.ThrowIfNull(member);

        Add(member.Name);
    }

    /// <summary>
    /// Adds a property name to the end of the chain. Empty names are ignored.
    /// </summary>
    /// <param name="propertyName">The property name to add.</param>
    public void Add(string? propertyName)
    {
        if (!string.IsNullOrEmpty(propertyName))
        {
            _memberNames.Add(propertyName);
        }
    }

    /// <summary>
    /// Appends an indexer to the last segment of the chain, for example to turn <c>Orders</c> into <c>Orders[0]</c>.
    /// </summary>
    /// <param name="indexer">The index or key.</param>
    /// <param name="surroundWithBrackets">Whether to surround the indexer with square brackets.</param>
    public void AddIndexer(object indexer, bool surroundWithBrackets = true)
    {
        ArgumentNullException.ThrowIfNull(indexer);

        var text = surroundWithBrackets ? $"[{indexer}]" : indexer.ToString() ?? string.Empty;

        if (_memberNames.Count == 0)
        {
            _memberNames.Add(text);
            return;
        }

        _memberNames[^1] += text;
    }

    /// <summary>
    /// Determines whether this chain starts with every segment of another chain.
    /// </summary>
    /// <param name="parentChain">The chain to compare against.</param>
    /// <returns><see langword="true"/> if <paramref name="parentChain"/> is a prefix of this chain; otherwise <see langword="false"/>.</returns>
    public bool IsChildChainOf(PropertyChain parentChain)
    {
        ArgumentNullException.ThrowIfNull(parentChain);

        return ToString().StartsWith(parentChain.ToString(), StringComparison.Ordinal);
    }

    /// <summary>
    /// Builds the full path of a property that belongs to the object at the end of this chain.
    /// </summary>
    /// <param name="propertyName">The property name. <see langword="null"/> or empty returns the chain itself.</param>
    /// <returns>The property path, for example <c>Address.Line1</c>.</returns>
    public string BuildPropertyPath(string? propertyName)
    {
        if (_memberNames.Count == 0)
        {
            return propertyName ?? string.Empty;
        }

        var chain = ToString();

        return string.IsNullOrEmpty(propertyName)
            ? chain
            : chain + ValidatorOptions.Global.PropertyChainSeparator + propertyName;
    }

    /// <summary>
    /// Returns the segments joined by <see cref="ValidatorConfiguration.PropertyChainSeparator"/>.
    /// </summary>
    /// <returns>The property path.</returns>
    public override string ToString() => _memberNames.Count switch
    {
        0 => string.Empty,
        1 => _memberNames[0],
        _ => string.Join(ValidatorOptions.Global.PropertyChainSeparator, _memberNames),
    };

    private static Expression Unwrap(Expression expression)
    {
        while (expression is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
        {
            expression = unary.Operand;
        }

        return expression;
    }
}
