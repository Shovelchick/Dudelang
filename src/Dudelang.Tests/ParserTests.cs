using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using Dudelang.Core.Parsing;

namespace Dudelang.Tests;

/// <summary>
/// Trees are compared as <see cref="AstPrinter"/> text, never as records. Expected messages are typed out
/// from plan §3, not read from <see cref="Messages"/>.
/// </summary>
public class ParserTests
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string If = "AM I WRONG THAT ";
    private const string ElseIf = "HAS IT EVER OCCURRED TO YOU MAN THAT ";
    private const string Else = "ALL RIGHT, PLAN B";
    private const string While = "KEEP ROLLING WHILE ";
    private const string ForEach = "FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER ";
    private const string Function = "THIS IS WHAT HAPPENS WHEN YOU ";
    private const string Try = "NOTHING IS FUCKED HERE";
    private const string Catch = "THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS ";
    private const string End = "SHUT THE FUCK UP DONNY";
    private const string Start = "THIS STORY I'M ABOUT TO UNFOLD";
    private const string Finish = "WELP, THAT ABOUT DOES HER";
    private const string Assign = "NEW SHIT HAS COME TO LIGHT FOR ";

    private static string Theme(string detail) => $"Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})";

    private static string Lines(params string[] lines) => string.Join('\n', lines);

    private static string Repeat(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

    /// <summary>The tree of source that must parse cleanly.</summary>
    private static string Ast(string source)
    {
        var result = Parser.Parse(source);

        Assert.Empty(result.Errors);
        Assert.False(result.IsIncomplete);
        Assert.True(result.Succeeded);
        return AstPrinter.Print(result.Program);
    }

    /// <summary>The tree of one expression, without the print statement used to hold it.</summary>
    private static string ExpressionAst(string expression)
    {
        const string before = "(program\n  (print ";
        const string after = "))";
        var ast = Ast(Print + expression);

        Assert.StartsWith(before, ast, StringComparison.Ordinal);
        Assert.EndsWith(after, ast, StringComparison.Ordinal);
        return ast[before.Length..^after.Length];
    }

    private static ParseResult AssertErrors(string source, params (string Message, int Line, int Column, int Length)[] expected)
    {
        var result = Parser.Parse(source);

        Assert.Equal(
            expected.Select(error => (error.Message, (SourceSpan?)new SourceSpan(error.Line, error.Column, error.Length))),
            result.Errors.Select(error => (error.Message, error.Span)));
        Assert.False(result.Succeeded);
        Assert.Null(result.Program);
        return result;
    }

    /// <summary>Checks for exactly one general syntax error that more input can't fix.</summary>
    private static void AssertError(string source, string detail, int line, int column, int length) =>
        Assert.False(AssertErrors(source, (Theme(detail), line, column, length)).IsIncomplete);

    // ---------------------------------------------------------------- expressions

    [Theory]
    [InlineData("NOT n IS 0", "(! (== n 0))")]
    [InlineData("NOT NOT x", "(! (! x))")]
    [InlineData("a < b IS FAR OUT", "(== (< a b) #true)")]
    [InlineData("a IS b < c", "(== a (< b c))")]
    [InlineData("a OR MAYBE b AND ALSO DUDE c", "(|| a (&& b c))")]
    [InlineData("- 2 TIMES 3", "(* (- 2) 3)")]
    [InlineData("a MINUS MINUS b", "(- a (- b))")]
    [InlineData("1 MINUS 2 MINUS 3", "(- (- 1 2) 3)")]
    [InlineData("f(1)(2)[0]", "(index (call (call f 1) 2) 0)")]
    [InlineData("IT'S YOUR ROLL f(1)[0]", "(index (call f 1) 0)")]
    [InlineData("[1, 2][0]", "(index (list 1 2) 0)")]
    [InlineData("f(1, 2,)", "(call f 1 2)")]
    [InlineData("x IS NOT FAR OUT", "(!= x #true)")]
    public void AcceptedExamples_GroupAsThePlanSays(string source, string expected)
    {
        Assert.Equal(expected, ExpressionAst(source));
    }

    [Theory]
    [InlineData("42", "42")]
    [InlineData("3.14", "3.14")]
    [InlineData("\"say \\\"hi\\\"\\n\"", "\"say \\\"hi\\\"\\n\"")]
    [InlineData("FAR OUT", "#true")]
    [InlineData("BUMMER", "#false")]
    [InlineData("NOSSING", "#null")]
    [InlineData("true", "true")]
    [InlineData("WHERE'S THE FUCKING MONEY LEBOWSKI", "(read-line)")]
    [InlineData("[]", "(list)")]
    [InlineData("[1, [2], \"a\",]", "(list 1 (list 2) \"a\")")]
    [InlineData("OUR MOST MODESTLY PRICED RECEPTACLE [1, 2]", "(list 1 2)")]
    [InlineData("OUR MOST MODESTLY PRICED RECEPTACLE []", "(list)")]
    [InlineData("[\n1,\n2\n]", "(list 1 2)")]
    [InlineData("((x))", "x")]
    [InlineData("f()", "(call f)")]
    [InlineData("fns[0](3)", "(call (index fns 0) 3)")]
    [InlineData("IT'S YOUR ROLL f()", "(call f)")]
    [InlineData("IT'S YOUR ROLL (fns[0])(3)(4)", "(call (call (index fns 0) 3) 4)")]
    public void PrimaryAndPostfix(string source, string expected)
    {
        Assert.Equal(expected, ExpressionAst(source));
    }

    [Theory]
    [InlineData("a OR MAYBE b", "(|| a b)")]
    [InlineData("a || b", "(|| a b)")]
    [InlineData("a AND ALSO DUDE b", "(&& a b)")]
    [InlineData("a && b", "(&& a b)")]
    [InlineData("NOT a", "(! a)")]
    [InlineData("!a", "(! a)")]
    [InlineData("a IS b", "(== a b)")]
    [InlineData("a == b", "(== a b)")]
    [InlineData("a IS NOT b", "(!= a b)")]
    [InlineData("a != b", "(!= a b)")]
    [InlineData("a DRAWS MORE WATER THAN b", "(> a b)")]
    [InlineData("a > b", "(> a b)")]
    [InlineData("a DRAWS LESS WATER THAN b", "(< a b)")]
    [InlineData("a < b", "(< a b)")]
    [InlineData("a AT LEAST DRAWS AS MUCH WATER AS b", "(>= a b)")]
    [InlineData("a >= b", "(>= a b)")]
    [InlineData("a AT MOST DRAWS AS MUCH WATER AS b", "(<= a b)")]
    [InlineData("a <= b", "(<= a b)")]
    [InlineData("a PLUS b", "(+ a b)")]
    [InlineData("a + b", "(+ a b)")]
    [InlineData("a MINUS b", "(- a b)")]
    [InlineData("a - b", "(- a b)")]
    [InlineData("a TIMES b", "(* a b)")]
    [InlineData("a * b", "(* a b)")]
    [InlineData("a DIVIDED BY b", "(/ a b)")]
    [InlineData("a / b", "(/ a b)")]
    [InlineData("a MODULO b", "(% a b)")]
    [InlineData("a % b", "(% a b)")]
    [InlineData("MINUS a", "(- a)")]
    [InlineData("-a", "(- a)")]
    public void EveryOperator_InBothSpellings(string source, string expected)
    {
        Assert.Equal(expected, ExpressionAst(source));
    }

    // Each pair of neighboring levels, with the tighter operator on either side of the looser one.
    [Theory]
    [InlineData("a || b && c || d", "(|| (|| a (&& b c)) d)")]
    [InlineData("a && b || c && d", "(|| (&& a b) (&& c d))")]
    [InlineData("!a && !b", "(&& (! a) (! b))")]
    [InlineData("!a == b", "(! (== a b))")]
    [InlineData("a == b > c", "(== a (> b c))")]
    [InlineData("a > b == c > d", "(== (> a b) (> c d))")]
    [InlineData("a + b < c - d", "(< (+ a b) (- c d))")]
    [InlineData("a + b * c - d", "(- (+ a (* b c)) d)")]
    [InlineData("a * -b", "(* a (- b))")]
    [InlineData("-a * b", "(* (- a) b)")]
    [InlineData("- - a", "(- (- a))")]
    [InlineData("-f(1)[0]", "(- (index (call f 1) 0))")]
    [InlineData("-(a + b)", "(- (+ a b))")]
    [InlineData("a && b && c", "(&& (&& a b) c)")]
    [InlineData("a / b % c * d", "(* (% (/ a b) c) d)")]
    [InlineData("(a || b) && c", "(&& (|| a b) c)")]
    [InlineData("a - (b - c)", "(- a (- b c))")]
    [InlineData("(a IS b) IS c", "(== (== a b) c)")]
    [InlineData("(a < b) < c", "(< (< a b) c)")]
    [InlineData("a IS (NOT b)", "(== a (! b))")]
    [InlineData("a AND ALSO DUDE NOT b IS c", "(&& a (! (== b c)))")]
    public void Precedence(string source, string expected)
    {
        Assert.Equal(expected, ExpressionAst(source));
    }

    // ----------------------------------------------------------------- statements

    [Theory]
    [InlineData("MARK x AS 1", "(var x 1)")]
    [InlineData("DRAWING A LINE IN THE SAND FOR x AS 1", "(const x 1)")]
    [InlineData(Assign + "x IT'S 2", "(assign x 2)")]
    [InlineData(Assign + "x[i PLUS 1] IT'S 2", "(assign-index x (+ i 1) 2)")]
    [InlineData(Print + "x", "(print x)")]
    [InlineData("YOU'RE ENTERING A WORLD OF PAIN \"ow\"", "(throw \"ow\")")]
    [InlineData("THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES x IS 1", "(assert (== x 1))")]
    [InlineData("SLIP 1 PLUS 2 UNDER MY xs", "(append (+ 1 2) xs)")]
    [InlineData("f(1)", "(call f 1)")]
    [InlineData("IT'S YOUR ROLL f(1)", "(call f 1)")]
    [InlineData("f(1)[0](2)", "(call (index (call f 1) 0) 2)")]
    [InlineData("(f(1))", "(call f 1)")]
    public void SimpleStatements(string source, string expected)
    {
        Assert.Equal($"(program\n  {expected})", Ast(source));
    }

    [Theory]
    [InlineData("x", "f(1)", "(assign x (call f 1))")]
    [InlineData("x", "f(1) PLUS 2", "(assign x (+ (call f 1) 2))")]
    [InlineData("x", "f(1)[0]", "(assign x (index (call f 1) 0))")]
    [InlineData("x[0]", "f(1) PLUS 2", "(assign-index x 0 (+ (call f 1) 2))")]
    [InlineData("x", "(f)(1) IS 2 OR MAYBE y", "(assign x (|| (== (call f 1) 2) y))")]
    public void ItsYourRoll_AfterATarget_MeansTheSameAsWritingItsTwice(string target, string rest, string expected)
    {
        Assert.Equal($"(program\n  {expected})", Ast($"{Assign}{target} IT'S YOUR ROLL {rest}"));
        Assert.Equal($"(program\n  {expected})", Ast($"{Assign}{target} IT'S IT'S YOUR ROLL {rest}"));
    }

    [Fact]
    public void ItsYourRoll_AfterATarget_StillNeedsACall()
    {
        AssertError(Assign + "x IT'S YOUR ROLL 1", "Expected a name or '(', but found '1'", 1, 49, 1);
        AssertError(Assign + "x IT'S YOUR ROLL f", "Expected '(', but found the end of the input", 1, 50, 0);
    }

    [Fact]
    public void If_WithEveryBranch()
    {
        Assert.Equal(
            """
            (program
              (if
                (when a
                  (print 1)
                  (print 2))
                (when (== b 1))
                (when c
                  (print 3))
                (else
                  (print 4)))
              (print 5))
            """.ReplaceLineEndings("\n"),
            Ast(Lines(
                If + "a", Print + "1", Print + "2",
                ElseIf + "b IS 1",
                ElseIf + "c", Print + "3",
                Else, Print + "4",
                End,
                Print + "5")));
    }

    [Fact]
    public void If_AnEmptyElseIsKept()
    {
        Assert.Equal("(program\n  (if\n    (when a)))", Ast(Lines(If + "a", End)));
        Assert.Equal("(program\n  (if\n    (when a)\n    (else)))", Ast(Lines(If + "a", Else, End)));
    }

    [Fact]
    public void Loops()
    {
        Assert.Equal(
            """
            (program
              (while (< n 3)
                (for-each c "abc"
                  (continue))
                (break))
              (while #true))
            """.ReplaceLineEndings("\n"),
            Ast(Lines(
                While + "n < 3",
                ForEach + "c IN \"abc\"", "NEXT FRAME", End,
                "OVER THE LINE",
                End,
                While + "FAR OUT", End)));
    }

    [Fact]
    public void Functions()
    {
        Assert.Equal(
            """
            (program
              (function f ())
              (function g (a b)
                (return (+ a b)))
              (function h (a A)
                (function inner (x)
                  (return))
                (return inner)))
            """.ReplaceLineEndings("\n"),
            Ast(Lines(
                Function + "f()", End,
                Function + "g(a,", "  b,", ")", "THROWING ROCKS TONIGHT a PLUS b", End,
                Function + "h(a, A)",
                Function + "inner(x)", "FUCK IT, LET'S GO BOWLING", End,
                "THROWING ROCKS TONIGHT inner",
                End)));
    }

    [Fact]
    public void TryCatch()
    {
        Assert.Equal(
            """
            (program
              (try
                (do
                  (throw "x"))
                (catch err
                  (print err)))
              (try
                (do)
                (catch e)))
            """.ReplaceLineEndings("\n"),
            Ast(Lines(
                Try, "YOU'RE ENTERING A WORLD OF PAIN \"x\"", Catch + "err", Print + "err", End,
                Try, Catch + "e", End)));
    }

    [Fact]
    public void Blocks_NestInAnyCombination()
    {
        Assert.Equal(
            """
            (program
              (function f (xs)
                (for-each x xs
                  (if
                    (when x
                      (try
                        (do
                          (while x
                            (break))
                          (continue))
                        (catch e
                          (return e))))
                    (else
                      (break))))))
            """.ReplaceLineEndings("\n"),
            Ast(Lines(
                Function + "f(xs)",
                ForEach + "x IN xs",
                If + "x",
                Try,
                While + "x", "OVER THE LINE", End,
                "NEXT FRAME",
                Catch + "e", "THROWING ROCKS TONIGHT e", End,
                Else, "OVER THE LINE", End,
                End,
                End)));
    }

    [Fact]
    public void PlanFormatExample_PrintsAsDocumented()
    {
        Assert.Equal(
            """
            (program
              (function f (a b)
                (if
                  (when (== a 0)
                    (return b))
                  (else
                    (return (call f (- a 1) b)))))
              (assign-index x 0 (call f 1 2)))
            """.ReplaceLineEndings("\n"),
            Ast(Lines(
                Function + "f(a, b)",
                If + "a IS 0", "THROWING ROCKS TONIGHT b",
                Else, "THROWING ROCKS TONIGHT f(a MINUS 1, b)", End,
                End,
                Assign + "x[0] IT'S YOUR ROLL f(1, 2)")));
    }

    [Fact]
    public void ReferenceSampleProgram_Parses()
    {
        const string source = """
            THIS STORY I'M ABOUT TO UNFOLD

            REM A function to run FizzBuzz Lebowski-style
            THIS IS WHAT HAPPENS WHEN YOU fizzbuzz(limit)
                MARK n AS 1

                KEEP ROLLING WHILE n AT MOST DRAWS AS MUCH WATER AS limit
                    AM I WRONG THAT (n MODULO 15) IS 0
                        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "THE DUDE ABIDES"
                    HAS IT EVER OCCURRED TO YOU MAN THAT (n MODULO 3) IS 0
                        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "DUDE"
                    HAS IT EVER OCCURRED TO YOU MAN THAT (n MODULO 5) IS 0
                        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "ABIDES"
                    ALL RIGHT, PLAN B
                        I'LL TELL YOU WHAT I'M BLATHERING ABOUT n
                    SHUT THE FUCK UP DONNY

                    NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
                SHUT THE FUCK UP DONNY
            SHUT THE FUCK UP DONNY

            IT'S YOUR ROLL fizzbuzz(15)

            WELP, THAT ABOUT DOES HER
            """;

        Assert.Equal(
            """
            (program
              (function fizzbuzz (limit)
                (var n 1)
                (while (<= n limit)
                  (if
                    (when (== (% n 15) 0)
                      (print "THE DUDE ABIDES"))
                    (when (== (% n 3) 0)
                      (print "DUDE"))
                    (when (== (% n 5) 0)
                      (print "ABIDES"))
                    (else
                      (print n)))
                  (assign n (+ n 1))))
              (call fizzbuzz 15))
            """.ReplaceLineEndings("\n"),
            Ast(source));
    }

    [Fact]
    public void Redeclaration_IsNotASyntaxError()
    {
        const string declaration = "MARK x AS 1";

        Assert.Equal("(program\n  (var x 1)\n  (var x 1))", Ast(Lines(declaration, declaration)));
    }

    // Every line that can start a statement, a branch, a terminator or a bookend takes the prefix.
    [Fact]
    public void StatementPrefix_ChangesNothing_OnAnyLine()
    {
        string[] lines =
        [
            Start,
            "MARK x AS 1",
            If + "x",
            "f()",
            "HAS IT EVER OCCURRED TO YOU MAN THAT x",
            "x(1)",
            "ALL RIGHT, PLAN B",
            "SLIP 1 UNDER MY x",
            End,
            Try,
            "YOU'RE ENTERING A WORLD OF PAIN x",
            Catch + "e",
            "(f)()",
            End,
            Finish,
        ];

        Assert.Equal(Ast(string.Join('\n', lines)), Ast(string.Join('\n', lines.Select(line => "DUDE, " + line))));
    }

    // ------------------------------------------------------------------ bookends

    [Theory]
    [InlineData("")]
    [InlineData("\n\nREM nothing here\n")]
    [InlineData(Start)]
    [InlineData(Finish)]
    [InlineData(Start + "\n" + Finish)]
    [InlineData("\nREM note\nREM more\n" + Start + "\n\n" + Finish + "\n\nREM note\n")]
    public void Bookends_AreOptionalAndLeaveNoNode(string source)
    {
        Assert.Equal("(program)", Ast(source));
    }

    [Fact]
    public void Bookends_AroundAProgram()
    {
        Assert.Equal("(program\n  (call f))", Ast(Lines(Start, "f()", Finish)));
        Assert.Equal("(program\n  (call f))", Ast(Lines(Start, "f()")));
        Assert.Equal("(program\n  (call f))", Ast(Lines("f()", Finish, "")));
    }

    [Fact]
    public void Bookends_OutOfPlace()
    {
        const string first = "'THIS STORY I'M ABOUT TO UNFOLD' must be the first statement";
        const string last = "'WELP, THAT ABOUT DOES HER' must be the last statement";

        AssertError(Lines("f()", Start), first, 2, 1, 30);
        AssertError(Lines(Start, Start), first, 2, 1, 30);
        AssertError(Lines(If + "x", Start, End), first, 2, 1, 30);
        AssertError(Lines(Finish, "f()"), last, 1, 1, 25);
        AssertError(Lines(Finish, Finish), last, 1, 1, 25);
        AssertError(Lines(If + "x", Finish, End), last, 2, 1, 25);
        AssertError(Finish + " f()", last, 1, 1, 25);
        AssertError(Start + " f()", "Expected the end of the line, but found 'f'", 1, 32, 1);
    }

    // ------------------------------------------------------------- rejected source

    [Fact]
    public void RejectedExamples()
    {
        AssertError(Print + "a IS b IS c", "Comparisons can't be chained", 1, 48, 2);
        AssertError(Print + "a < b < c", "Comparisons can't be chained", 1, 47, 1);
        AssertError("x PLUS 1", "Only a call can stand alone as a statement", 1, 1, 1);
        AssertError("f(1)[0]", "Only a call can stand alone as a statement", 1, 1, 1);
        AssertError("f(,)", "Expected a value, but found ','", 1, 3, 1);
        AssertError(Lines("AM I WRONG THAT", End), "Expected a value, but found the end of the line", 1, 16, 1);
        AssertError("f([1, 2)", "Expected ']' to close the '[' opened at line 1, but found ')'", 1, 8, 1);
        AssertError(Assign + "x[0][1] IT'S 2", "Expected 'IT'S', but found '['", 1, 36, 1);
        AssertError(Lines(Function + "f(a, a)", End), "Duplicate parameter 'a'", 1, 36, 1);
        AssertError(
            Lines(If + "x", "ALL RIGHT,, PLAN B", End), "Expected a statement, but found 'ALL'", 2, 1, 3);
    }

    [Theory]
    [InlineData("a == b != c", 8, 2)]
    [InlineData("a IS b < c IS d", 12, 2)]
    [InlineData("a IS b < c < d", 12, 1)]
    [InlineData("a > b <= c", 7, 2)]
    public void Comparisons_DoNotChain(string expression, int column, int length)
    {
        AssertError(Print + expression, "Comparisons can't be chained", 1, Print.Length + column, length);
    }

    [Theory]
    [InlineData("x")]
    [InlineData("42")]
    [InlineData("[f()]")]
    [InlineData("NOT f()")]
    [InlineData("-f()")]
    [InlineData("f() PLUS 1")]
    [InlineData("WHERE'S THE FUCKING MONEY LEBOWSKI")]
    public void OnlyACallCanStandAlone(string source)
    {
        var error = Assert.Single(Parser.Parse(source).Errors);

        Assert.Equal(Theme("Only a call can stand alone as a statement"), error.Message);
        Assert.Equal((1, 1), (error.Span?.Line, error.Span?.Column));
    }

    [Fact]
    public void UnexpectedTokens_SayWhatWasExpectedAndFound()
    {
        AssertError("PLUS 1", "Expected a statement, but found 'PLUS'", 1, 1, 4);
        AssertError("print x", "Expected a statement, but found 'print'", 1, 1, 5);
        AssertError("f() 2", "Expected the end of the line, but found '2'", 1, 5, 1);
        AssertError(Print.TrimEnd(), "Expected a value, but found the end of the input", 1, 40, 0);
        AssertError(Print + "1 +", "Expected a value, but found the end of the input", 1, 44, 0);
        AssertError(Print + "a IS NOT NOT b", "Expected a value, but found 'NOT'", 1, 50, 3);
        AssertError(Print + "(1 2)", "Expected ')', but found '2'", 1, 44, 1);
        AssertError(Print + "x[1, 2]", "Expected ']', but found ','", 1, 44, 1);
        AssertError(Print + "x[]", "Expected a value, but found ']'", 1, 43, 1);
        AssertError(Print + "()", "Expected a value, but found ')'", 1, 42, 1);
        AssertError("f(1 \"two\")", "Expected ',' or ')', but found '\"two\"'", 1, 5, 5);
        AssertError("f([1 2])", "Expected ',' or ']', but found '2'", 1, 6, 1);
        AssertError("f([1,,])", "Expected a value, but found ','", 1, 6, 1);
        AssertError(Print + "OUR MOST MODESTLY PRICED RECEPTACLE 1", "Expected '[', but found '1'", 1, 77, 1);
        AssertError("MARK 1", "Expected a name, but found '1'", 1, 6, 1);
        AssertError("MARK in", "Expected a name, but found 'IN'", 1, 6, 2);
        AssertError("MARK x 1", "Expected 'AS', but found '1'", 1, 8, 1);
        AssertError("DRAWING A LINE IN THE SAND FOR x 1", "Expected 'AS', but found '1'", 1, 34, 1);
        AssertError(Assign + "x 1", "Expected 'IT'S', but found '1'", 1, 34, 1);
        AssertError("SLIP 1", "Expected 'UNDER MY', but found the end of the input", 1, 7, 0);
        AssertError("SLIP 1 UNDER MY xs[0]", "Expected the end of the line, but found '['", 1, 19, 1);
        AssertError(Lines(ForEach + "x xs", End), "Expected 'IN', but found 'xs'", 1, 44, 2);
        AssertError(Lines(Function + "f", End), "Expected '(', but found the end of the line", 1, 32, 1);
        AssertError(Lines(Function + "f(1)", End), "Expected a name, but found '1'", 1, 33, 1);
        AssertError(Lines(Function + "f(a b)", End), "Expected ',' or ')', but found 'b'", 1, 35, 1);
        AssertError(Lines(Function + "f(,)", End), "Expected a name, but found ','", 1, 33, 1);
    }

    [Fact]
    public void KeywordsInErrors_AreCanonical_HoweverTheyWereTyped()
    {
        AssertError("f()  is   NOT 2 plus", "Expected a value, but found the end of the input", 1, 21, 0);
        AssertError(Print + "as", "Expected a value, but found 'AS'", 1, 41, 2);
        AssertError(Lines("f() shut the  fuck up donny"), "Expected the end of the line, but found 'SHUT THE FUCK UP DONNY'", 1, 5, 23);
        AssertErrors("over the\tline", ("You're not even bowling, Dude. 'OVER THE LINE' only works inside a loop.", 1, 1, 13));
    }

    [Fact]
    public void BreakAndContinue_NeedALoop()
    {
        const string breakMessage = "You're not even bowling, Dude. 'OVER THE LINE' only works inside a loop.";
        const string continueMessage = "You're not even bowling, Dude. 'NEXT FRAME' only works inside a loop.";

        AssertErrors("OVER THE LINE", (breakMessage, 1, 1, 13));
        AssertErrors("NEXT FRAME", (continueMessage, 1, 1, 10));
        AssertErrors(Lines(If + "x", "OVER THE LINE", End), (breakMessage, 2, 1, 13));
        AssertErrors(Lines(While + "x", End, "NEXT FRAME"), (continueMessage, 3, 1, 10));
    }

    [Fact]
    public void BreakAndContinue_InAFunctionInsideALoop_NeedTheirOwnLoop()
    {
        AssertErrors(
            Lines(While + "x", Function + "f()", "OVER THE LINE", While + "y", "NEXT FRAME", End, End, "OVER THE LINE", End),
            ("You're not even bowling, Dude. 'OVER THE LINE' only works inside a loop.", 3, 1, 13));
    }

    [Fact]
    public void Return_NeedsAFunction()
    {
        AssertErrors(
            "THROWING ROCKS TONIGHT 1",
            ("This is a very complicated case, Maude. 'THROWING ROCKS TONIGHT' only works inside a function.", 1, 1, 22));
        AssertErrors(
            Lines(Function + "f()", End, While + "x", "FUCK IT LET'S GO BOWLING", End),
            ("This is a very complicated case, Maude. 'FUCK IT, LET'S GO BOWLING' only works inside a function.", 4, 1, 24));
    }

    [Fact]
    public void StrayBlockKeywords()
    {
        const string strayElse = "Found 'ALL RIGHT, PLAN B' with no 'AM I WRONG THAT' waiting for it";
        const string strayElseIf = "Found 'HAS IT EVER OCCURRED TO YOU MAN THAT' with no 'AM I WRONG THAT' waiting for it";
        const string strayCatch =
            "Found 'THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS' with no 'NOTHING IS FUCKED HERE' waiting for it";

        AssertError(End, "Found 'SHUT THE FUCK UP DONNY' with no block to close", 1, 1, 22);
        AssertError(Lines(If + "x", End, End), "Found 'SHUT THE FUCK UP DONNY' with no block to close", 3, 1, 22);
        AssertError(Else, strayElse, 1, 1, 17);
        AssertError(Lines(If + "x", Else, Else, End), strayElse, 3, 1, 17);
        AssertError(Lines(If + "x", Else, ElseIf + "y", End), strayElseIf, 3, 1, 36);
        AssertError(Lines(While + "x", Else, End), strayElse, 2, 1, 17);
        AssertError(Catch + "e", strayCatch, 1, 1, 50);
        AssertError(Lines(Try, Catch + "a", Catch + "b", End), strayCatch, 3, 1, 50);
    }

    [Fact]
    public void Try_NeedsACatch()
    {
        AssertError(
            Lines(Try, "f()", End),
            "Expected 'THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS', but found 'SHUT THE FUCK UP DONNY'", 3, 1, 22);
        AssertError(Lines(Try, Catch.TrimEnd(), End), "Expected a name, but found the end of the line", 2, 51, 1);
    }

    // --------------------------------------------------------- unterminated blocks

    [Fact]
    public void Terminator_NeedsItsOwnLine()
    {
        AssertErrors(
            Lines(If + "x", "f() " + End),
            (Theme("Missing SHUT THE FUCK UP DONNY for the block opened at line 1"), 1, 1, 15),
            (Theme("Expected the end of the line, but found 'SHUT THE FUCK UP DONNY'"), 2, 5, 22));
    }

    [Theory]
    [InlineData(If + "x", 15)]
    [InlineData(While + "x", 18)]
    [InlineData(ForEach + "x IN xs", 40)]
    [InlineData(Function + "f()", 29)]
    [InlineData(Try, 22)]
    [InlineData(Try + "\n" + Catch + "e", 22)]
    [InlineData(If + "x\n" + ElseIf + "y\n" + Else, 15)]
    public void UnterminatedBlock_IsReportedAtItsOpener_AndIsIncomplete(string block, int openerLength)
    {
        var expected = (Theme("Missing SHUT THE FUCK UP DONNY for the block opened at line 2"), 2, 3, openerLength);

        Assert.True(AssertErrors("f()\n  " + block, expected).IsIncomplete);
        Assert.True(AssertErrors("f()\n  " + block + "\nf()\n\n", expected).IsIncomplete);
    }

    [Fact]
    public void UnterminatedBlocks_ReportOnlyTheInnermost()
    {
        var result = AssertErrors(
            Lines(Function + "f()", While + "x", If + "y", End, If + "z"),
            (Theme("Missing SHUT THE FUCK UP DONNY for the block opened at line 5"), 5, 1, 15));

        Assert.True(result.IsIncomplete);
    }

    [Fact]
    public void UnterminatedBlock_CutShortByAnOuterBranch_IsNotIncomplete()
    {
        AssertError(
            Lines(If + "x", While + "y", Else, "f()", End),
            "Missing SHUT THE FUCK UP DONNY for the block opened at line 2", 2, 1, 18);
        AssertError(
            Lines(Try, If + "x", While + "y", Catch + "e", End),
            "Missing SHUT THE FUCK UP DONNY for the block opened at line 3", 3, 1, 18);
    }

    [Fact]
    public void UnterminatedBlock_BeforeTheEndBookend_IsTheOnlyError()
    {
        AssertError(
            Lines(Start, If + "x", "f()", Finish, ""),
            "Missing SHUT THE FUCK UP DONNY for the block opened at line 2", 2, 1, 15);
        AssertError(
            Lines(Function + "f()", Try, While + "x", Finish),
            "Missing SHUT THE FUCK UP DONNY for the block opened at line 3", 3, 1, 18);
    }

    // -------------------------------------------------------------- IsIncomplete

    [Theory]
    [InlineData("f(1,")]
    [InlineData("f(")]
    [InlineData(Print + "(1 PLUS")]
    [InlineData(Print + "[1, 2")]
    [InlineData(Function + "f(a,")]
    [InlineData(If + "x\nf([")]
    public void IsIncomplete_WhenABracketIsOpen(string source)
    {
        var result = Parser.Parse(source);

        Assert.True(result.IsIncomplete);
        Assert.Equal(Assert.Single(Lexer.Tokenize(source).Errors).Message, Assert.Single(result.Errors).Message);
        Assert.Null(result.Program);
    }

    [Theory]
    [InlineData("AM I WRONG THAT")]
    [InlineData("AM I WRONG THAT\n")]
    [InlineData("AM I WRONG THAT\nf(")]
    [InlineData("f(1 2")]
    [InlineData("f(,")]
    [InlineData(Function + "f(a, a")]
    [InlineData("OVER THE LINE REM no")]
    [InlineData(If + "x\nOVER THE LINE")]
    [InlineData(If + "x\n" + Finish)]
    [InlineData(If + "x\nf() @")]
    [InlineData("[1, 2)")]
    [InlineData(Print)]
    public void IsIncomplete_IsFalse_WhenMoreInputCannotHelp(string source)
    {
        var result = Parser.Parse(source);

        Assert.NotEmpty(result.Errors);
        Assert.False(result.IsIncomplete);
        Assert.Null(result.Program);
    }

    // ------------------------------------------------------------ several errors

    [Fact]
    public void EveryBadLineIsReported_InSourceOrder()
    {
        AssertErrors(
            Lines(
                "x",
                Function + "f(a, a, a)",
                While + "1 +",
                "OVER THE LINE",
                "f() f()",
                "THROWING ROCKS TONIGHT",
                End,
                End,
                Print + "1 IS 1 IS 1",
                "f()"),
            (Theme("Only a call can stand alone as a statement"), 1, 1, 1),
            (Theme("Duplicate parameter 'a'"), 2, 36, 1),
            (Theme("Duplicate parameter 'a'"), 2, 39, 1),
            (Theme("Expected a value, but found the end of the line"), 3, 23, 1),
            (Theme("Expected the end of the line, but found 'f'"), 5, 5, 1),
            (Theme("Expected a value, but found the end of the line"), 6, 23, 1),
            (Theme("Comparisons can't be chained"), 9, 48, 2));
    }

    [Fact]
    public void LexicalErrors_AreReportedAlone()
    {
        AssertError("x @\nPLUS", "Unexpected character '@'", 1, 3, 1);
    }

    [Fact]
    public void AnUnclosedBracket_IsReportedAlongWithWhatItBroke()
    {
        AssertErrors(
            Lines("f(1", Print + "2"),
            (Theme("Missing ')' for the '(' opened at line 1"), 1, 2, 1),
            (Theme("Expected ',' or ')', but found 'I'LL TELL YOU WHAT I'M BLATHERING ABOUT'"), 2, 1, 39));
    }

    // -------------------------------------------------------------------- limits

    public static TheoryData<string, string> NestedExpressions => new()
    {
        { "(", ")" },
        { "[", "]" },
        { "f(", ")" },
        { "x[", "]" },
        { "NOT ", "" },
        { "!", "" },
        { "- ", "" },
        { "IT'S YOUR ROLL f(", ")" },
    };

    [Theory]
    [MemberData(nameof(NestedExpressions))]
    public void ParseDepth_Expressions_256PassesAnd257Fails(string open, string close)
    {
        string Nested(int depth) => Print + Repeat(open, depth) + "x" + Repeat(close, depth);

        Assert.NotEmpty(ExpressionAst(Nested(256)[Print.Length..]));

        var error = Assert.Single(Parser.Parse(Nested(257)).Errors);
        Assert.Equal(Theme("Nested deeper than 256 levels"), error.Message);

        // The last opening token of the 257.
        var lastUnit = Print.Length + (256 * open.Length);
        var offset = open.EndsWith('(') || open.EndsWith('[') ? open.Length : 1;
        Assert.Equal((1, lastUnit + offset), (error.Span?.Line, error.Span?.Column));
    }

    // The nested block sits in the last body opened, so every kind of body has to count as one level.
    [Theory]
    [InlineData(If + "x\n", 15)]
    [InlineData(If + "x\n" + ElseIf + "y\n", 15)]
    [InlineData(If + "x\n" + Else + "\n", 15)]
    [InlineData(While + "x\n", 18)]
    [InlineData(ForEach + "x IN xs\n", 40)]
    [InlineData(Function + "f()\n", 29)]
    [InlineData(Try + "\n" + Catch + "e\n", 22)]
    public void ParseDepth_Blocks_256PassesAnd257Fails(string opener, int openerLength)
    {
        string Nested(int depth) => Repeat(opener, depth) + Repeat(End + "\n", depth);

        Assert.NotEmpty(Ast(Nested(256)));
        AssertError(Nested(257), "Nested deeper than 256 levels", (256 * opener.Count(c => c == '\n')) + 1, 1, openerLength);
    }

    [Fact]
    public void ParseDepth_TryBodies_256PassesAnd257Fails()
    {
        static string Nested(int depth) => Repeat(Try + "\n", depth) + Repeat(Catch + "e\n" + End + "\n", depth);

        Assert.NotEmpty(Ast(Nested(256)));
        AssertError(Nested(257), "Nested deeper than 256 levels", 257, 1, 22);
    }

    [Fact]
    public void ParseDepth_CountsBlocksAndExpressionsTogether()
    {
        static string Nested(string body) => Repeat(While + "x\n", 255) + body + "\n" + Repeat(End + "\n", 255);

        Assert.True(Parser.Parse(Nested("f()")).Succeeded);
        AssertError(Nested("f(g())"), "Nested deeper than 256 levels", 256, 4, 1);
    }

    [Fact]
    public void ParseDepth_IsReleasedWhenNestingEnds()
    {
        var deep = Print + Repeat("(", 200) + "x" + Repeat(")", 200) + "\n";
        var broken = Print + Repeat("(", 200) + "PLUS" + Repeat(")", 200) + "\n";

        Assert.True(Parser.Parse(deep + deep).Succeeded);
        Assert.Equal([3], Parser.Parse(deep + deep + broken + deep).Errors.Select(error => error.Span?.Line));
    }

    // These trees are far deeper than the limit on their left side, so printing them must not recurse there.
    [Theory]
    [InlineData(" PLUS 1", "(+ ", " 1)")]
    [InlineData(" TIMES 1", "(* ", " 1)")]
    [InlineData(" AND ALSO DUDE 1", "(&& ", " 1)")]
    [InlineData(" OR MAYBE 1", "(|| ", " 1)")]
    [InlineData("()", "(call ", ")")]
    [InlineData("[0]", "(index ", " 0)")]
    public void ParseDepth_IgnoresLongChains(string link, string before, string after)
    {
        const int count = 20_000;

        Assert.Equal(Repeat(before, count) + "x" + Repeat(after, count), ExpressionAst("x" + Repeat(link, count)));
    }

    [Fact]
    public void ParseDepth_IgnoresLongElseIfChains()
    {
        const int count = 20_000;

        Assert.True(Parser.Parse(If + "x\n" + Repeat(ElseIf + "x\n", count) + End).Succeeded);
    }

    [Fact]
    public void Parse_WhenTheHostStackRunsLow_ReportsASyntaxError()
    {
        var result = SmallStack.RunWithAlmostNoneLeft(() => Parser.Parse(Print + "(1)"));

        Assert.Equal(Theme("Nested too deeply"), Assert.Single(result.Errors).Message);
        Assert.False(result.IsIncomplete);
        Assert.Null(result.Program);
    }

    [Fact]
    public void AstPrinter_WhenTheHostStackRunsLow_ThrowsASyntaxError()
    {
        var program = Parser.Parse(Print + "(1)").Program!;

        var exception = SmallStack.RunWithAlmostNoneLeft(
            () => Assert.Throws<DudeSyntaxException>(() => AstPrinter.Print(program)));

        Assert.Equal(Theme("Nested too deeply"), exception.Message);
    }

    // --------------------------------------------------------------------- other

    [Fact]
    public void Spans_PointAtTheOperatorOrTheFirstToken()
    {
        var program = Parser.Parse("f()\n  " + Print + "a PLUS f(1)[2]").Program!;

        var print = Assert.IsType<PrintStmt>(program.Statements[1]);
        Assert.Equal(new SourceSpan(2, 3, 39), print.Span);
        var sum = Assert.IsType<BinaryExpr>(print.Value);
        Assert.Equal(new SourceSpan(2, 45, 4), sum.Span);
        var index = Assert.IsType<IndexExpr>(sum.Right);
        Assert.Equal(new SourceSpan(2, 50, 1), index.Span);
        Assert.Equal(new SourceSpan(2, 55, 1), index.Index.Span);
    }

    // Any token soup must give either a program or errors, without throwing or hanging.
    [Fact]
    public void RandomTokens_NeverThrow()
    {
        const int seed = 20261219;
        var random = new Random(seed);
        string[] pieces =
        [
            .. PhraseTable.Keywords.Select(keyword => keyword.Phrase.Text),
            "\n", "\n", "\n", "\n", "\n", "(", ")", "[", "]", ",", "x", "f(1)", "1", "\"s\"", "REM",
        ];

        for (var i = 0; i < 20_000; i++)
        {
            var source = string.Join(' ', random.GetItems(pieces, random.Next(1, 30)));
            var result = Parser.Parse(source);

            Assert.True(result.Succeeded == (result.Errors.Count == 0), $"Seed {seed}, source:\n{source}");
            Assert.True(!result.IsIncomplete || result.Errors.Count == 1, $"Seed {seed}, source:\n{source}");
            Assert.True(result.Errors.All(error => error.Span is not null), $"Seed {seed}, source:\n{source}");
            if (result.Succeeded)
            {
                AstPrinter.Print(result.Program);
            }
        }
    }

    [Fact]
    public void NullArguments_AreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => Parser.Parse((string)null!));
        Assert.Throws<ArgumentNullException>(() => Parser.Parse((LexResult)null!));
        Assert.Throws<ArgumentNullException>(() => AstPrinter.Print(null!));
    }
}
