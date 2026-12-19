using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Parsing;

/// <summary>A whole program. The optional bookends have no effect, so they are not part of it.</summary>
public sealed record DudeProgram(IReadOnlyList<Stmt> Statements);

/// <summary>A name being declared or assigned to, and where it was written.</summary>
public sealed record Identifier(string Name, SourceSpan Span);

/// <summary>A statement. <see cref="Span"/> is its first token.</summary>
/// <remarks>Record equality compares collections by reference, so compare trees with <see cref="AstPrinter"/>.</remarks>
public abstract record Stmt
{
    private protected Stmt(SourceSpan span)
    {
        Span = span;
    }

    public SourceSpan Span { get; }
}

public sealed record VarDeclStmt(Identifier Name, Expr Value, SourceSpan Span) : Stmt(Span);

public sealed record ConstDeclStmt(Identifier Name, Expr Value, SourceSpan Span) : Stmt(Span);

/// <summary>Assigns to a variable, or to one element of the list it holds when <paramref name="Index"/> is present.</summary>
public sealed record AssignStmt(Identifier Target, Expr? Index, Expr Value, SourceSpan Span) : Stmt(Span);

public sealed record PrintStmt(Expr Value, SourceSpan Span) : Stmt(Span);

/// <summary>An <c>if</c> chain: one branch for the <c>if</c> and each <c>else if</c>, in order.</summary>
/// <param name="Else">The fallback body, or null when there is none (an empty one is still present).</param>
public sealed record IfStmt(IReadOnlyList<IfBranch> Branches, IReadOnlyList<Stmt>? Else, SourceSpan Span) : Stmt(Span);

public sealed record IfBranch(Expr Condition, IReadOnlyList<Stmt> Body);

public sealed record WhileStmt(Expr Condition, IReadOnlyList<Stmt> Body, SourceSpan Span) : Stmt(Span);

public sealed record ForEachStmt(Identifier Variable, Expr Source, IReadOnlyList<Stmt> Body, SourceSpan Span) : Stmt(Span);

public sealed record BreakStmt(SourceSpan Span) : Stmt(Span);

public sealed record ContinueStmt(SourceSpan Span) : Stmt(Span);

public sealed record FunctionStmt(
    Identifier Name,
    IReadOnlyList<Identifier> Parameters,
    IReadOnlyList<Stmt> Body,
    SourceSpan Span) : Stmt(Span);

/// <param name="Value">The returned expression, or null for the form without one.</param>
public sealed record ReturnStmt(Expr? Value, SourceSpan Span) : Stmt(Span);

public sealed record TryStmt(
    IReadOnlyList<Stmt> Body,
    Identifier ErrorName,
    IReadOnlyList<Stmt> CatchBody,
    SourceSpan Span) : Stmt(Span);

public sealed record ThrowStmt(Expr Value, SourceSpan Span) : Stmt(Span);

public sealed record AssertStmt(Expr Condition, SourceSpan Span) : Stmt(Span);

/// <summary>Appends a value to the list held by a variable.</summary>
public sealed record AppendStmt(Expr Value, Identifier Target, SourceSpan Span) : Stmt(Span);

/// <summary>A call standing alone as a statement.</summary>
public sealed record CallStmt(CallExpr Call, SourceSpan Span) : Stmt(Span);
