using System.Runtime.CompilerServices;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using Dudelang.Core.Runtime;

namespace Dudelang.Core.Parsing;

/// <summary>
/// Turns tokens into a program by recursive descent, one method per rule of the plan's §3 grammar. It never
/// throws for bad source: each bad line is reported in <see cref="ParseResult.Errors"/> and parsing carries
/// on with the next one.
/// </summary>
public sealed class Parser
{
    private readonly IReadOnlyList<Token> _tokens;

    // The lexer already reported that the input stops inside a bracket or comment, so running out of tokens
    // is not another error.
    private readonly bool _endIsReported;

    private readonly int _maxDepth;

    private readonly List<DudeError> _errors = [];

    // The blocks still waiting for their terminator, innermost last.
    private readonly List<OpenBlock> _openBlocks = [];

    private int _position;

    // Source nesting, counted as described in §3 Limits.
    private int _depth;
    private bool _isTooDeep;

    private int _loopDepth;
    private int _functionDepth;

    // Where a missing terminator was last reported, so that several open blocks give one error.
    private int _unterminatedAt = -1;

    private Parser(LexResult lexed, int maxDepth)
    {
        _tokens = lexed.Tokens;
        _endIsReported = lexed.IsIncomplete;
        _maxDepth = maxDepth;
    }

    private Token Current => _tokens[_position];

    /// <summary>Lexes and parses source.</summary>
    /// <param name="source">The whole program.</param>
    /// <param name="maxDepth">How deeply the source may nest (plan §3 Limits).</param>
    /// <returns>The program, or the errors.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/> is null.
    /// </exception>
    public static ParseResult Parse(string source, int maxDepth = DudeLimits.MaxParseDepth) =>
        Parse(Lexer.Tokenize(source), maxDepth);

    /// <summary>Parses tokens that are already lexed.</summary>
    /// <param name="lexed">The tokens of the whole program.</param>
    /// <param name="maxDepth">How deeply the source may nest (plan §3 Limits).</param>
    /// <returns>The program, or the errors.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="lexed"/> is null.
    /// </exception>
    public static ParseResult Parse(LexResult lexed, int maxDepth = DudeLimits.MaxParseDepth)
    {
        ArgumentNullException.ThrowIfNull(lexed);

        // The tokens around a lexical error are unreliable, so parsing them would mostly report noise. Input
        // that merely stops early is different: an error before that point means more input can't help.
        return lexed.Errors.Count > 0 && !lexed.IsIncomplete
            ? new ParseResult(null, lexed.Errors, isIncomplete: false)
            : new Parser(lexed, maxDepth).Run(lexed);
    }

    private ParseResult Run(LexResult lexed)
    {
        DudeProgram? program = null;
        try
        {
            program = ParseProgram();
        }
        catch (DudeSyntaxException e)
        {
            // Only nesting past the limit gets this far; ParseLine handles everything else.
            _errors.Add(e.Error);
        }
        catch (InsufficientExecutionStackException)
        {
            _errors.Add(new DudeError(Messages.NestedTooDeeply(), Current.Span));
        }

        var onlyABlockIsOpen = _errors.Count == 1 && _unterminatedAt == _tokens.Count - 1;
        var isIncomplete = lexed.IsIncomplete ? _errors.Count == 0 : onlyABlockIsOpen;

        DudeError[] errors =
        [
            .. lexed.Errors.Concat(_errors).OrderBy(error => error.Span?.Line).ThenBy(error => error.Span?.Column),
        ];
        return new ParseResult(errors.Length == 0 ? program : null, errors, isIncomplete);
    }

    // ---- Program and blocks ----

    private DudeProgram ParseProgram()
    {
        if (Current.Type == TokenType.ProgramStart)
        {
            ParseLine(() => Advance());
        }

        return new DudeProgram(ParseStatements());
    }

    /// <summary>Parses statements up to the end of the program or of the innermost block.</summary>
    private List<Stmt> ParseStatements()
    {
        var statements = new List<Stmt>();
        while (!IsAtEndOfStatements())
        {
            ParseLine(() => statements.Add(ParseStatement()));
        }

        return statements;
    }

