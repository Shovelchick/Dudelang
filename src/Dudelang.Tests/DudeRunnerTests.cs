using Dudelang.Core.Diagnostics;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

/// <summary>What <see cref="DudeRunner"/> adds to parsing and running: the big stack, and how results come back.</summary>
public class DudeRunnerTests
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string Try = "NOTHING IS FUCKED HERE\n";
    private const string Catch = "\nTHE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS e\n";
    private const string End = "\nSHUT THE FUCK UP DONNY\n";

    // Recurses until something stops it.
    private const string Forever = "THIS IS WHAT HAPPENS WHEN YOU f()\nf()" + End;

    private const string Nesting = "Nothing is fucked?! Maximum nesting depth (128) exceeded.";

    private static string Theme(string detail) => $"Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})";

    private static InterpreterOptions Options(TextWriter output) => new() { Output = output, Input = TextReader.Null };

    private static StringWriter Writer() => new() { NewLine = "\n" };

    // ------------------------------------------------------------ results

    [Fact]
    public void Run_ReturnsTheParsedProgram_AfterRunningIt()
    {
        var output = Writer();

        var result = new DudeRunner(Options(output)).Run(Print + "1");

        Assert.True(result.Succeeded);
        Assert.Equal("1\n", output.ToString());
    }

    [Fact]
    public void Run_KeepsTheGlobalScopeForLaterRuns()
    {
        var output = Writer();
        var runner = new DudeRunner(Options(output));

        runner.Run("THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 1");
        runner.Run(Print + "x");

        Assert.Equal("1\n", output.ToString());
    }

    // A try around the mistake doesn't help: syntax errors come before anything runs.
    [Fact]
    public void Run_ReturnsEverySyntaxError_AndRunsNothing()
    {
        var output = Writer();

        var result = new DudeRunner(Options(output)).Run(Print + "1\n" + Try + "x" + Catch + Print + "2" + End + Print);

        Assert.Equal([3, 7], result.Errors.Select(error => error.Span!.Value.Line));
        Assert.False(result.IsIncomplete);
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Run_TellsUnfinishedSourceApart()
    {
        var result = new DudeRunner(Options(TextWriter.Null)).Run(Try);

        Assert.True(result.IsIncomplete);
        Assert.False(result.Succeeded);
    }

    // ------------------------------------------------------------ exceptions

    [Theory]
    [InlineData(Print + "1")]
    [InlineData("SHOMER_SHABBAS(1)")]
    [InlineData(Print + "WHERE'S THE FUCKING MONEY LEBOWSKI")]
    public void HostExceptions_PassThroughUnchanged_AndAreNeverCaughtByTheProgram(string statement)
    {
        var bug = new InvalidOperationException("host bug");
        var runner = new DudeRunner(new InterpreterOptions
        {
            Output = new BrokenWriter(bug),
            Input = new BrokenReader(bug),
            Sleep = _ => throw bug,
        });

        Assert.Same(bug, Assert.Throws<InvalidOperationException>(() => runner.Run(statement)));
        Assert.Same(bug, Assert.Throws<InvalidOperationException>(() => runner.Run(Try + statement + Catch + End)));
        Assert.Contains(nameof(Interpreter), bug.StackTrace, StringComparison.Ordinal);
    }

    // The depth has to come back after these too, or a REPL would lose calls for the rest of the session.
    [Fact]
    public void HostExceptions_InsideCalls_LeaveRoomForEveryCallAgain()
    {
        var bug = new InvalidOperationException("host bug");
        var isBroken = true;
        var runner = new DudeRunner(new InterpreterOptions
        {
            Output = TextWriter.Null,
            Input = TextReader.Null,
            Sleep = _ =>
            {
                if (isBroken)
                {
                    throw bug;
                }
            },
        });
        runner.Run(Down("SHOMER_SHABBAS(1)"));

        // The built-in is the 512th call.
        Assert.Same(bug, Assert.Throws<InvalidOperationException>(() => runner.Run("down(511)")));

        isBroken = false;
        runner.Run("down(511)");
    }

    [Fact]
    public void RuntimeErrors_KeepTheirLocation()
    {
        var error = Assert.Throws<DudeRuntimeException>(() => new DudeRunner(Options(TextWriter.Null)).Run("\n  x()"));

        Assert.Equal(new SourceSpan(2, 3, 1), error.Span);
    }

    [Fact]
    public void NullArguments_AreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => new DudeRunner(null!));
        Assert.Throws<ArgumentNullException>(() => new DudeRunner(Options(TextWriter.Null)).Run(null!));
    }

    // ------------------------------------------------------------ stack and limits

    [Fact]
    public void Run_DoesNotDependOnTheCallersStack()
    {
        var output = Writer();
        var runner = new DudeRunner(Options(output));
        const string source = """
            THIS IS WHAT HAPPENS WHEN YOU down(n)
                AM I WRONG THAT n IS 1
                    THROWING ROCKS TONIGHT "done"
                SHUT THE FUCK UP DONNY
                THROWING ROCKS TONIGHT down(n MINUS 1)
            SHUT THE FUCK UP DONNY
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT down(512)
            """;

        SmallStack.RunWithAlmostNoneLeft(() => runner.Run(source));

        Assert.Equal("done\n", output.ToString());
    }

    // Each call sits under 40 prefix operators, which is more stack than an ordinary thread has for 512 calls.
    [Fact]
    public void Run_HasRoomFor512CallsInsideNestedExpressions()
    {
        var output = Writer();
        var runner = new DudeRunner(Options(output));

        runner.Run(Down("1", new string('-', 40)) + Print + "down(512)");

        Assert.Equal("1\n", output.ToString());
    }

    [Fact]
    public void MaxParseDepth_ReachesTheParser()
    {
        var runner = new DudeRunner(new InterpreterOptions { Output = TextWriter.Null, Input = TextReader.Null, MaxParseDepth = 2 });

        Assert.True(runner.Run(Print + "((1))").Succeeded);
        var error = Assert.Single(runner.Run(Print + "(((1)))").Errors);
        Assert.Equal(Theme("Nested deeper than 2 levels"), error.Message);
        Assert.Equal((1, Print.Length + 3), (error.Span!.Value.Line, error.Span.Value.Column));
    }

    // With the limits out of the way, only the stack check is left to prevent a crash.
    [Fact]
    public void WithoutACallLimit_TheStackCheckGivesAnErrorTheProgramCanCatch()
    {
        var output = Writer();
        var runner = new DudeRunner(new InterpreterOptions { Output = output, Input = TextReader.Null, MaxCallDepth = int.MaxValue });

        runner.Run(Forever + Try + "f()" + Catch + Print + "e" + End + Print + "\"fine\"");

        Assert.Equal(Nesting + "\nfine\n", output.ToString());
    }

    // Throwing and catching need stack as well, and here both start where the stack has just run out.
    [Fact]
    public void WithoutACallLimit_EveryActiveCallCanCatchAndThrowAgain()
    {
        var output = Writer();
        var runner = new DudeRunner(new InterpreterOptions { Output = output, Input = TextReader.Null, MaxCallDepth = int.MaxValue });

        runner.Run(
            "THIS IS WHAT HAPPENS WHEN YOU f()\n" + Try + "f()" + Catch + "YOU'RE ENTERING A WORLD OF PAIN e" + End + End
                + Try + "f()" + Catch + Print + "e" + End + Print + "\"fine\"");

        Assert.Equal(Nesting + "\nfine\n", output.ToString());
    }

    [Fact]
    public void WithoutAParseLimit_TheStackCheckGivesASyntaxError()
    {
        var runner = new DudeRunner(new InterpreterOptions { Output = TextWriter.Null, Input = TextReader.Null, MaxParseDepth = int.MaxValue });

        var result = runner.Run(Print + new string('(', 1_000_000));

        Assert.Contains(result.Errors, error => error.Message == Theme("Nested too deeply"));
        Assert.True(runner.Run(Print + "1").Succeeded);
    }

    // ------------------------------------------------------------ helpers

    /// <summary>
    /// Declares <c>down(n)</c>, which calls itself until <c>n</c> is 1 and then gives <paramref name="last"/>.
    /// <paramref name="prefix"/> goes in front of every call it makes.
    /// </summary>
    private static string Down(string last, string prefix = "") =>
        "THIS IS WHAT HAPPENS WHEN YOU down(n)\nAM I WRONG THAT n IS 1\nTHROWING ROCKS TONIGHT " + last + End
            + "THROWING ROCKS TONIGHT " + prefix + "down(n MINUS 1)" + End;

    private sealed class BrokenWriter(Exception bug) : StringWriter
    {
        public override void WriteLine(string? value) => throw bug;
    }

    private sealed class BrokenReader(Exception bug) : TextReader
    {
        public override string? ReadLine() => throw bug;
    }
}
