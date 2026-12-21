namespace Dudelang.Core.Lexing;

/// <summary>
/// What a token means. A phrase and its symbol alias share one type (<c>IS</c> and <c>==</c> are both
/// <see cref="Equal"/>), so the parser never needs to know which spelling was used.
/// </summary>
public enum TokenType
{
    // Structure
    /// <summary>A line break that ends a statement.</summary>
    Newline,
    /// <summary>The end of the source.</summary>
    EndOfInput,
    /// <summary><c>(</c></summary>
    LeftParen,
    /// <summary><c>)</c></summary>
    RightParen,
    /// <summary><c>[</c></summary>
    LeftBracket,
    /// <summary><c>]</c></summary>
    RightBracket,
    /// <summary><c>,</c></summary>
    Comma,

    // Names and literals
    /// <summary>A name.</summary>
    Identifier,
    /// <summary>A number.</summary>
    NumberLiteral,
    /// <summary>A quoted string.</summary>
    StringLiteral,
    /// <summary><c>FAR OUT</c></summary>
    True,
    /// <summary><c>BUMMER</c></summary>
    False,
    /// <summary><c>NOSSING</c></summary>
    Null,
    /// <summary><c>OUR MOST MODESTLY PRICED RECEPTACLE</c>, the optional prefix of a list.</summary>
    ListPrefix,

    // Program bookends
    /// <summary><c>THIS STORY I'M ABOUT TO UNFOLD</c></summary>
    ProgramStart,
    /// <summary><c>WELP, THAT ABOUT DOES HER</c></summary>
    ProgramEnd,

    // Declarations and assignment
    /// <summary><c>THIS WAS A VALUED</c></summary>
    DeclareVariable,
    /// <summary><c>IT REALLY TIED THE ROOM TOGETHER AS</c></summary>
    VariableValue,
    /// <summary><c>DRAWING A LINE IN THE SAND FOR</c></summary>
    DeclareConstant,
    /// <summary><c>AS</c></summary>
    As,
    /// <summary><c>NEW SHIT HAS COME TO LIGHT FOR</c></summary>
    Reassign,
    /// <summary><c>IT'S</c></summary>
    ItsSeparator,

    // Input and output
    /// <summary><c>I'LL TELL YOU WHAT I'M BLATHERING ABOUT</c></summary>
    Print,
    /// <summary><c>WHERE'S THE FUCKING MONEY LEBOWSKI</c></summary>
    ReadLine,

    // Blocks
    /// <summary><c>AM I WRONG THAT</c></summary>
    If,
    /// <summary><c>HAS IT EVER OCCURRED TO YOU MAN THAT</c></summary>
    ElseIf,
    /// <summary><c>ALL RIGHT, PLAN B</c></summary>
    Else,
    /// <summary><c>KEEP ROLLING WHILE</c></summary>
    While,
    /// <summary><c>FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER</c></summary>
    ForEach,
    /// <summary><c>IN</c></summary>
    In,
    /// <summary><c>NOTHING IS FUCKED HERE</c></summary>
    Try,
    /// <summary><c>THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS</c></summary>
    Catch,
    /// <summary><c>SHUT THE FUCK UP DONNY</c></summary>
    BlockEnd,

    // Loop control
    /// <summary><c>OVER THE LINE</c></summary>
    Break,
    /// <summary><c>NEXT FRAME</c></summary>
    Continue,

    // Functions
    /// <summary><c>THIS IS WHAT HAPPENS WHEN YOU</c></summary>
    DefineFunction,
    /// <summary><c>IT'S YOUR ROLL</c></summary>
    ItsYourRoll,
    /// <summary><c>THROWING ROCKS TONIGHT</c></summary>
    ReturnValue,
    /// <summary><c>FUCK IT, LET'S GO BOWLING</c></summary>
    ReturnVoid,

    // Other statements
    /// <summary><c>YOU'RE ENTERING A WORLD OF PAIN</c></summary>
    Throw,
    /// <summary><c>THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES</c></summary>
    Assert,
    /// <summary><c>SLIP</c></summary>
    Append,
    /// <summary><c>UNDER MY DOOR</c></summary>
    AppendTarget,

    // Operators
    /// <summary><c>OR MAYBE</c> or <c>||</c></summary>
    Or,
    /// <summary><c>AND ALSO DUDE</c> or <c>&amp;&amp;</c></summary>
    And,
    /// <summary><c>NOT</c> or <c>!</c></summary>
    Not,
    /// <summary><c>IS</c> or <c>==</c></summary>
    Equal,
    /// <summary><c>IS NOT</c> or <c>!=</c></summary>
    NotEqual,
    /// <summary><c>DRAWS MORE WATER THAN</c> or <c>&gt;</c></summary>
    Greater,
    /// <summary><c>DRAWS LESS WATER THAN</c> or <c>&lt;</c></summary>
    Less,
    /// <summary><c>AT LEAST DRAWS AS MUCH WATER AS</c> or <c>&gt;=</c></summary>
    GreaterOrEqual,
    /// <summary><c>AT MOST DRAWS AS MUCH WATER AS</c> or <c>&lt;=</c></summary>
    LessOrEqual,
    /// <summary><c>PLUS</c> or <c>+</c></summary>
    Plus,
    /// <summary><c>MINUS</c> or <c>-</c></summary>
    Minus,
    /// <summary><c>TIMES</c> or <c>*</c></summary>
    Times,
    /// <summary><c>DIVIDED BY</c> or <c>/</c></summary>
    Divide,
    /// <summary><c>MODULO</c> or <c>%</c></summary>
    Modulo,
}
