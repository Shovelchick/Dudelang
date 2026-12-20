using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

public partial class InterpreterTests
{
    private const string Function = "THIS IS WHAT HAPPENS WHEN YOU ";
    private const string Return = "THROWING ROCKS TONIGHT ";
    private const string ReturnNothing = "FUCK IT, LET'S GO BOWLING";
    private const string Roll = "IT'S YOUR ROLL ";

    private static string NotCallable(string callee) => $"Forget it, Donny. You're out of your element\u2014{callee} is not callable.";

    private static string TooDeep(int max) => $"Nothing is fucked?! Maximum recursion depth ({max}) exceeded.";

    private static string WrongCount(string name, int expected, int actual) =>
        $"What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.";

    // ------------------------------------------------------------ returning

    [Fact]
    public void Call_GivesTheReturnedValue() =>
        AssertPrints([Function + "add(a, b)", Return + "a PLUS b", End, Print + "add(1, 2) TIMES add(3, 4)"], "21");

    [Theory]
    [InlineData("")]
    [InlineData(Print + "\"ran\"")]
    [InlineData(ReturnNothing)]
    [InlineData(If + "BUMMER\n" + Return + "1\n" + End)]
    public void Call_WithoutAReturnedValue_GivesNossing(string body)
    {
        var session = new Session();

        session.Run(Function + "f()", body, End, Print + "f() IS NOSSING");

        Assert.EndsWith("FAR OUT\n", session.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Return_LeavesEveryBlockAndLoopOfItsFunction() =>
        AssertPrints(
            [
                Function + "find()",
                While + "FAR OUT",
                ForEach + "x IN [1, 2, 3]",
                If + "x IS 2",
                If + "BUMMER",
                Else,
                Return + "x",
                Print + "\"after return\"",
                End,
                End,
                Print + "x",
                End,
                Print + "\"after for-each\"",
                End,
                Print + "\"after while\"",
                End,
                Print + "find()",
            ],
            "1",
            "2");

    [Fact]
    public void Return_DoesNotStopTheCallersLoop() =>
        AssertPrints(
            [Function + "f(x)", Return + "x", End, ForEach + "x IN [1, 2]", "f(x)", Print + "x", End],
            "1",
            "2");

    // C1 in the plan, plus a call standing alone.
    [Fact]
    public void PrefixedCalls_Run() =>
        AssertPrints(
            [
                Function + "f(n)",
                Print + "\"rolling\"",
                Return + "n TIMES 10",
                End,
                Var("x", "0"),
                Assign + "x " + Roll + "f(1) PLUS 2",
                Print + "x",
                Roll + "f(1)",
            ],
            "rolling",
            "12",
            "rolling");

    // ------------------------------------------------------------ parameters and scopes

    [Fact]
    public void Parameters_AreNewVariablesInEachCall() =>
        AssertPrints(
            [
                Var("n", "1"),
                Function + "next(n)",
                Set("n", "n PLUS 1"),
                Return + "n",
                End,
                Print + "[next(n), next(n), n]",
            ],
            "[2, 2, 1]");

    [Fact]
    public void ListArguments_AreShared() =>
        AssertPrints([Function + "fill(list)", Slip("1", "list"), End, Var("x", "[]"), "fill(x)", Print + "x"], "[1]");

    [Fact]
    public void Parameters_CannotBeRedeclaredDirectlyInTheBody()
    {
        AssertFails([Function + "f(a)", Var("a", "2"), End, "f(1)"], Redeclared("a"), (2, "THIS WAS A VALUED ".Length + 1));
        AssertPrints([Function + "f(a)", If + "FAR OUT", Var("a", "2"), Print + "a", End, Print + "a", End, "f(1)"], "2", "1");
    }

    [Fact]
    public void FunctionNames_AreConstantsInTheirScope()
    {
        AssertFails([Function + "f()", End, Set("f", "1")], Constant("f"), (3, Assign.Length + 1));
        AssertFails([Var("f", "1"), Function + "f()", End], Redeclared("f"), (2, Function.Length + 1));
        AssertFails([If + "FAR OUT", Function + "f()", End, End, "f()"], Undefined("f"), (5, 1));
    }

    [Fact]
    public void Functions_SeeTheScopeTheyWereDeclaredIn_NotTheirCallers() =>
        AssertPrints(
            [
                Var("x", "\"outer\""),
                Function + "show()",
                Print + "x",
                End,
                Function + "caller()",
                Var("x", "\"caller\""),
                "show()",
                End,
                "caller()",
                Set("x", "\"changed\""),
                "caller()",
            ],
            "outer",
            "changed");

    [Fact]
    public void Closures_KeepTheirOwnState() =>
        AssertPrints(
            [
                Function + "counter()",
                Var("n", "0"),
                Function + "count()",
                Set("n", "n PLUS 1"),
                Return + "n",
                End,
                Return + "count",
                End,
                Const("a", "counter()"),
                Const("b", "counter()"),
                Print + "[a(), a(), b(), a()]",
            ],
            "[1, 2, 1, 3]");

    [Fact]
    public void Closures_KeepTheForEachVariableOfTheirOwnIteration() =>
        AssertPrints(
            [
                Var("fns", "[]"),
                ForEach + "x IN [1, 2, 3]",
                Function + "get()",
                Return + "x",
                End,
                Slip("get", "fns"),
                If + "x IS 2",
                Set("x", "20"),
                End,
                End,
                Print + "[fns[0](), fns[1](), fns[2]()]",
            ],
            "[1, 20, 3]");

    // A while body gets a new scope each time around too.
    [Fact]
    public void Closures_KeepTheWhileBodyVariablesOfTheirOwnIteration() =>
        AssertPrints(
            [
                Var("fns", "[]"),
                Var("i", "0"),
                While + "i < 3",
                Var("x", "i"),
                Function + "next()",
                Set("x", "x PLUS 10"),
                Return + "x",
                End,
                Slip("next", "fns"),
                Set("i", "i PLUS 1"),
                End,
                Print + "[fns[0](), fns[0](), fns[1](), fns[2]()]",
            ],
            "[10, 20, 11, 12]");

    [Fact]
    public void MutualRecursion_Works() =>
        AssertPrints(
            [
                Function + "even(n)",
                If + "n IS 0",
                Return + "FAR OUT",
                End,
                Return + "odd(n MINUS 1)",
                End,
                Function + "odd(n)",
                If + "n IS 0",
                Return + "BUMMER",
                End,
                Return + "even(n MINUS 1)",
                End,
                Print + "[even(10), odd(10), even(7)]",
            ],
            "[FAR OUT, BUMMER, BUMMER]");

    [Fact]
    public void CallingAFunctionBeforeItsDeclaration_Fails() =>
        AssertFails(["f()", Function + "f()", End], Undefined("f"), (1, 1));

    [Fact]
    public void Functions_AreValues() =>
        AssertPrints(
            [
                Function + "f()",
                Return + "1",
                End,
                Function + "twin()",
                Return + "1",
                End,
                Var("g", "f"),
                Print + "[g, g IS f, f IS twin, g()]",
            ],
            "[<function f>, FAR OUT, BUMMER, 1]");

    // ------------------------------------------------------------ evaluation order and call errors

    [Fact]
    public void Calls_RunTheCalleeThenTheArgumentsLeftToRight()
    {
        var session = new Session("a\nb\nc");

        session.Run(
            Function + "pick(first)",
            Function + "join(second, third)",
            Return + "first PLUS second PLUS third",
            End,
            Return + "join",
            End,
            Print + $"pick({ReadLine})({ReadLine}, {ReadLine})");

        Assert.Equal("abc\n", session.Output);
    }

    // The callee's value is settled first, so an argument that changes the variable comes too late.
    [Fact]
    public void Arguments_CannotChangeWhichFunctionIsCalled() =>
        AssertPrints(
            [
                Function + "old(x)",
                Return + "\"old\"",
                End,
                Function + "new(x)",
                Return + "\"new\"",
                End,
                Var("f", "old"),
                Function + "change()",
                Set("f", "new"),
                End,
                Print + "[f(change()), f(1)]",
            ],
            "[\"old\", \"new\"]");

    [Fact]
    public void Arguments_RunBeforeTheCalleeIsChecked()
    {
        AssertExpressionFails("missing(second)", Undefined("missing"), 1);
        AssertExpressionFails("5(second)", Undefined("second"), 3);
        AssertFails([Function + "f()", End, Print + "f(second)"], Undefined("second"), (3, Print.Length + 3));
    }

    [Theory]
    [InlineData("f()", 0)]
    [InlineData("f(1)", 1)]
    [InlineData("f(1, 2, 3)", 3)]
    public void WrongArgumentCount_FailsAtTheCall(string call, int actual) =>
        AssertFails(
            [Function + "f(a, b)", Print + "\"never\"", End, Print + "1 PLUS " + call],
            WrongCount("f", 2, actual),
            (4, Print.Length + 8));

    [Fact]
    public void WrongArgumentCount_ShowsTheDeclaredName() =>
        AssertFails([Function + "f(a)", End, Var("g", "f"), Roll + "g()"], WrongCount("f", 1, 0), (4, 1));

    [Theory]
    [InlineData("x(1)", "'x'")]
    [InlineData("(x)(1)", "'x'")]
    [InlineData("5(1)", "a number")]
    [InlineData("\"f\"()", "a string")]
    [InlineData("FAR OUT()", "a Boolean")]
    [InlineData("NOSSING()", "NOSSING")]
    [InlineData("[x](1)", "a list")]
    [InlineData("[x][0](1)", "a number")]
    [InlineData("STRANDS([])(1)", "a number")]
    public void CallingSomethingElse_FailsAtTheCall(string call, string callee) =>
        AssertFails([Var("x", "5"), Print + call], NotCallable(callee), (2, Print.Length + 1));

    // ------------------------------------------------------------ call depth

    private static readonly string[] Down =
        [Function + "down(n)", If + "n DRAWS MORE WATER THAN 1", "down(n MINUS 1)", End, End];

    [Fact]
    public void CallDepth_AllowsExactly512_AndRecovers()
    {
        var session = new Session();
        session.Run(Down);

        session.Run("down(500)");
        session.Run("down(512)");
        for (var i = 0; i < 3; i++)
        {
            var error = session.Fails("down(513)");
            Assert.Equal(TooDeep(512), error.Message);
            Assert.Equal((3, 1), (error.Span!.Value.Line, error.Span.Value.Column));

            session.Run("down(512)");
        }
    }

    [Fact]
    public void CallDepth_CanBeChangedByTheHost()
    {
        var session = new Session(maxCallDepth: 5);
        session.Run(Down);

        session.Run("down(5)");
        Assert.Equal(TooDeep(5), session.Fails("down(6)").Message);
    }

    [Fact]
    public void CallDepth_FailsAtTheStartOfAPrefixedCall()
    {
        var error = new Session(maxCallDepth: 1).Fails(Function + "f()", "  " + Roll + "f()", End, "f()");

        Assert.Equal(TooDeep(1), error.Message);
        Assert.Equal((2, 3), (error.Span!.Value.Line, error.Span.Value.Column));
    }

    [Fact]
    public void CallDepth_RecoversAfterAnyErrorInsideAFunction()
    {
        var session = new Session(maxCallDepth: 2);
        session.Run([.. Down, Function + "f()", Print + "1 DIVIDED BY 0", End]);

        for (var i = 0; i < 3; i++)
        {
            Assert.Equal("Mark it zero! Division by zero\u2014you're entering a world of pain.", session.Fails("f()").Message);
            Assert.StartsWith("Obviously", session.Fails("STRANDS(1)").Message, StringComparison.Ordinal);
        }

        session.Run("down(2)");
    }

    [Fact]
    public void CallDepth_CountsBuiltInsButNotFinishedOrFailedCalls()
    {
        var session = new Session(maxCallDepth: 1);
        session.Run(Function + "size(x)", Return + "STRANDS(x)", End, Function + "same(x)", Return + "x", End);

        session.Run(Print + "same(same(STRANDS([1]))) PLUS same(1)");
        Assert.Equal("2\n", session.Output);

        Assert.Equal(TooDeep(1), session.Fails("size([])").Message);
        Assert.Equal(WrongCount("same", 1, 0), session.Fails("same()").Message);
    }

    [Fact]
    public void Options_DefaultToThePlansLimits_SharedRandom_AndARealSleep()
    {
        var options = new InterpreterOptions { Output = TextWriter.Null, Input = TextReader.Null };

        Assert.Equal(512, options.MaxCallDepth);
        Assert.Equal(256, options.MaxParseDepth);
        Assert.Same(Random.Shared, options.Random);
        Assert.Equal(Thread.Sleep, options.Sleep);
    }

    // Each call returns the function itself, so the chain nests to the left like the operator chains above.
    [Fact]
    public void LongCallChains_Run() =>
        AssertPrints([Function + "f()", Return + "f", End, Print + "f" + Repeat("()", 20_000)], "<function f>");
}