    private bool IsAtEndOfStatements() => Current.Type switch
    {
        TokenType.EndOfInput => true,
        TokenType.BlockEnd => _openBlocks.Count > 0,

        // Also inside a block: the bookend is where it belongs, and only the terminator is missing.
        TokenType.ProgramEnd => IsLastLine(),

        // A branch that belongs to a block further out also ends this one, which is then unterminated.
        TokenType.ElseIf or TokenType.Else or TokenType.Catch => _openBlocks.Exists(block => block.Awaits(Current.Type)),
        _ => false,
    };

    private bool IsLastLine()
    {
        var next = _position + 1;
        return _tokens[_tokens[next].Type == TokenType.Newline ? next + 1 : next].Type == TokenType.EndOfInput;
    }

    /// <summary>
    /// Runs <paramref name="parse"/> for one line and checks that nothing follows it. After an error, the
    /// rest of the line is skipped. Block openers parse their own line this way, so a mistake there doesn't
    /// detach the body and the terminator.
    /// </summary>
    private void ParseLine(Action parse)
    {
        var depth = _depth;
        try
        {
            parse();
            ExpectEndOfLine();
        }
        catch (DudeSyntaxException e) when (!_isTooDeep)
        {
            if (!(_endIsReported && Current.Type == TokenType.EndOfInput))
            {
                _errors.Add(e.Error);
            }

            _depth = depth;
            while (Current.Type is not (TokenType.Newline or TokenType.EndOfInput))
            {
                _position++;
            }

            Match(TokenType.Newline);
        }
    }

    private void ExpectEndOfLine()
    {
        // A block cut short by a branch further out stops at the start of that branch's line.
        var isAtLineStart = _position > 0 && _tokens[_position - 1].Type == TokenType.Newline;

        if (!isAtLineStart && !Match(TokenType.Newline) && Current.Type != TokenType.EndOfInput)
        {
            throw Expected("the end of the line");
        }
    }

    private OpenBlock Open(Token opener, params TokenType[] branches)
    {
        var block = new OpenBlock(opener, branches);
        _openBlocks.Add(block);
        return block;
    }

    /// <param name="keyword">The phrase that starts the body, which is where nesting past the limit is reported.</param>
    private List<Stmt> ParseBody(Token keyword)
    {
        Enter(keyword);
        var body = ParseStatements();
        Leave();
        return body;
    }

    private List<Stmt> ParseLoopBody(Token keyword)
    {
        _loopDepth++;
        var body = ParseBody(keyword);
        _loopDepth--;
        return body;
    }

    private void Close(OpenBlock block)
    {
        _openBlocks.RemoveAt(_openBlocks.Count - 1);
        if (Match(TokenType.BlockEnd))
        {
            return;
        }

        var isExplained = _endIsReported && Current.Type == TokenType.EndOfInput;
        if (!isExplained && _unterminatedAt != _position)
        {
            _unterminatedAt = _position;
            Report(Messages.UnterminatedBlock(block.Opener.Span.Line), block.Opener);
        }
    }

    // ---- Statements ----

    private Stmt ParseStatement()
    {
        var token = Current;
        switch (token.Type)
        {
            case TokenType.DeclareVariable:
                return ParseVarDecl();
            case TokenType.DeclareConstant:
                return ParseConstDecl();
            case TokenType.Reassign:
                return ParseAssignment();
            case TokenType.Print:
                return new PrintStmt(ParseExpressionAfter(token), token.Span);
            case TokenType.If:
                return ParseIf();
            case TokenType.While:
                return ParseWhile();
            case TokenType.ForEach:
                return ParseForEach();
            case TokenType.DefineFunction:
                return ParseFunction();
            case TokenType.Try:
                return ParseTry();
            case TokenType.Throw:
                return new ThrowStmt(ParseExpressionAfter(token), token.Span);
            case TokenType.Assert:
                return new AssertStmt(ParseExpressionAfter(token), token.Span);
            case TokenType.Append:
                return ParseAppend();

            case TokenType.Break:
                CheckInsideLoop(Advance());
                return new BreakStmt(token.Span);
            case TokenType.Continue:
                CheckInsideLoop(Advance());
                return new ContinueStmt(token.Span);

            case TokenType.ReturnValue:
                CheckInsideFunction(token);
                return new ReturnStmt(ParseExpressionAfter(token), token.Span);
            case TokenType.ReturnVoid:
                CheckInsideFunction(Advance());
                return new ReturnStmt(null, token.Span);

            case TokenType.ProgramStart:
                throw Error(Messages.MisplacedProgramStart(), token);
            case TokenType.ProgramEnd:
                throw Error(Messages.MisplacedProgramEnd(), token);
            case TokenType.BlockEnd:
                throw Error(Messages.UnopenedBlock(), token);
            case TokenType.ElseIf or TokenType.Else:
                throw StrayBranch(token, TokenType.If);
            case TokenType.Catch:
                throw StrayBranch(token, TokenType.Try);

            case TokenType.Identifier
                or TokenType.NumberLiteral
                or TokenType.StringLiteral
                or TokenType.True
                or TokenType.False
                or TokenType.Null
                or TokenType.LeftParen
                or TokenType.LeftBracket
                or TokenType.ListPrefix
                or TokenType.ReadLine
                or TokenType.ItsYourRoll
                or TokenType.Not
                or TokenType.Minus:
                return ParseCallStatement();

            default:
                throw Expected("a statement");
        }
    }

