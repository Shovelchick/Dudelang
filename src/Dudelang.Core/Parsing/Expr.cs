using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Parsing;

/// <summary>
/// An expression. <see cref="Span"/> is the token an error about the expression should point at: the
/// operator for an operation, otherwise the first token. Parentheses only group, so they leave no node.
/// </summary>
/// <remarks>
/// Record equality compares collections by reference, so compare trees with <see cref="AstPrinter"/>.
/// Operator and postfix chains nest to the left without any limit (<c>1 PLUS 2 PLUS 3 ...</c>); all other
/// nesting is bounded by the parser.
/// </remarks>
public abstract record Expr
{
    private protected Expr(SourceSpan span)
    {
        Span = span;
    }

    /// <summary>The token an error about the expression should point at.</summary>
    public SourceSpan Span { get; }

    /// <summary>
    /// The operand a chain continues into, or null for an expression that can't start with another one. Walk
    /// this with a loop, not recursion, because nothing limits how far it goes.
    /// </summary>
    internal virtual Expr? LeftSide => null;
}

/// <summary>A number literal.</summary>
/// <param name="Value">The number.</param>
/// <param name="Span">The first token of the expression.</param>
public sealed record NumberExpr(double Value, SourceSpan Span) : Expr(Span);

/// <summary>A string literal.</summary>
/// <param name="Value">The text, with escapes decoded.</param>
/// <param name="Span">The first token of the expression.</param>
public sealed record StringExpr(string Value, SourceSpan Span) : Expr(Span);

/// <summary><c>FAR OUT</c> or <c>BUMMER</c>.</summary>
/// <param name="Value">True for <c>FAR OUT</c>.</param>
/// <param name="Span">The first token of the expression.</param>
public sealed record BoolExpr(bool Value, SourceSpan Span) : Expr(Span);

/// <summary><c>NOSSING</c>.</summary>
/// <param name="Span">The first token of the expression.</param>
public sealed record NullExpr(SourceSpan Span) : Expr(Span);

/// <summary>A use of a name.</summary>
/// <param name="Name">The name.</param>
/// <param name="Span">The first token of the expression.</param>
public sealed record NameExpr(string Name, SourceSpan Span) : Expr(Span);

/// <summary>A list literal.</summary>
/// <param name="Items">The element expressions, in order.</param>
/// <param name="Span">The first token of the expression.</param>
public sealed record ListExpr(IReadOnlyList<Expr> Items, SourceSpan Span) : Expr(Span);

/// <summary>Reads one line of input.</summary>
/// <param name="Span">The first token of the expression.</param>
public sealed record ReadLineExpr(SourceSpan Span) : Expr(Span);

/// <summary>A prefix operation.</summary>
/// <param name="Operator">The operation.</param>
/// <param name="Operand">What it applies to.</param>
/// <param name="Span">The operator.</param>
public sealed record UnaryExpr(UnaryOperator Operator, Expr Operand, SourceSpan Span) : Expr(Span);

/// <summary>An operation that always evaluates both sides.</summary>
/// <param name="Operator">The operation.</param>
/// <param name="Left">The left operand.</param>
/// <param name="Right">The right operand.</param>
/// <param name="Span">The operator.</param>
public sealed record BinaryExpr(BinaryOperator Operator, Expr Left, Expr Right, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Left;
}

/// <summary>An operation that evaluates its right side only when that decides the result.</summary>
/// <param name="Operator">The operation.</param>
/// <param name="Left">The left operand.</param>
/// <param name="Right">The right operand.</param>
/// <param name="Span">The operator.</param>
public sealed record LogicalExpr(LogicalOperator Operator, Expr Left, Expr Right, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Left;
}

/// <summary>A function call.</summary>
/// <param name="Callee">The expression being called.</param>
/// <param name="Arguments">The argument expressions, in order.</param>
/// <param name="Span">The first token of the expression.</param>
public sealed record CallExpr(Expr Callee, IReadOnlyList<Expr> Arguments, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Callee;
}

/// <summary>Reads one element of a list or string.</summary>
/// <param name="Target">What is indexed.</param>
/// <param name="Index">The position expression.</param>
/// <param name="Span">The first token of the expression.</param>
public sealed record IndexExpr(Expr Target, Expr Index, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Target;
}

/// <summary>A prefix operator.</summary>
public enum UnaryOperator
{
    /// <summary>Logical not.</summary>
    Not,
    /// <summary>Numeric negation.</summary>
    Negate,
}

/// <summary>An operator that may skip its right side.</summary>
public enum LogicalOperator
{
    /// <summary>Logical or.</summary>
    Or,
    /// <summary>Logical and.</summary>
    And,
}

/// <summary>An operator that evaluates both sides.</summary>
public enum BinaryOperator
{
    /// <summary>Equality.</summary>
    Equal,
    /// <summary>Inequality.</summary>
    NotEqual,
    /// <summary>Greater than.</summary>
    Greater,
    /// <summary>Less than.</summary>
    Less,
    /// <summary>Greater than or equal.</summary>
    GreaterOrEqual,
    /// <summary>Less than or equal.</summary>
    LessOrEqual,
    /// <summary>Addition, or joining when either side is a string.</summary>
    Add,
    /// <summary>Subtraction.</summary>
    Subtract,
    /// <summary>Multiplication.</summary>
    Multiply,
    /// <summary>Division.</summary>
    Divide,
    /// <summary>Remainder.</summary>
    Modulo,
}
