using Dudelang.Core.Diagnostics;
using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

/// <summary>
/// Hardening (plan §5 Step 10A): every limit in plan §3 Limits at its exact boundary and far past it, very long
/// programs, chains, lists and strings, and cyclic and deeply nested values. Each run must end normally or in a
/// themed diagnostic. Probes that could end the process run the real CLI in a child process
/// (<c>StressTests.Processes.cs</c>), and the maximum string length has its own file (<c>StressTests.Strings.cs</c>).
/// </summary>
/// <remarks>Expected messages are typed out from plan §3, not read from <see cref="Messages"/>.</remarks>
public sealed partial class StressTests
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string ReadLine = "WHERE'S THE FUCKING MONEY LEBOWSKI";
    private const string If = "AM I WRONG THAT ";
    private const string While = "KEEP ROLLING WHILE ";
    private const string Return = "THROWING ROCKS TONIGHT ";
    private const string Throw = "YOU'RE ENTERING A WORLD OF PAIN ";
    private const string Try = "NOTHING IS FUCKED HERE";
    private const string Catch = "THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS e";
    private const string End = "SHUT THE FUCK UP DONNY";

    private const string Recursion = "Nothing is fucked?! Maximum recursion depth (512) exceeded.";
    private const string Nesting = "Nothing is fucked?! Maximum nesting depth (128) exceeded.";
    private const string TooDeep = "Smokey, this is not 'Nam. This is Dudelang. There are rules. (Nested deeper than 256 levels)";

    private static string Var(string name, string value) => $"THIS WAS A VALUED {name} IT REALLY TIED THE ROOM TOGETHER AS {value}";

    private static string Set(string name, string value) => $"NEW SHIT HAS COME TO LIGHT FOR {name} IT'S {value}";

    private static string Slip(string value, string name) => $"SLIP {value} UNDER MY DOOR {name}";

    private static string Lines(params IEnumerable<string> lines) => string.Join('\n', lines);

    private static string Repeat(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

    /// <summary>
    /// Runs <paramref name="source"/> through a new <see cref="DudeRunner"/>. Returns what it printed, then every
    /// syntax error or the runtime error that ended it, one <c>line:column: message</c> per line.
    /// </summary>
    private static string Run(string source, string input = "")
    {
        var output = new StringWriter { NewLine = "\n" };
        var runner = new DudeRunner(new InterpreterOptions
        {
            Output = output,
            Input = new StringReader(input),
            Random = new Random(7),
            Sleep = _ => { },
        });

        try
        {
            foreach (var error in runner.Run(source).Errors)
            {
                output.WriteLine(Describe(error));
            }
        }
        catch (DudeRuntimeException e)
        {
            output.WriteLine(Describe(e.Error));
        }

        return output.ToString();
    }

    private static string Describe(DudeError error) =>
        error.Span is { } span ? $"{span.Line}:{span.Column}: {error.Message}" : error.Message;

    private static string At(int line, int column, string message) => $"{line}:{column}: {message}\n";

    // ------------------------------------------------------------ MaxParseDepth (256)

    /// <summary>
    /// One kind of source nesting, <paramref name="depth"/> levels deep, and where the level past the limit starts:
    /// the line and column of the <c>(</c>, <c>[</c>, prefix operator or block opener that goes too deep.
    /// </summary>
    private static (string Source, string Output, int Line, int Column) Nested(string kind, int depth) => kind switch
    {
        "parentheses" => (Print + Repeat("(", depth) + "1" + Repeat(")", depth), "1\n", 1, Print.Length + 257),

        // A list this deep can't be displayed (MaxValueDepth), so it is counted instead.
        "lists" => (Print + "STRANDS(" + Repeat("[", depth - 1) + "1" + Repeat("]", depth - 1) + ")", "1\n", 1, Print.Length + 8 + 257 - 1),
        "NOT" => (Print + Repeat("NOT ", depth) + "BUMMER", depth % 2 == 0 ? "BUMMER\n" : "FAR OUT\n", 1, Print.Length + 1 + (4 * 256)),
        "!" => (Print + Repeat("!", depth) + "BUMMER", depth % 2 == 0 ? "BUMMER\n" : "FAR OUT\n", 1, Print.Length + 257),
        "unary minus" => (Print + Repeat("- ", depth) + "1", depth % 2 == 0 ? "1\n" : "-1\n", 1, Print.Length + 1 + (2 * 256)),
        "MINUS" => (Print + Repeat("MINUS ", depth) + "1", depth % 2 == 0 ? "1\n" : "-1\n", 1, Print.Length + 1 + (6 * 256)),

        // x[x[x[...0]]]: each index holds the next one. x holds 0 at index 0, so every level gives 0.
        "indexes" => (Lines(Var("x", "[0]"), Print + Repeat("x[", depth) + "0" + Repeat("]", depth)), "0\n", 2, Print.Length + 1 + (2 * 256) + 1),

        // f(f(f(...1))): each argument list holds the next call.
        "argument lists" => (
            Lines("THIS IS WHAT HAPPENS WHEN YOU f(a)", Return + "a", End, Print + Repeat("f(", depth) + "1" + Repeat(")", depth)),
            "1\n",
            4,
            Print.Length + 1 + (2 * 256) + 1),
        "blocks" => (Lines([.. Enumerable.Repeat(If + "FAR OUT", depth), Print + "1", .. Enumerable.Repeat(End, depth)]), "1\n", 257, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static TheoryData<string> NestingKinds =>
        ["parentheses", "lists", "NOT", "!", "unary minus", "MINUS", "indexes", "argument lists", "blocks"];

    [Theory]
    [MemberData(nameof(NestingKinds))]
    public void ParseDepth_AtTheLimit_Runs(string kind)
    {
        var (source, output, _, _) = Nested(kind, 256);

        Assert.Equal(output, Run(source));
    }

    [Theory]
    [MemberData(nameof(NestingKinds))]
    public void ParseDepth_OnePastTheLimit_IsASyntaxErrorAtTheLevelThatGoesTooDeep(string kind)
    {
        var (source, _, line, column) = Nested(kind, 257);

        Assert.Equal(At(line, column, TooDeep), Run(source));
    }

    // Parsing stops at the first level past the limit, so the size of the rest doesn't matter.
    [Theory]
    [MemberData(nameof(NestingKinds))]
    public void ParseDepth_FarPastTheLimit_StillGivesOneSyntaxError(string kind)
    {
        var (source, _, line, column) = Nested(kind, 20_000);

        Assert.Equal(At(line, column, TooDeep), Run(source));
    }

    [Theory]
    [MemberData(nameof(NestingKinds))]
    public void AstPrinter_PrintsEveryKindOfNestingAtTheLimit(string kind)
    {
        var (source, _, _, _) = Nested(kind, 256);

        var text = DudeRunner.OnLargeStack(() => AstPrinter.Print(Parser.Parse(source).Program!));

        Assert.StartsWith("(program", text, StringComparison.Ordinal);
    }

    // ------------------------------------------------------------ MaxCallDepth (512), mutual recursion

    // even(n) and odd(n) call each other until n is 0, so even(n) makes n + 1 active calls.
    private static readonly string EvenOdd = Lines(
        "THIS IS WHAT HAPPENS WHEN YOU even(n)",
        If + "n IS 0",
        Return + "FAR OUT",
        End,
        Return + "odd(n MINUS 1)",
        End,
        "THIS IS WHAT HAPPENS WHEN YOU odd(n)",
        If + "n IS 0",
        Return + "BUMMER",
        End,
        Return + "even(n MINUS 1)",
        End);

    [Fact]
    public void MutualRecursion_WithExactly512ActiveCalls_Runs() =>
        Assert.Equal("FAR OUT\nBUMMER\n", Run(Lines(EvenOdd, Print + "even(510)", Print + "even(511)")));

    [Fact]
    public void MutualRecursion_With513ActiveCalls_HitsTheGuard_AtTheCallThatGoesTooDeep()
    {
        // The 513th call is made by odd (n = 0 is reached by even(512) only after 513 calls), on line 5 or 11.
        var result = Run(Lines(EvenOdd, Print + "even(512)"));

        Assert.Equal(At(11, Return.Length + 1, Recursion), result);
    }

    [Fact]
    public void MutualRecursion_PastTheGuard_CanBeCaught_AndTheNextRunStartsFromZero()
    {
        var source = Lines(EvenOdd, Try, Print + "even(100000)", Catch, Print + "e", End, Print + "even(511)");

        Assert.Equal(Recursion + "\nBUMMER\n", Run(source));
    }

    // Measured in Step 10A: every call here also nests 200 levels of unary minus, which needs much more stack per
    // call than plain recursion. Either all 512 calls fit or the host-stack backstop stops them; it never crashes.
    [Fact]
    public void DeepRecursion_ThatAlsoNestsInsideEveryCall_EndsInAThemedResult()
    {
        var source = Lines(
            "THIS IS WHAT HAPPENS WHEN YOU down(n)",
            If + "n IS 0",
            Return + "0",
            End,
            Return + Repeat("- ", 200) + "down(n MINUS 1)",
            End,
            Print + "down(511)");

        var result = Run(source);

        Assert.True(result is "0\n" || result.EndsWith(Nesting + "\n", StringComparison.Ordinal), result);
    }

    // ------------------------------------------------------------ MaxValueDepth (128), cycles

    // deep ends up as [[[...[]...]]] with `levels` lists.
    private static string Deep(string name, int levels) => Lines(
        Var(name, "[]"),
        Var(name + "i", "1"),
        While + name + "i DRAWS LESS WATER THAN " + levels.ToString(System.Globalization.CultureInfo.InvariantCulture),
        Set(name, "[" + name + "]"),
        Set(name + "i", name + "i PLUS 1"),
        End);

    [Fact]
    public void ValueDepth_AtTheLimit_DisplaysAndCompares()
    {
        var result = Run(Lines(Deep("a", 128), Deep("b", 128), Print + "STRANDS(WHITE_RUSSIAN(a))", Print + "a IS b"));

        Assert.Equal("256\nFAR OUT\n", result);
    }

    [Fact]
    public void ValueDepth_OnePastTheLimit_FailsAtTheValueWhenPrinted() =>
        Assert.Equal(At(13, Print.Length + 1, Nesting), Run(Lines(Deep("a", 129), Deep("b", 129), Print + "a")));

    [Fact]
    public void ValueDepth_OnePastTheLimit_FailsAtTheOperatorWhenCompared() =>
        Assert.Equal(At(13, Print.Length + 3, Nesting), Run(Lines(Deep("a", 129), Deep("b", 129), Print + "a IS b")));

    [Theory]
    [InlineData(Print + "a")]
    [InlineData(Print + "a IS b")]
    [InlineData(Print + "WHITE_RUSSIAN(a)")]
    [InlineData(Print + "\"\" PLUS a")]
    [InlineData(Throw + "a")]
    public void ValueDepth_FarPastTheLimit_IsAnErrorTheProgramCanCatch(string statement)
    {
        var source = Lines(Deep("a", 100_000), Deep("b", 100_000), Try, statement, Catch, Print + "e", End, Print + "\"next\"");

        Assert.Equal(Nesting + "\nnext\n", Run(source));
    }

    [Fact]
    public void CyclicLists_DisplayAndCompare()
    {
        var source = Lines(
            Var("a", "[1]"),
            Slip("a", "a"),
            Var("b", "[1]"),
            Slip("b", "b"),
            Print + "a",
            Print + "a IS b",
            Print + "a[1][1][1][0]",
            Print + "WHITE_RUSSIAN([a, a])");

        Assert.Equal("[1, [...]]\nFAR OUT\n1\n[[1, [...]], [1, [...]]]\n", Run(source));
    }

    // A cycle more than MaxValueDepth lists long is deeper than the limit before it ever comes back round.
    [Fact]
    public void LongCycle_PastTheLimit_IsAnError_NotAnEndlessLoop()
    {
        var source = Lines(
            Var("first", "[]"),
            Var("last", "first"),
            Var("i", "0"),
            While + "i DRAWS LESS WATER THAN 1000",
            Var("next", "[]"),
            Slip("next", "last"),
            Set("last", "next"),
            Set("i", "i PLUS 1"),
            End,
            Slip("first", "first"),
            Print + "first");

        Assert.Equal(At(11, Print.Length + 1, Nesting), Run(source));
    }

    // Each level holds the level below twice, so the full display would have 2^60 elements.
    [Fact]
    public void SharedLists_DoublingEveryLevel_DisplayCutShort_AndCompareQuickly()
    {
        var source = Lines(
            Var("a", "[0]"),
            Var("b", "[0]"),
            Var("i", "0"),
            While + "i DRAWS LESS WATER THAN 60",
            Set("a", "[a, a]"),
            Set("b", "[b, b]"),
            Set("i", "i PLUS 1"),
            End,
            Print + "STRANDS(WHITE_RUSSIAN(a))",
            Print + "a IS b",
            Print + "a IS NOT [a[0], b[1]]");

        var lines = Run(source).Split('\n');

        Assert.EndsWith("...", Run(Lines(source, Print + "a")).TrimEnd('\n'), StringComparison.Ordinal);
        Assert.Equal(["FAR OUT", "BUMMER", ""], lines[1..]);
    }

    // ------------------------------------------------------------ long programs, chains and lists

    [Fact]
    public void ThousandsOfStatements_Run()
    {
        var statements = Enumerable.Range(0, 10_000).Select(i => Var($"v{i}", i.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        var sum = "0" + string.Concat(Enumerable.Range(0, 10_000).Select(i => $" PLUS v{i}"));

        Assert.Equal("49995000\n", Run(Lines([.. statements, Print + sum])));
    }

    [Fact]
    public void ThousandsOfPrintStatements_PrintEveryLine()
    {
        var result = Run(Lines(Enumerable.Repeat(Print + "\"line\"", 20_000)));

        Assert.Equal(Repeat("line\n", 20_000), result);
    }

    [Theory]
    [InlineData("1", " PLUS 1", "100001")]
    [InlineData("1", " - 1", "-99999")]
    [InlineData("BUMMER", " OR MAYBE BUMMER", "BUMMER")]
    [InlineData("FAR OUT", " AND ALSO DUDE FAR OUT", "FAR OUT")]
    [InlineData("1", " TIMES 1 DIVIDED BY 1 MODULO 2", "1")]
    public void LongBinaryChains_ParsePrintAndRun(string first, string link, string expected)
    {
        var source = Print + first + Repeat(link, 100_000);

        var tree = DudeRunner.OnLargeStack(() => AstPrinter.Print(Parser.Parse(source).Program!));

        Assert.StartsWith("(program", tree, StringComparison.Ordinal);
        Assert.Equal(expected + "\n", Run(source));
    }

    [Fact]
    public void LongComparisonChain_IsOneSyntaxError_AtTheSecondOperator()
    {
        var source = Print + "1" + Repeat(" IS 1", 100_000);

        Assert.Equal(
            At(1, Print.Length + 8, "Smokey, this is not 'Nam. This is Dudelang. There are rules. (Comparisons can't be chained)"),
            Run(source));
    }

    [Fact]
    public void LongCallChain_Runs()
    {
        var source = Lines("THIS IS WHAT HAPPENS WHEN YOU f()", Return + "f", End, Print + "f" + Repeat("()", 100_000));

        Assert.Equal("<function f>\n", Run(source));
    }

    [Fact]
    public void LongIndexChain_ThroughACycle_Runs()
    {
        var source = Lines(Var("x", "[]"), Slip("x", "x"), Print + "x" + Repeat("[0]", 100_000));

        Assert.Equal("[[...]]\n", Run(source));
    }

    [Fact]
    public void LargeListLiteral_Runs()
    {
        var source = Print + "STRANDS([" + string.Join(", ", Enumerable.Repeat("1", 100_000)) + "])";

        Assert.Equal("100000\n", Run(source));
    }

    [Fact]
    public void LargeListBuiltInALoop_RunsAndDisplaysCutShort()
    {
        var source = Lines(
            Var("xs", "[]"),
            Var("i", "0"),
            While + "i DRAWS LESS WATER THAN 200000",
            Slip("i", "xs"),
            Set("i", "i PLUS 1"),
            End,
            Print + "STRANDS(xs)",
            Print + "xs[199999]",
            Print + "xs");

        var lines = Run(source).Split('\n');

        Assert.Equal(["200000", "199999"], lines[..2]);
        Assert.EndsWith(", 9999, ...", lines[2], StringComparison.Ordinal);
    }

    // ------------------------------------------------------------ the REPL keeps going

    public static TheoryData<string> FailingSubmissions =>
    [
        Print + Repeat("(", 257) + "1" + Repeat(")", 257),
        Print + Repeat("(", 100_000),
        "THIS IS WHAT HAPPENS WHEN YOU forever(n)\n" + Return + "forever(n PLUS 1)\n" + End + "\n" + Print + "forever(0)",
        Lines(Deep("deep", 129), Print + "deep"),
        Lines(Deep("deep", 100_000), Print + "deep IS deep"),
        Lines(Var("s", "\"Dude\""), While + "FAR OUT", Set("s", "s PLUS s"), End),
        Throw + "\"boom\"",
    ];

    [Theory]
    [MemberData(nameof(FailingSubmissions))]
    public void Repl_AfterEachFailure_ValidSubmissionsStillWork(string failing)
    {
        var stdout = new StringWriter { NewLine = "\n" };
        var stderr = new StringWriter { NewLine = "\n" };
        var input = Lines(Var("kept", "\"abides\""), failing, Print + "kept", ".exit") + "\n";

        var code = new Dudelang.Cli.Repl(new StringReader(input), stdout, stderr).Run();

        Assert.Equal(0, code);
        // An unclosed bracket is reported along with the depth error, so there can be more than one line.
        Assert.All(
            stderr.ToString().TrimEnd('\n').Split('\n'),
            line => Assert.Matches(@"^<repl>:\d+:\d+: (Smokey, this is not 'Nam|Nothing is fucked\?!|boom$)", line));
        Assert.EndsWith("abides\n> ", stdout.ToString(), StringComparison.Ordinal);
    }
}