    private VarDeclStmt ParseVarDecl()
    {
        var keyword = Advance();
        var name = ExpectName();
        Expect(TokenType.VariableValue);
        return new VarDeclStmt(name, ParseExpression(), keyword.Span);
    }

    private ConstDeclStmt ParseConstDecl()
    {
        var keyword = Advance();
        var name = ExpectName();
        Expect(TokenType.As);
        return new ConstDeclStmt(name, ParseExpression(), keyword.Span);
    }

    private AssignStmt ParseAssignment()
    {
        var keyword = Advance();
        var target = ExpectName();
        var index = Current.Type == TokenType.LeftBracket ? ParseIndex() : null;
        return new AssignStmt(target, index, ParseAssignmentValue(), keyword.Span);
    }

    // Longest match turns IT'S YOUR ROLL into one token, swallowing the separator. That token also starts a
    // call, so leaving it in place splits it: the expression reads it as its first primary.
    private Expr ParseAssignmentValue()
    {
        if (Current.Type != TokenType.ItsYourRoll)
        {
            Expect(TokenType.ItsSeparator);
        }

        return ParseExpression();
    }

    private AppendStmt ParseAppend()
    {
        var keyword = Advance();
        var value = ParseExpression();
        Expect(TokenType.AppendTarget);
        return new AppendStmt(value, ExpectName(), keyword.Span);
    }

    private IfStmt ParseIf()
    {
        var opener = Current;
        var block = Open(opener, TokenType.ElseIf, TokenType.Else);
        var branches = new List<IfBranch>();
        List<Stmt>? fallback = null;

        do
        {
            var keyword = Current;
            var condition = ParseConditionLine();
            branches.Add(new IfBranch(condition, ParseBody(keyword)));
        }
        while (Current.Type == TokenType.ElseIf);

        if (Current.Type == TokenType.Else)
        {
            block.StopWaiting();
            var keyword = Current;
            ParseLine(() => Advance());
            fallback = ParseBody(keyword);
        }

        Close(block);
        return new IfStmt(branches, fallback, opener.Span);
    }

    private WhileStmt ParseWhile()
    {
        var opener = Current;
        var block = Open(opener);
        var condition = ParseConditionLine();
        var body = ParseLoopBody(opener);
        Close(block);
        return new WhileStmt(condition, body, opener.Span);
    }

    private ForEachStmt ParseForEach()
    {
        var opener = Current;
        var block = Open(opener);

        // The placeholders only survive next to an error, and then there is no program.
        var variable = new Identifier("", opener.Span);
        Expr source = new NullExpr(opener.Span);
        ParseLine(() =>
        {
            Advance();
            variable = ExpectName();
            Expect(TokenType.In);
            source = ParseExpression();
        });

        var body = ParseLoopBody(opener);
        Close(block);
        return new ForEachStmt(variable, source, body, opener.Span);
    }

    private FunctionStmt ParseFunction()
    {
        var opener = Current;
        var block = Open(opener);

        var name = new Identifier("", opener.Span);
        List<Identifier> parameters = [];
        ParseLine(() =>
        {
            Advance();
            name = ExpectName();
            parameters = ParseParameters();
        });

        // A loop around the definition is not a loop around the code that will run.
        var outerLoopDepth = _loopDepth;
        _loopDepth = 0;
        _functionDepth++;
        var body = ParseBody(opener);
        _functionDepth--;
        _loopDepth = outerLoopDepth;

        Close(block);
        return new FunctionStmt(name, parameters, body, opener.Span);
    }

