using System.Diagnostics.CodeAnalysis;
using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Parsing;

/// <summary>What parsing produced: a program or the syntax errors, and whether more input could fix them.</summary>
public sealed class ParseResult
{
    internal ParseResult(DudeProgram? program, IReadOnlyList<DudeError> errors, bool isIncomplete)
    {
        Program = program;
        Errors = errors;
        IsIncomplete = isIncomplete;
    }

    /// <summary>The program, or null when there is any error.</summary>
    public DudeProgram? Program { get; }

    /// <summary>The syntax errors in source order, the lexer's included.</summary>
    public IReadOnlyList<DudeError> Errors { get; }

    /// <summary>True when the source is valid and <see cref="Program"/> can run.</summary>
    [MemberNotNullWhen(true, nameof(Program))]
    public bool Succeeded => Program is not null;

    /// <summary>
    /// True when the only problem is that the input ended inside an open block, bracket, or block comment.
    /// <see cref="Errors"/> then holds just that problem: a REPL should ask for another line, while a file
    /// has reached its end and should report it.
    /// </summary>
    public bool IsIncomplete { get; }
}
