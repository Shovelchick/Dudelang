using System.Text;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;
using static Dudelang.Tests.TestCultures;

namespace Dudelang.Tests;

/// <summary>
/// Programs run from source and are judged by what they print. Expected output and messages are typed out
/// from plan §3, not read from <see cref="Messages"/>. Functions and built-ins have their own files.
/// </summary>
public partial class InterpreterTests
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string ReadLine = "WHERE'S THE FUCKING MONEY LEBOWSKI";
    private const string If = "AM I WRONG THAT ";
    private const string ElseIf = "HAS IT EVER OCCURRED TO YOU MAN THAT ";
    private const string Else = "ALL RIGHT, PLAN B";
    private const string While = "KEEP ROLLING WHILE ";
    private const string ForEach = "FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER ";
    private const string Break = "OVER THE LINE";
    private const string Continue = "NEXT FRAME";
    private const string Rules = "THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES ";
    private const string End = "SHUT THE FUCK UP DONNY";
    private const string Assign = "NEW SHIT HAS COME TO LIGHT FOR ";

    private const string Nesting = "Nothing is fucked?! Maximum nesting depth (128) exceeded.";

    public static TheoryData<string> Cultures => TestCultures.All;

    private static string Var(string name, string value) => $"THIS WAS A VALUED {name} IT REALLY TIED THE ROOM TOGETHER AS {value}";

    private static string Const(string name, string value) => $"DRAWING A LINE IN THE SAND FOR {name} AS {value}";

    private static string Set(string target, string value) => $"{Assign}{target} IT'S {value}";

    private static string Slip(string value, string name) => $"SLIP {value} UNDER MY DOOR {name}";

    private static string Lines(params string[] lines) => string.Join('\n', lines);

    private static string Repeat(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

    private static string NotAGolfer(string detail) => $"Obviously you're not a golfer. {detail}";

    private static string Undefined(string name) => $"Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.";

    private static string Redeclared(string name) => $"That's just, like, your opinion, man. '{name}' is already declared in this scope.";

    private static string Constant(string name) => $"Across this line you do not cross, Dude! '{name}' was drawn in the sand.";

    private static string OutOfBounds(string index) => $"Over the line, Smokey! Index {index} is out of bounds.";

    /// <summary>One interpreter with captured output, so a test can run several programs in a row.</summary>
    private sealed class Session
    {
        private readonly StringBuilder _output = new();
        private readonly Interpreter _interpreter;

        public Session(string input = "", int maxCallDepth = DudeLimits.MaxCallDepth)
        {
            _interpreter = new Interpreter(new InterpreterOptions
            {
                Output = new StringWriter(_output) { NewLine = "\n" },
                Input = new StringReader(input),
                Random = new Random(7),
                Sleep = Slept.Add,
                MaxCallDepth = maxCallDepth,
            });
        }

        public string Output => _output.ToString();

        /// <summary>Every sleep the program asked for, in milliseconds. Nothing really waits.</summary>
        public List<int> Slept { get; } = [];

        public void Run(params string[] lines)
        {
            var parsed = Parser.Parse(Lines(lines));
            Assert.Empty(parsed.Errors);
            _interpreter.Run(parsed.Program!);
        }

        public DudeRuntimeException Fails(params string[] lines) => Assert.Throws<DudeRuntimeException>(() => Run(lines));
    }

    /// <summary>Runs a program and checks every line it prints.</summary>
    private static void AssertPrints(string[] program, params string[] expected)
    {
        var session = new Session();
        session.Run(program);
        Assert.Equal(string.Concat(expected.Select(line => line + "\n")), session.Output);
    }

    private static void AssertValue(string expression, string expected) => AssertPrints([Print + expression], expected);

    /// <summary>Runs a program that must fail, and checks the message, the location, and what was printed before.</summary>
    private static void AssertFails(string[] program, string message, (int Line, int Column) at, params string[] printed)
    {
        var session = new Session();
        var error = session.Fails(program);

        Assert.Equal(message, error.Message);
        Assert.Equal(at, (error.Span!.Value.Line, error.Span.Value.Column));
        Assert.Equal(string.Concat(printed.Select(line => line + "\n")), session.Output);
    }

    /// <summary>Checks that an expression fails; the column counts from the start of the expression.</summary>
    private static void AssertExpressionFails(string expression, string message, int column) =>
        AssertFails([Print + expression], message, (1, Print.Length + column));

    // ------------------------------------------------------------ printing and input

    [Theory]
    [InlineData("42", "42")]
    [InlineData("-0.0", "0")]
    [InlineData("\"a\\tb\"", "a\tb")]
    [InlineData("FAR OUT", "FAR OUT")]
    [InlineData("BUMMER", "BUMMER")]
    [InlineData("NOSSING", "NOSSING")]
    [InlineData("[]", "[]")]
    [InlineData("OUR MOST MODESTLY PRICED RECEPTACLE [1, \"two\", [FAR OUT]]", "[1, \"two\", [FAR OUT]]")]
    public void Print_WritesTheDisplayStringAndANewline(string expression, string expected) => AssertValue(expression, expected);

    [Fact]
    public void Print_EndsLinesTheWayTheOutputDoes()
    {
        var output = new StringWriter { NewLine = "\r\n" };
        var interpreter = new Interpreter(new InterpreterOptions { Output = output, Input = TextReader.Null });

        interpreter.Run(Parser.Parse(Lines(Print + "1", Print + "2")).Program!);

        Assert.Equal("1\r\n2\r\n", output.ToString());
    }

    [Fact]
    public void ReadLine_ReturnsEachLineThenNossing()
    {
        var session = new Session("bowling\n\nlast");

        session.Run(Print + $"[{ReadLine}, {ReadLine}, {ReadLine}, {ReadLine}, {ReadLine}]");

        Assert.Equal("[\"bowling\", \"\", \"last\", NOSSING, NOSSING]\n", session.Output);
    }

    [Fact]
    public void EmptyProgram_DoesNothing() => AssertPrints([""]);

    // ------------------------------------------------------------ variables and scopes

    [Fact]
    public void Variables_CanBeDeclaredReadAndReassigned() =>
        AssertPrints([Var("x", "1"), Print + "x", Set("x", "x PLUS 1"), Print + "x"], "1", "2");

    [Fact]
    public void Names_AreCaseSensitive() =>
        AssertPrints([Var("dude", "1"), Var("Dude", "2"), Print + "[dude, Dude]"], "[1, 2]");

    [Fact]
    public void InnerDeclaration_ShadowsTheOuterOneUntilTheBlockEnds() =>
        AssertPrints(
            [Var("x", "1"), If + "FAR OUT", Var("x", "2"), Set("x", "x PLUS 1"), Print + "x", End, Print + "x"],
            "3",
            "1");

    [Fact]
    public void Reassignment_ChangesTheNearestBinding() =>
        AssertPrints(
            [
                Var("x", "1"),
                If + "FAR OUT",
                Var("x", "2"),
                If + "FAR OUT",
                Set("x", "3"),
                End,
                Print + "x",
                End,
                Print + "x",
                If + "FAR OUT",
                Set("x", "4"),
                End,
                Print + "x",
            ],
            "3",
            "1",
            "4");

    [Fact]
    public void Initializer_SeesTheOuterVariableOfTheSameName() =>
        AssertPrints([Var("x", "1"), If + "FAR OUT", Var("x", "x PLUS 1"), Print + "x", End, Print + "x"], "2", "1");

    [Theory]
    [InlineData(If + "FAR OUT", End)]
    [InlineData(If + "BUMMER\n" + ElseIf + "FAR OUT", End)]
    [InlineData(If + "BUMMER\n" + Else, End)]
    [InlineData(While + "FAR OUT", Break + "\n" + End)]
    [InlineData(ForEach + "i IN [1]", End)]
    public void Blocks_HideTheirNamesFromTheOutside(string opener, string closer)
    {
        var error = new Session().Fails(opener, Var("inner", "1"), closer, Print + "inner");

        Assert.Equal(Undefined("inner"), error.Message);
    }

    [Fact]
    public void UndefinedNames_FailAtTheName()
    {
        AssertExpressionFails("1 PLUS walter", Undefined("walter"), 8);
        AssertFails([Set("walter", "1")], Undefined("walter"), (1, Assign.Length + 1));
        AssertFails([Set("walter[0]", "1")], Undefined("walter"), (1, Assign.Length + 1));
        AssertFails([Slip("1", "walter")], Undefined("walter"), (1, 22));
        AssertFails([Var("x", "x")], Undefined("x"), (1, Var("x", "").Length + 1));
    }

    [Fact]
    public void Constants_CannotBeRebound()
    {
        AssertFails([Const("x", "1"), Set("x", "2")], Constant("x"), (2, Assign.Length + 1));
        AssertFails([Const("x", "1"), If + "FAR OUT", Set("x", "2"), End], Constant("x"), (3, Assign.Length + 1));
    }

    [Fact]
    public void Constant_HidesAnOuterVariableFromReassignment() =>
        AssertFails(
            [Var("x", "1"), If + "FAR OUT", Const("x", "2"), Set("x", "3"), End],
            Constant("x"),
            (4, Assign.Length + 1));

    [Fact]
    public void Constants_CanBeShadowedByAVariable() =>
        AssertPrints(
            [Const("x", "1"), If + "FAR OUT", Var("x", "2"), Set("x", "3"), Print + "x", End, Print + "x"],
            "3",
            "1");

    [Fact]
    public void ListInAConstant_CanStillChange() =>
        AssertPrints(
            [Const("x", "[1, 2]"), Slip("3", "x"), Set("x[0]", "\"one\""), Print + "x"],
            "[\"one\", 2, 3]");

    [Fact]
    public void Redeclaration_InTheSameScope_Fails()
    {
        foreach (var first in new[] { Var("x", "1"), Const("x", "1") })
        {
            AssertFails([first, Var("x", "2")], Redeclared("x"), (2, 19));
            AssertFails([first, Const("x", "2")], Redeclared("x"), (2, 32));
            AssertFails([If + "FAR OUT", first, Var("x", "2"), End], Redeclared("x"), (3, 19));
        }
    }

    [Fact]
    public void Redeclaration_FailsOnlyWhenItRuns()
    {
        AssertPrints([Var("x", "1"), If + "BUMMER", Var("y", "1"), Var("y", "2"), End, Print + "x"], "1");
        AssertPrints(
            [While + "FAR OUT", Var("x", "1"), Print + "x", Break, Var("x", "2"), End],
            "1");
        AssertFails([Var("x", "1"), Print + "x", Var("x", "2")], Redeclared("x"), (3, 19), "1");
    }

    [Fact]
    public void Redeclaration_LeavesTheFirstValueAlone()
    {
        var session = new Session();

        session.Run(Var("x", "1"));
        Assert.Equal(Redeclared("x"), session.Fails(Var("x", "2")).Message);
        session.Run(Print + "x");

        Assert.Equal("1\n", session.Output);
    }

    [Fact]
    public void LoopBody_MayDeclareTheSameNameEachTimeAround() =>
        AssertPrints([ForEach + "i IN [1, 2]", Var("x", "i"), Print + "x", End], "1", "2");

    [Fact]
    public void LaterRuns_ShareTheGlobalScope_AndKeepWhatHappenedBeforeAnError()
    {
        var session = new Session();

        session.Run(Var("x", "[1]"));
        session.Fails(Slip("2", "x"), Print + "x", Print + "nope");
        session.Run(Print + "x");

        Assert.Equal("[1, 2]\n[1, 2]\n", session.Output);
        Assert.Equal(Redeclared("x"), session.Fails(Var("x", "0")).Message);
    }

    // ------------------------------------------------------------ evaluation order

    // Reading input is the side effect: each value shows when it was evaluated.
    [Theory]
    [InlineData(ReadLine + " PLUS " + ReadLine + " PLUS " + ReadLine, "abc")]
    [InlineData(ReadLine + " PLUS (" + ReadLine + " PLUS " + ReadLine + ")", "abc")]
    [InlineData("[" + ReadLine + ", " + ReadLine + " PLUS " + ReadLine + "]", "[\"a\", \"bc\"]")]
    [InlineData(ReadLine + " < " + ReadLine, "FAR OUT")]
    public void Operands_RunLeftToRight(string expression, string expected)
    {
        var session = new Session("a\nb\nc");

        session.Run(Print + expression);

        Assert.Equal(expected + "\n", session.Output);
    }

    [Fact]
    public void Index_RunsAfterItsTarget_AndBeforeAnyTypeCheck()
    {
        AssertExpressionFails("first[second]", Undefined("first"), 1);
        AssertExpressionFails("5[second]", Undefined("second"), 3);
        AssertExpressionFails("\"a\" MINUS second", Undefined("second"), 11);
    }

    [Fact]
    public void IndexAssignment_RunsTheIndexThenTheValueThenTheTarget()
    {
        AssertFails([Set("x[i]", "v")], Undefined("i"), (1, Assign.Length + 3));
        AssertFails([Set("x[0]", "v")], Undefined("v"), (1, Assign.Length + 11));
        AssertFails([Set("x[0]", "1")], Undefined("x"), (1, Assign.Length + 1));
        AssertFails([Var("x", "[]"), Set("x[0]", "v")], Undefined("v"), (2, Assign.Length + 11));
    }

    [Fact]
    public void StatementsThatChangeAName_RunTheExpressionFirst()
    {
        AssertFails([Var("x", "1"), Var("x", "v")], Undefined("v"), (2, Var("x", "").Length + 1));
        AssertFails([Const("x", "1"), Const("x", "v")], Undefined("v"), (2, Const("x", "").Length + 1));
        AssertFails([Const("x", "1"), Set("x", "v")], Undefined("v"), (2, Set("x", "").Length + 1));
        AssertFails([Slip("v", "x")], Undefined("v"), (1, 6));
    }

    // ------------------------------------------------------------ logic and equality

    [Theory]
    [InlineData("42 AND ALSO DUDE \"Hello\"", "FAR OUT")]
    [InlineData("0 OR MAYBE \"\"", "BUMMER")]
    [InlineData("0 || 7", "FAR OUT")]
    [InlineData("1 && []", "BUMMER")]
    [InlineData("BUMMER && BUMMER || FAR OUT", "FAR OUT")]
    [InlineData("FAR OUT || FAR OUT && BUMMER", "FAR OUT")]
    [InlineData("NOT 0", "FAR OUT")]
    [InlineData("!\"x\"", "BUMMER")]
    [InlineData("NOT NOT 5", "FAR OUT")]
    [InlineData("NOT 1 IS 2", "FAR OUT")]
    public void LogicalOperators_ReturnABoolean(string expression, string expected) => AssertValue(expression, expected);

    [Theory]
    [InlineData("FAR OUT OR MAYBE nope", "FAR OUT")]
    [InlineData("1 || nope || nope", "FAR OUT")]
    [InlineData("BUMMER AND ALSO DUDE nope", "BUMMER")]
    [InlineData("0 && nope && nope", "BUMMER")]
    [InlineData("0 && nope || 1", "FAR OUT")]
    public void LogicalOperators_SkipTheRightSideWhenTheLeftDecides(string expression, string expected) =>
        AssertValue(expression, expected);

    [Theory]
    [InlineData("BUMMER OR MAYBE nope")]
    [InlineData("FAR OUT AND ALSO DUDE nope")]
    public void LogicalOperators_RunTheRightSideWhenItDecides(string expression) =>
        Assert.Equal(Undefined("nope"), new Session().Fails(Print + expression).Message);

    [Theory]
    [InlineData("1 IS 1.0", "FAR OUT")]
    [InlineData("1 IS \"1\"", "BUMMER")]
    [InlineData("1 IS NOT \"1\"", "FAR OUT")]
    [InlineData("NOSSING == NOSSING", "FAR OUT")]
    [InlineData("[1, [2]] IS [1, [2]]", "FAR OUT")]
    [InlineData("[1] != [1]", "BUMMER")]
    [InlineData("1 < 2 IS FAR OUT", "FAR OUT")]
    public void Equality_FollowsTheLanguageRules(string expression, string expected) => AssertValue(expression, expected);

    [Theory]
    [InlineData("2 DRAWS MORE WATER THAN 1", "FAR OUT")]
    [InlineData("2 > 2", "BUMMER")]
    [InlineData("1 DRAWS LESS WATER THAN 2", "FAR OUT")]
    [InlineData("2 < 2", "BUMMER")]
    [InlineData("2 AT LEAST DRAWS AS MUCH WATER AS 2", "FAR OUT")]
    [InlineData("1 >= 2", "BUMMER")]
    [InlineData("2 AT MOST DRAWS AS MUCH WATER AS 2", "FAR OUT")]
    [InlineData("2 <= 1", "BUMMER")]
    [InlineData("\"a\" < \"b\"", "FAR OUT")]
    [InlineData("\"a\" > \"B\"", "FAR OUT")]
    [InlineData("\"10\" < \"9\"", "FAR OUT")]
    [InlineData("\"a\" >= \"a\"", "FAR OUT")]
    [InlineData("\"b\" <= \"a\"", "BUMMER")]
    public void Comparison_OrdersNumbersAndStrings(string expression, string expected) => AssertValue(expression, expected);

    [Theory]
    [MemberData(nameof(Cultures))]
    public void StringComparison_IgnoresTheCurrentCulture(string culture) =>
        InCulture(culture, () => AssertValue("[\"I\" < \"i\", \"Z\" < \"a\", \"z\" < \"ä\", 1.5 PLUS \"\"]", "[FAR OUT, FAR OUT, FAR OUT, \"1.5\"]"));

    [Fact]
    public void NaN_ComparesFalseToEverything()
    {
        // Infinity minus Infinity is NaN; numbers this large need no exponent syntax.
        var huge = "1" + new string('0', 300);

        AssertPrints(
            [
                Var("inf", $"{huge} TIMES {huge}"),
                Var("nan", "inf MINUS inf"),
                Print + "[inf, -inf, nan]",
                Print + "[nan IS nan, nan < 1, nan > 1, nan <= nan, nan >= nan]",
            ],
            "[Infinity, -Infinity, NaN]",
            "[BUMMER, BUMMER, BUMMER, BUMMER, BUMMER]");
    }

    // ------------------------------------------------------------ arithmetic

    [Theory]
    [InlineData("1 PLUS 2 TIMES 3", "7")]
    [InlineData("10 MINUS 2 MINUS 3", "5")]
    [InlineData("7 DIVIDED BY 2", "3.5")]
    [InlineData("7 MODULO 3", "1")]
    [InlineData("-7 % 3", "-1")]
    [InlineData("7 % -3", "1")]
    [InlineData("5.5 % 2", "1.5")]
    [InlineData("- 2 TIMES 3", "-6")]
    [InlineData("1 MINUS MINUS 1", "2")]
    [InlineData("0.1 + 0.2", "0.30000000000000004")]
    public void Arithmetic_Calculates(string expression, string expected) => AssertValue(expression, expected);

    [Theory]
    [InlineData("\"a\" PLUS 1", "a1")]
    [InlineData("1 PLUS \"a\"", "1a")]
    [InlineData("1 PLUS 2 PLUS \"a\"", "3a")]
    [InlineData("\"a\" PLUS 1 PLUS 2", "a12")]
    [InlineData("\"\" PLUS NOSSING PLUS FAR OUT", "NOSSINGFAR OUT")]
    [InlineData("\"x: \" PLUS [1, \"two\"]", "x: [1, \"two\"]")]
    public void Plus_JoinsDisplayStringsWhenEitherSideIsAString(string expression, string expected) =>
        AssertValue(expression, expected);

    [Theory]
    [InlineData("1 DIVIDED BY 0", 3)]
    [InlineData("1 / -0.0", 3)]
    [InlineData("1 MODULO 0", 3)]
    [InlineData("0 % 0", 3)]
    public void DividingByZero_FailsAtTheOperator(string expression, int column) =>
        AssertExpressionFails(expression, "Mark it zero! Division by zero—you're entering a world of pain.", column);

    [Theory]
    [InlineData("\"a\" MINUS 1", "'MINUS' needs two numbers, but got a string and a number.", 5)]
    [InlineData("1 - \"a\"", "'MINUS' needs two numbers, but got a number and a string.", 3)]
    [InlineData("FAR OUT * NOSSING", "'TIMES' needs two numbers, but got a Boolean and NOSSING.", 9)]
    [InlineData("[] / 0", "'DIVIDED BY' needs two numbers, but got a list and a number.", 4)]
    [InlineData("\"a\" % 2", "'MODULO' needs two numbers, but got a string and a number.", 5)]
    [InlineData("[1] PLUS 2", "'PLUS' needs two numbers or at least one string, but got a list and a number.", 5)]
    [InlineData("[1] + [2]", "'PLUS' needs two numbers or at least one string, but got a list and a list.", 5)]
    [InlineData("1 < \"a\"", "'DRAWS LESS WATER THAN' needs two numbers or two strings, but got a number and a string.", 3)]
    [InlineData("[] > []", "'DRAWS MORE WATER THAN' needs two numbers or two strings, but got a list and a list.", 4)]
    [InlineData("1 >= NOSSING", "'AT LEAST DRAWS AS MUCH WATER AS' needs two numbers or two strings, but got a number and NOSSING.", 3)]
    [InlineData("\"1\" <= 1", "'AT MOST DRAWS AS MUCH WATER AS' needs two numbers or two strings, but got a string and a number.", 5)]
    [InlineData("-\"a\"", "'MINUS' needs a number, but got a string.", 1)]
    public void WrongOperandTypes_FailAtTheOperator(string expression, string detail, int column) =>
        AssertExpressionFails(expression, NotAGolfer(detail), column);

    // ------------------------------------------------------------ lists and indexing

    [Fact]
    public void Lists_AreSharedByReference() =>
        AssertPrints(
            [
                Var("a", "[1, [2]]"),
                Var("b", "a"),
                Var("inner", "a[1]"),
                Slip("3", "b"),
                Set("b[0]", "\"one\""),
                Slip("4", "inner"),
                Print + "a",
            ],
            "[\"one\", [2, 4], 3]");

    [Fact]
    public void ListLiteral_MakesANewListEachTime() =>
        AssertPrints(
            [Var("all", "[]"), ForEach + "i IN [1, 2]", Var("x", "[]"), Slip("i", "x"), Slip("x", "all"), End, Print + "all"],
            "[[1], [2]]");

    [Fact]
    public void Append_CanMakeAListContainItself() =>
        AssertPrints([Var("x", "[1]"), Slip("x", "x"), Print + "x", Print + "x IS x[1]"], "[1, [...]]", "FAR OUT");

    [Theory]
    [InlineData("[1, 2, 3][0]", "1")]
    [InlineData("[1, 2, 3][2]", "3")]
    [InlineData("[1, 2][-0.0]", "1")]
    [InlineData("[1, 2][0.5 + 0.5]", "2")]
    [InlineData("[[1, 2], [3]][0][1]", "2")]
    [InlineData("\"abc\"[1]", "b")]
    [InlineData("[\"abc\"][0][2]", "c")]
    public void Indexing_ReadsOneElement(string expression, string expected) => AssertValue(expression, expected);

    [Fact]
    public void StringIndexing_CountsCodeUnits() =>
        AssertValue("\"😀\"[0] PLUS \"😀\"[1] IS \"😀\"", "FAR OUT");

    [Theory]
    [InlineData("[1, 2][2]", "2", 8)]
    [InlineData("[1, 2][-1]", "-1", 8)]
    [InlineData("[][0]", "0", 4)]
    [InlineData("\"abc\"[3]", "3", 7)]
    [InlineData("\"\"[0]", "0", 4)]
    [InlineData("[1][10000000000000000000000]", "10000000000000000000000", 5)]
    public void IndexOutOfRange_FailsAtTheIndex(string expression, string index, int column) =>
        AssertExpressionFails(expression, OutOfBounds(index), column);

    [Theory]
    [InlineData("[1][0.5]", "An index must be a whole number, but got 0.5.", 5)]
    [InlineData("\"abc\"[\"a\"]", "An index must be a whole number, but got a string.", 7)]
    [InlineData("[1][NOSSING]", "An index must be a whole number, but got NOSSING.", 5)]
    [InlineData("5[0]", "Only a list or a string can be indexed, but got a number.", 1)]
    [InlineData("NOSSING[\"a\"]", "Only a list or a string can be indexed, but got NOSSING.", 1)]
    [InlineData("(1 PLUS 1)[0]", "Only a list or a string can be indexed, but got a number.", 4)]
    [InlineData("[1][0][0]", "Only a list or a string can be indexed, but got a number.", 1)]
    public void WrongTypesInIndexing_Fail(string expression, string detail, int column) =>
        AssertExpressionFails(expression, NotAGolfer(detail), column);

    [Theory]
    [InlineData("inf", "Infinity")]
    [InlineData("-inf", "-Infinity")]
    [InlineData("inf MINUS inf", "NaN")]
    public void InfinityAndNaN_AreNotWholeNumbers(string index, string shown)
    {
        var huge = "1" + new string('0', 300);

        var error = new Session().Fails(Var("inf", $"{huge} TIMES {huge}"), Print + $"[1][{index}]");

        Assert.Equal(NotAGolfer($"An index must be a whole number, but got {shown}."), error.Message);
    }

    [Fact]
    public void IndexAssignment_ReportsBadTargetsAndIndexes()
    {
        var target = Assign.Length + 1;
        var index = Assign.Length + 3;

        AssertFails([Var("x", "[1]"), Set("x[1]", "2")], OutOfBounds("1"), (2, index));
        AssertFails([Var("x", "[1]"), Set("x[-1]", "2")], OutOfBounds("-1"), (2, index));
        AssertFails(
            [Var("x", "[1]"), Set("x[0.5]", "2")],
            NotAGolfer("An index must be a whole number, but got 0.5."),
            (2, index));
        AssertFails(
            [Var("x", "\"abc\""), Set("x[0]", "\"z\"")],
            NotAGolfer("Only a list's elements can be changed, but 'x' is a string."),
            (2, target));
    }

    [Fact]
    public void Append_ToSomethingElse_FailsAtTheName() =>
        AssertFails(
            [Var("x", "5"), Slip("1", "x")],
            NotAGolfer("Only a list can be appended to, but 'x' is a number."),
            (2, 22));

    // ------------------------------------------------------------ nesting depth

    /// <summary>Leaves <c>x</c> holding a list nested <paramref name="levels"/> deep.</summary>
    private static string[] Nested(int levels) =>
        [Var("x", "[]"), Var("n", "1"), While + $"n < {levels}", Set("x", "[x]"), Set("n", "n PLUS 1"), End];

    [Fact]
    public void ValuesAtTheNestingLimit_DisplayAndCompare() =>
        AssertPrints(
            [.. Nested(128), Print + "x", Print + "x IS [x[0]]"],
            new string('[', 128) + new string(']', 128),
            "FAR OUT");

    [Fact]
    public void ValuesPastTheNestingLimit_FailWhereTheyAreUsed()
    {
        AssertFails([.. Nested(129), Print + "x"], Nesting, (7, Print.Length + 1));
        AssertFails([.. Nested(129), Print + "\"\" PLUS x"], Nesting, (7, Print.Length + 4));
        AssertFails([.. Nested(129), Print + "x PLUS \"\""], Nesting, (7, Print.Length + 3));
        AssertFails([.. Nested(129), Print + "x IS [x[0]]"], Nesting, (7, Print.Length + 3));
        AssertFails([.. Nested(129), Print + "x IS NOT [x[0]]"], Nesting, (7, Print.Length + 3));
    }

    // ------------------------------------------------------------ if and assert

    [Theory]
    [InlineData("1", "0", "a")]
    [InlineData("0", "\"x\"", "b")]
    [InlineData("[]", "NOSSING", "c")]
    public void If_RunsTheFirstTruthyBranch(string first, string second, string expected) =>
        AssertPrints(
            [If + first, Print + "\"a\"", ElseIf + second, Print + "\"b\"", Else, Print + "\"c\"", End],
            expected);

    [Fact]
    public void If_StopsCheckingAfterABranchIsTaken() =>
        AssertPrints([If + "FAR OUT", Print + "1", ElseIf + "nope", End], "1");

    [Fact]
    public void If_WithNothingToRun_DoesNothing() => AssertPrints([If + "BUMMER", Print + "1", End]);

    [Fact]
    public void RulesPassesOnTruthyAndFailsOnFalsy()
    {
        AssertPrints([Rules + "1", Print + "\"ok\""], "ok");
        AssertFails(
            [Var("x", "1"), "  " + Rules + "x IS 2"],
            "Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.",
            (2, 3));
    }

    // ------------------------------------------------------------ loops

    [Fact]
    public void While_RepeatsUntilTheConditionIsFalsy() =>
        AssertPrints([Var("n", "3"), While + "n", Print + "n", Set("n", "n MINUS 1"), End, Print + "\"done\""], "3", "2", "1", "done");

    [Fact]
    public void While_BreakAndContinue() =>
        AssertPrints(
            [
                Var("n", "0"),
                While + "FAR OUT",
                Set("n", "n PLUS 1"),
                If + "n IS 2",
                Continue,
                End,
                If + "n IS 4",
                Break,
                End,
                Print + "n",
                End,
                Print + "\"done\"",
            ],
            "1",
            "3",
            "done");

    [Fact]
    public void NestedLoops_BreakAndContinueAffectOnlyTheInnerOne() =>
        AssertPrints(
            [
                ForEach + "a IN [1, 2]",
                ForEach + "b IN [1, 2, 3, 4]",
                If + "b IS 2",
                If + "FAR OUT",
                Continue,
                End,
                End,
                If + "b IS 4",
                Break,
                End,
                Print + "\"\" PLUS a PLUS b",
                End,
                Print + "\"end \" PLUS a",
                End,
            ],
            "11",
            "13",
            "end 1",
            "21",
            "23",
            "end 2");

    [Fact]
    public void ForEach_StepsOverListElements() =>
        AssertPrints([ForEach + "x IN [1, \"two\", [3]]", Print + "x", End], "1", "two", "[3]");

    [Fact]
    public void ForEach_StepsOverStringCodeUnits()
    {
        AssertPrints([ForEach + "c IN \"abc\"", Print + "c", End], "a", "b", "c");
        AssertPrints(
            [Var("n", "0"), Var("s", "\"\""), ForEach + "c IN \"😀\"", Set("n", "n PLUS 1"), Set("s", "s PLUS c"), End, Print + "[n, s]"],
            "[2, \"😀\"]");
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("\"\"")]
    public void ForEach_OverNothing_NeverRunsTheBody(string source) => AssertPrints([ForEach + $"x IN {source}", Print + "nope", End]);

    [Theory]
    [InlineData("5", "a number")]
    [InlineData("NOSSING", "NOSSING")]
    [InlineData("FAR OUT", "a Boolean")]
    public void ForEach_OverSomethingElse_FailsAtTheValue(string source, string description) =>
        AssertFails(
            [ForEach + $"x IN {source}", End],
            NotAGolfer($"Only a list or a string can be looped over, but got {description}."),
            (1, ForEach.Length + 6));

    [Fact]
    public void ForEach_IteratesOverAShallowSnapshot() =>
        AssertPrints(
            [
                Var("inner", "[0]"),
                Var("list", "[1, 2, inner]"),
                ForEach + "x IN list",
                Print + "x",
                Slip("9", "list"),
                Set("list[1]", "\"replaced\""),
                Slip("x", "inner"),
                End,
                Print + "list",
            ],
            "1",
            "2",
            "[0, 1, 2]",
            "[1, \"replaced\", [0, 1, 2, [...]], 9, 9, 9]");

    [Fact]
    public void ForEach_VariableIsFreshAndCanBeReassigned() =>
        AssertPrints(
            [Var("x", "\"outer\""), Var("list", "[1, 2]"), ForEach + "x IN list", Set("x", "x TIMES 10"), Print + "x", End, Print + "[x, list]"],
            "10",
            "20",
            "[\"outer\", [1, 2]]");

    [Fact]
    public void ForEach_SourceSeesTheOuterVariableOfTheSameName() =>
        AssertPrints([Var("x", "[1, 2]"), ForEach + "x IN x", Print + "x", End], "1", "2");

    [Fact]
    public void ForEach_VariableCannotBeRedeclaredDirectlyInTheBody()
    {
        AssertFails([ForEach + "x IN [1]", Var("x", "2"), End], Redeclared("x"), (2, 19));
        AssertPrints([ForEach + "x IN [1]", If + "FAR OUT", Var("x", "2"), Print + "x", End, Print + "x", End], "2", "1");
    }

    // ------------------------------------------------------------ limits and host

    // Built from the left, so a walker that recursed into the left side would run out of stack.
    [Theory]
    [InlineData("1", " PLUS 1", "20001")]
    [InlineData("0", " OR MAYBE 0", "BUMMER")]
    [InlineData("1", " AND ALSO DUDE 1", "FAR OUT")]
    public void LongOperatorChains_Run(string first, string link, string expected) =>
        AssertValue(first + Repeat(link, 20_000), expected);

    [Fact]
    public void LongIndexChains_Run() =>
        AssertPrints([Var("x", "[7]"), Set("x[0]", "x"), Print + "x" + Repeat("[0]", 20_000) + " IS x"], "FAR OUT");

    [Fact]
    public void DeepestSourceNesting_Runs()
    {
        AssertValue(Repeat("-", 256) + "1", "1");
        AssertPrints([Repeat(If + "FAR OUT\n", 256) + Print + "1" + Repeat("\n" + End, 256)], "1");
    }

    // Step 5C turns this into the nesting-depth error.
    [Fact]
    public void WhenTheHostStackRunsLow_StopsBeforeAStackOverflow()
    {
        var program = Parser.Parse(Print + "1").Program!;
        var interpreter = new Interpreter(new InterpreterOptions { Output = TextWriter.Null, Input = TextReader.Null });

        SmallStack.RunWithAlmostNoneLeft(
            () => Assert.Throws<InsufficientExecutionStackException>(() => interpreter.Run(program)));
    }

    [Fact]
    public void NullArguments_AreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => new Interpreter(null!));
        Assert.Throws<ArgumentNullException>(
            () => new Interpreter(new InterpreterOptions { Output = TextWriter.Null, Input = TextReader.Null }).Run(null!));
    }
}
