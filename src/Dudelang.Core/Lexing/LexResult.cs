using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Lexing;

/// <summary>Everything the lexer found: the tokens, the syntax errors, and whether more input could fix them.</summary>
public sealed class LexResult
{
    internal LexResult(IReadOnlyList<Token> tokens, IReadOnlyList<DudeError> errors, bool isIncomplete)
    {
        Tokens = tokens;
        Errors = errors;
        IsIncomplete = isIncomplete;
    }

    /// <summary>The tokens in source order, always ending with <see cref="TokenType.EndOfInput"/>.</summary>
    public IReadOnlyList<Token> Tokens { get; }

    /// <summary>The syntax errors in source order.</summary>
    public IReadOnlyList<DudeError> Errors { get; }

    /// <summary>
    /// True when the only problem is that the input ended inside a block comment or open brackets.
    /// <see cref="Errors"/> then holds just that problem: a REPL should ask for another line, while a
    /// file has reached its end and should report it.
    /// </summary>
    public bool IsIncomplete { get; }
}