    private List<Identifier> ParseParameters()
    {
        var parameters = new List<Identifier>();
        var names = new HashSet<string>(StringComparer.Ordinal);

        Expect(TokenType.LeftParen);
        while (Current.Type != TokenType.RightParen)
        {
            var token = Current;
            var parameter = ExpectName();
            parameters.Add(parameter);
            if (!names.Add(parameter.Name))
            {
                Report(Messages.DuplicateParameter(parameter.Name), token);
            }

            if (!Match(TokenType.Comma))
            {
                break;
            }
        }

        ExpectCommaOrCloser(TokenType.RightParen);
        return parameters;
    }

    private TryStmt ParseTry()
    {
        var opener = Current;
        var block = Open(opener, TokenType.Catch);
        ParseLine(() => Advance());
        var body = ParseBody(opener);

        var errorName = new Identifier("", opener.Span);
        List<Stmt> catchBody = [];
        if (Current.Type == TokenType.Catch)
        {
            block.StopWaiting();
            var keyword = Current;
            ParseLine(() =>
            {
                Advance();
                errorName = ExpectName();
            });
            catchBody = ParseBody(keyword);
        }
        else if (Current.Type == TokenType.BlockEnd)
        {
            _errors.Add(Expected(Quoted(TokenType.Catch)).Error);
        }

        Close(block);
        return new TryStmt(body, errorName, catchBody, opener.Span);
    }

    private CallStmt ParseCallStatement()
    {
        var start = Current;

        // The grammar allows only a postfix expression here. Reading a full one gives a better message for
        // x PLUS 1 than "unexpected PLUS".
        var expression = ParseExpression();
        if (expression is CallExpr call)
        {
            return new CallStmt(call, start.Span);
        }

        // Two things in a row, as in a misspelled keyword phrase, was never meant to be an expression.
        throw Current.Type is TokenType.Newline or TokenType.EndOfInput
            ? Error(Messages.BareExpression(), start)
            : Unexpected("a statement", start);
    }

    private Expr ParseConditionLine()
    {
        var keyword = Current;
        Expr condition = new NullExpr(keyword.Span);
        ParseLine(() => condition = ParseExpressionAfter(keyword));
        return condition;
    }

    private void CheckInsideLoop(Token keyword)
    {
        if (_loopDepth == 0)
        {
            Report(Messages.BreakContinueOutsideLoop(PhraseTable.SpellingOf(keyword.Type)), keyword);
        }
    }

    private void CheckInsideFunction(Token keyword)
    {
        if (_functionDepth == 0)
        {
            Report(Messages.ReturnOutsideFunction(PhraseTable.SpellingOf(keyword.Type)), keyword);
        }
    }

    // ---- Expressions, loosest binding first ----

    /// <summary>Parses the expression that follows <paramref name="keyword"/>, the current token.</summary>
    private Expr ParseExpressionAfter(Token keyword)
    {
        Expect(keyword.Type);
        return ParseExpression();
    }

    private Expr ParseExpression() => ParseLogicalOr();

    private Expr ParseLogicalOr()
    {
        var left = ParseLogicalAnd();
        while (Current.Type == TokenType.Or)
        {
            var op = Advance();
            left = new LogicalExpr(LogicalOperator.Or, left, ParseLogicalAnd(), op.Span);
        }

        return left;
    }

    private Expr ParseLogicalAnd()
    {
        var left = ParseLogicalNot();
        while (Current.Type == TokenType.And)
        {
            var op = Advance();
            left = new LogicalExpr(LogicalOperator.And, left, ParseLogicalNot(), op.Span);
        }

        return left;
    }

    private Expr ParseLogicalNot() =>
        Current.Type == TokenType.Not ? ParsePrefix(UnaryOperator.Not, ParseLogicalNot) : ParseEquality();

    private Expr ParseEquality() => ParseUnchained(ParseComparison, EqualityOperator);

    private Expr ParseComparison() => ParseUnchained(ParseAdditive, ComparisonOperator);

    /// <summary>Parses at most one operator of a level that doesn't chain.</summary>
    private Expr ParseUnchained(Func<Expr> parseOperand, Func<TokenType, BinaryOperator?> operatorFor)
    {
        var left = parseOperand();
        if (operatorFor(Current.Type) is not { } op)
        {
            return left;
        }

        var token = Advance();
        var result = new BinaryExpr(op, left, parseOperand(), token.Span);
        return operatorFor(Current.Type) is null ? result : throw Error(Messages.ChainedComparison(), Current);
    }

