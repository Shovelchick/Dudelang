namespace Dudelang.Core.Lexing;

/// <summary>
/// What a token means. A phrase and its symbol alias share one type (<c>IS</c> and <c>==</c> are both
/// <see cref="Equal"/>), so the parser never needs to know which spelling was used.
/// </summary>
public enum TokenType
{
    // Structure
    Newline,
    EndOfInput,
    LeftParen,
    RightParen,
    LeftBracket,
    RightBracket,
    Comma,

    // Names and literals
    Identifier,
    NumberLiteral,
    StringLiteral,
    True,
    False,
    Null,
    ListPrefix,

    // Program bookends
    ProgramStart,
    ProgramEnd,

    // Declarations and assignment
    DeclareVariable,
    VariableValue,
    DeclareConstant,
    As,
    Reassign,
    ItsSeparator,

    // Input and output
    Print,
    ReadLine,

    // Blocks
    If,
    ElseIf,
    Else,
    While,
    ForEach,
    In,
    Try,
    Catch,
    BlockEnd,

    // Loop control
    Break,
    Continue,

    // Functions
    DefineFunction,
    ItsYourRoll,
    ReturnValue,
    ReturnVoid,

    // Other statements
    Throw,
    Assert,
    Append,
    AppendTarget,

    // Operators
    Or,
    And,
    Not,
    Equal,
    NotEqual,
    Greater,
    Less,
    GreaterOrEqual,
    LessOrEqual,
    Plus,
    Minus,
    Times,
    Divide,
    Modulo,
}
