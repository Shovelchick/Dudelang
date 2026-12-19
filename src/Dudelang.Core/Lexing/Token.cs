using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Lexing;

/// <summary>One token. <see cref="Text"/> is the source exactly as written, including any quotes.</summary>
public sealed record Token(TokenType Type, string Text, SourceSpan Span)
{
    /// <summary>The parsed value of a <see cref="TokenType.NumberLiteral"/> token; otherwise null.</summary>
    public double? NumberValue { get; init; }

    /// <summary>The value of a <see cref="TokenType.StringLiteral"/> token with its escapes decoded; otherwise null.</summary>
    public string? StringValue { get; init; }
}
