using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Lexing;

/// <summary>One token.</summary>
/// <param name="Type">What the token means.</param>
/// <param name="Text">The source exactly as written, including any quotes.</param>
/// <param name="Span">Where the token is.</param>
public sealed record Token(TokenType Type, string Text, SourceSpan Span)
{
    /// <summary>The parsed value of a <see cref="TokenType.NumberLiteral"/> token; otherwise null.</summary>
    public double? NumberValue { get; init; }

    /// <summary>The value of a <see cref="TokenType.StringLiteral"/> token with its escapes decoded; otherwise null.</summary>
    public string? StringValue { get; init; }
}
