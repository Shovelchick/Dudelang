using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Parsing;

/// <summary>A whole program. The optional bookends have no effect, so they are not part of it.</summary>
/// <param name="Statements">The top-level statements, in order.</param>
public sealed record DudeProgram(IReadOnlyList<Stmt> Statements);

/// <summary>A name being declared or assigned to, and where it was written.</summary>
/// <param name="Name">The name.</param>
/// <param name="Span">Where it was written.</param>
public sealed record Identifier(string Name, SourceSpan Span);

/// <summary>A statement. <see cref="Span"/> is its first token.</summary>
/// <remarks>Record equality compares collections by reference, so compare trees with <see cref="AstPrinter"/>.</remarks>
public abstract record Stmt
{
    private protected Stmt(SourceSpan span)
    {
        Span = span;
    }

    /// <summary>The first token of the statement.</summary>
    public SourceSpan Span { get; }
}

/// <summary>Declares a variable.</summary>
/// <param name="Name">The variable.</param>
/// <param name="Value">Its first value.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record VarDeclStmt(Identifier Name, Expr Value, SourceSpan Span) : Stmt(Span);

/// <summary>Declares a constant.</summary>
/// <param name="Name">The constant.</param>
/// <param name="Value">Its value.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record ConstDeclStmt(Identifier Name, Expr Value, SourceSpan Span) : Stmt(Span);

/// <summary>
/// Assigns to a variable, or to one element of the list it holds when <paramref name="Index"/> is present.
/// </summary>
/// <param name="Target">The variable.</param>
/// <param name="Index">The element position, or null to assign the variable itself.</param>
/// <param name="Value">The new value.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record AssignStmt(Identifier Target, Expr? Index, Expr Value, SourceSpan Span) : Stmt(Span);

/// <summary>Prints a value.</summary>
/// <param name="Value">What to print.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record PrintStmt(Expr Value, SourceSpan Span) : Stmt(Span);

/// <summary>An <c>if</c> chain.</summary>
/// <param name="Branches">One branch for the <c>if</c> and each <c>else if</c>, in order.</param>
/// <param name="Else">The fallback body, or null when there is none (an empty one is still present).</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record IfStmt(IReadOnlyList<IfBranch> Branches, IReadOnlyList<Stmt>? Else, SourceSpan Span) : Stmt(Span);

/// <summary>One condition of an <c>if</c> chain and what it runs.</summary>
/// <param name="Condition">The test.</param>
/// <param name="Body">The statements in the block, in order.</param>
public sealed record IfBranch(Expr Condition, IReadOnlyList<Stmt> Body);

/// <summary>Repeats a block while a condition holds.</summary>
/// <param name="Condition">The test.</param>
/// <param name="Body">The statements in the block, in order.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record WhileStmt(Expr Condition, IReadOnlyList<Stmt> Body, SourceSpan Span) : Stmt(Span);

/// <summary>Runs a block once for each element of a list or string.</summary>
/// <param name="Variable">The name each element is bound to.</param>
/// <param name="Source">What is looped over.</param>
/// <param name="Body">The statements in the block, in order.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record ForEachStmt(Identifier Variable, Expr Source, IReadOnlyList<Stmt> Body, SourceSpan Span) : Stmt(Span);

/// <summary>Leaves the innermost loop.</summary>
/// <param name="Span">The first token of the statement.</param>
public sealed record BreakStmt(SourceSpan Span) : Stmt(Span);

/// <summary>Goes on to the next pass of the innermost loop.</summary>
/// <param name="Span">The first token of the statement.</param>
public sealed record ContinueStmt(SourceSpan Span) : Stmt(Span);

/// <summary>Declares a function.</summary>
/// <param name="Name">The function.</param>
/// <param name="Parameters">The parameter names, in order.</param>
/// <param name="Body">The statements in the block, in order.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record FunctionStmt(
    Identifier Name,
    IReadOnlyList<Identifier> Parameters,
    IReadOnlyList<Stmt> Body,
    SourceSpan Span) : Stmt(Span);

/// <summary>Returns from a function.</summary>
/// <param name="Value">The returned expression, or null for the form without one.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record ReturnStmt(Expr? Value, SourceSpan Span) : Stmt(Span);

/// <summary>Runs a block and handles a runtime error from it.</summary>
/// <param name="Body">The statements in the block, in order.</param>
/// <param name="ErrorName">The name bound to the error message.</param>
/// <param name="CatchBody">The statements that handle the error.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record TryStmt(
    IReadOnlyList<Stmt> Body,
    Identifier ErrorName,
    IReadOnlyList<Stmt> CatchBody,
    SourceSpan Span) : Stmt(Span);

/// <summary>Raises a runtime error.</summary>
/// <param name="Value">What becomes the message.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record ThrowStmt(Expr Value, SourceSpan Span) : Stmt(Span);

/// <summary>Raises an error unless a condition holds.</summary>
/// <param name="Condition">The test.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record AssertStmt(Expr Condition, SourceSpan Span) : Stmt(Span);

/// <summary>Appends a value to the list held by a variable.</summary>
/// <param name="Value">What to append.</param>
/// <param name="Target">The variable.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record AppendStmt(Expr Value, Identifier Target, SourceSpan Span) : Stmt(Span);

/// <summary>A call standing alone as a statement.</summary>
/// <param name="Call">The call.</param>
/// <param name="Span">The first token of the statement.</param>
public sealed record CallStmt(CallExpr Call, SourceSpan Span) : Stmt(Span);