    private Expr ParseAdditive() => ParseChain(ParseMultiplicative, AdditiveOperator);

    private Expr ParseMultiplicative() => ParseChain(ParseUnary, MultiplicativeOperator);

    /// <summary>Parses any number of operators of one level, grouping to the left.</summary>
    private Expr ParseChain(Func<Expr> parseOperand, Func<TokenType, BinaryOperator?> operatorFor)
    {
        var left = parseOperand();
        while (operatorFor(Current.Type) is { } op)
        {
            var token = Advance();
            left = new BinaryExpr(op, left, parseOperand(), token.Span);
        }

        return left;
    }

    private Expr ParseUnary() =>
        Current.Type == TokenType.Minus ? ParsePrefix(UnaryOperator.Negate, ParseUnary) : ParsePostfix();

    private UnaryExpr ParsePrefix(UnaryOperator op, Func<Expr> parseOperand)
    {
        var token = Advance();
        Enter(token);
        var operand = parseOperand();
        Leave();
        return new UnaryExpr(op, operand, token.Span);
    }

    private Expr ParsePostfix()
    {
        var start = Current;
        var expression = ParsePrimary();
        while (true)
        {
            switch (Current.Type)
            {
                case TokenType.LeftParen:
                    expression = new CallExpr(expression, ParseArguments(), start.Span);
                    break;
                case TokenType.LeftBracket:
                    expression = new IndexExpr(expression, ParseIndex(), start.Span);
                    break;
                default:
                    return expression;
            }
        }
    }

    private Expr ParsePrimary()
    {
        var token = Current;
        switch (token.Type)
        {
            case TokenType.NumberLiteral when token.NumberValue is { } value:
                Advance();
                return new NumberExpr(value, token.Span);
            case TokenType.StringLiteral when token.StringValue is { } value:
                Advance();
                return new StringExpr(value, token.Span);
            case TokenType.True or TokenType.False:
                Advance();
                return new BoolExpr(token.Type == TokenType.True, token.Span);
            case TokenType.Null:
                Advance();
                return new NullExpr(token.Span);
            case TokenType.Identifier:
                Advance();
                return new NameExpr(token.Text, token.Span);
            case TokenType.ReadLine:
                Advance();
                return new ReadLineExpr(token.Span);
            case TokenType.LeftParen:
                return ParseGroup();
            case TokenType.ListPrefix:
                Advance();
                return new ListExpr(ParseItems(TokenType.LeftBracket, TokenType.RightBracket), token.Span);
            case TokenType.LeftBracket:
                return new ListExpr(ParseItems(TokenType.LeftBracket, TokenType.RightBracket), token.Span);
            case TokenType.ItsYourRoll:
                return ParsePrefixedCall();
            default:
                throw Expected("a value");
        }
    }

    private CallExpr ParsePrefixedCall()
    {
        var keyword = Advance();
        Expr callee = Current.Type switch
        {
            TokenType.LeftParen => ParseGroup(),
            TokenType.Identifier => ParsePrimary(),
            _ => throw Expected("a name or '('"),
        };
        return new CallExpr(callee, ParseArguments(), keyword.Span);
    }

    private Expr ParseGroup()
    {
        Enter(Expect(TokenType.LeftParen));
        var expression = ParseExpression();
        Expect(TokenType.RightParen);
        Leave();
        return expression;
    }

    private Expr ParseIndex()
    {
        Enter(Expect(TokenType.LeftBracket));
        var index = ParseExpression();
        Expect(TokenType.RightBracket);
        Leave();
        return index;
    }

    private List<Expr> ParseArguments() => ParseItems(TokenType.LeftParen, TokenType.RightParen);

    /// <summary>Parses a bracketed, comma-separated list that may be empty and may end with a comma.</summary>
    private List<Expr> ParseItems(TokenType opener, TokenType closer)
    {
        Enter(Expect(opener));
        var items = new List<Expr>();
        while (Current.Type != closer)
        {
            items.Add(ParseExpression());
            if (!Match(TokenType.Comma))
            {
                break;
            }
        }

        ExpectCommaOrCloser(closer);
        Leave();
        return items;
    }

