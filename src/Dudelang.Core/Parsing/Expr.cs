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

    public SourceSpan Span { get; }

    /// <summary>
    /// The operand a chain continues into, or null for an expression that can't start with another one. Walk
    /// this with a loop, not recursion, because nothing limits how far it goes.
    /// </summary>
    internal virtual Expr? LeftSide => null;
}

public sealed record NumberExpr(double Value, SourceSpan Span) : Expr(Span);

public sealed record StringExpr(string Value, SourceSpan Span) : Expr(Span);

public sealed record BoolExpr(bool Value, SourceSpan Span) : Expr(Span);

public sealed record NullExpr(SourceSpan Span) : Expr(Span);

public sealed record NameExpr(string Name, SourceSpan Span) : Expr(Span);

public sealed record ListExpr(IReadOnlyList<Expr> Items, SourceSpan Span) : Expr(Span);

/// <summary>Reads one line of input.</summary>
public sealed record ReadLineExpr(SourceSpan Span) : Expr(Span);

public sealed record UnaryExpr(UnaryOperator Operator, Expr Operand, SourceSpan Span) : Expr(Span);

/// <summary>An operation that always evaluates both sides.</summary>
public sealed record BinaryExpr(BinaryOperator Operator, Expr Left, Expr Right, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Left;
}

/// <summary>An operation that evaluates its right side only when that decides the result.</summary>
public sealed record LogicalExpr(LogicalOperator Operator, Expr Left, Expr Right, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Left;
}

public sealed record CallExpr(Expr Callee, IReadOnlyList<Expr> Arguments, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Callee;
}

public sealed record IndexExpr(Expr Target, Expr Index, SourceSpan Span) : Expr(Span)
{
    internal override Expr? LeftSide => Target;
}

public enum UnaryOperator
{
    Not,
    Negate,
}

public enum LogicalOperator
{
    Or,
    And,
}

public enum BinaryOperator
{
    Equal,
    NotEqual,
    Greater,
    Less,
    GreaterOrEqual,
    LessOrEqual,
    Add,
    Subtract,
    Multiply,
    Divide,
    Modulo,
}