    private static BinaryOperator? EqualityOperator(TokenType type) => type switch
    {
        TokenType.Equal => BinaryOperator.Equal,
        TokenType.NotEqual => BinaryOperator.NotEqual,
        _ => null,
    };

    private static BinaryOperator? ComparisonOperator(TokenType type) => type switch
    {
        TokenType.Greater => BinaryOperator.Greater,
        TokenType.Less => BinaryOperator.Less,
        TokenType.GreaterOrEqual => BinaryOperator.GreaterOrEqual,
        TokenType.LessOrEqual => BinaryOperator.LessOrEqual,
        _ => null,
    };

    private static BinaryOperator? AdditiveOperator(TokenType type) => type switch
    {
        TokenType.Plus => BinaryOperator.Add,
        TokenType.Minus => BinaryOperator.Subtract,
        _ => null,
    };

    private static BinaryOperator? MultiplicativeOperator(TokenType type) => type switch
    {
        TokenType.Times => BinaryOperator.Multiply,
        TokenType.Divide => BinaryOperator.Divide,
        TokenType.Modulo => BinaryOperator.Modulo,
        _ => null,
    };

    // ---- Tokens ----

    private Token Advance() => _tokens[_position++];

    private bool Match(TokenType type)
    {
        if (Current.Type != type)
        {
            return false;
        }

        _position++;
        return true;
    }

    private Token Expect(TokenType type) => Current.Type == type ? Advance() : throw Expected(Quoted(type));

    private Identifier ExpectName()
    {
        if (Current.Type != TokenType.Identifier)
        {
            throw Expected("a name");
        }

        var token = Advance();
        return new Identifier(token.Text, token.Span);
    }

    /// <summary>Ends a comma-separated list, which stops at its closer or after an item with no comma.</summary>
    private void ExpectCommaOrCloser(TokenType closer)
    {
        if (!Match(closer))
        {
            throw Expected($"{Quoted(TokenType.Comma)} or {Quoted(closer)}");
        }
    }

    // ---- Nesting ----

    // Every path on which the parser can call itself goes through here, so this is also where the stack is
    // checked. An error leaves without Leave; ParseLine restores the depth.
    private void Enter(Token token)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        if (_depth >= _maxDepth)
        {
            // Everything past this point would be nested too deeply as well, so parsing stops here.
            _isTooDeep = true;
            throw Error(Messages.ParseDepthExceeded(_maxDepth), token);
        }

        _depth++;
    }

    private void Leave() => _depth--;

    // ---- Errors ----

    private void Report(string message, Token at) => _errors.Add(new DudeError(message, at.Span));

    private static DudeSyntaxException Error(string message, Token at) => new(message, at.Span);

    private DudeSyntaxException Expected(string expected) => Unexpected(expected, Current);

    private static DudeSyntaxException Unexpected(string expected, Token found) =>
        Error(Messages.UnexpectedToken(expected, Describe(found)), found);

    private static DudeSyntaxException StrayBranch(Token branch, TokenType opener) =>
        Error(Messages.StrayBranch(PhraseTable.SpellingOf(branch.Type), PhraseTable.SpellingOf(opener)), branch);

    private static string Quoted(TokenType type) => type switch
    {
        TokenType.LeftParen => "'('",
        TokenType.RightParen => "')'",
        TokenType.LeftBracket => "'['",
        TokenType.RightBracket => "']'",
        TokenType.Comma => "','",
        _ => $"'{PhraseTable.SpellingOf(type)}'",
    };

    // Phrases are shown in their canonical spelling; symbols, names, and literals as they were written.
    private static string Describe(Token token) => token.Type switch
    {
        TokenType.Newline => "the end of the line",
        TokenType.EndOfInput => "the end of the input",
        TokenType.Identifier => $"'{token.Text}'",
        _ when char.IsAsciiLetter(token.Text[0]) => Quoted(token.Type),
        _ => $"'{token.Text}'",
    };

    /// <summary>A block that has started but not ended, and the phrases that can still continue it.</summary>
    private sealed class OpenBlock(Token opener, TokenType[] branches)
    {
        private TokenType[] _branches = branches;

        public Token Opener { get; } = opener;

        public bool Awaits(TokenType branch) => _branches.Contains(branch);

        /// <summary>Called at the last branch the block can have.</summary>
        public void StopWaiting() => _branches = [];
    }
}
