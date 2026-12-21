using Dudelang.Cli;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

/// <summary>
/// The sample programs in <c>examples/</c> and the conformance samples C1 to C4 (plan §3), run end to end
/// with their exact output.
/// </summary>
public sealed class EndToEndExampleTests : IDisposable
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";

    private readonly string _directory = Directory.CreateTempSubdirectory("dudelang-e2e-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private static string ExamplePath(string name) => Path.Combine(AppContext.BaseDirectory, "examples", name);

    // Runs source the way the CLI does, and returns what it printed.
    private static string RunSource(string source)
    {
        var output = new StringWriter { NewLine = "\n" };
        var parsed = new DudeRunner(new InterpreterOptions { Output = output, Input = TextReader.Null }).Run(source);

        Assert.True(parsed.Succeeded, string.Join(Environment.NewLine, parsed.Errors.Select(error => error.Message)));
        return output.ToString();
    }

    // ------------------------------------------------------------ examples

    [Fact]
    public void ExamplesFolder_HoldsTheFourSamplePrograms()
    {
        var names = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "examples"), "*.dude")
            .Select(Path.GetFileName)
            .Order(StringComparer.Ordinal);

        Assert.Equal(["bowling_score.dude", "fizzbuzz.dude", "hello.dude", "nihilists_try_catch.dude"], names);
    }

    [Fact]
    public void Hello_PrintsTheGreeting()
    {
        Assert.Equal(
            "Hello, World!\nThe Dude abides.\nBowlers on the lane: 4\n",
            RunSource(File.ReadAllText(ExamplePath("hello.dude"))));
    }

    [Fact]
    public void FizzBuzz_PrintsFifteenLines()
    {
        Assert.Equal(
            "1\n2\nDUDE\n4\nABIDES\nDUDE\n7\n8\nDUDE\nABIDES\n11\nDUDE\n13\n14\nTHE DUDE ABIDES\n",
            RunSource(File.ReadAllText(ExamplePath("fizzbuzz.dude"))));
    }

    [Fact]
    public void BowlingScore_ScoresFourGames()
    {
        Assert.Equal(
            "Gutter balls: 0\nSpares all the way: 150\nThe Dude's league night: 167\nPerfect game: 300\n",
            RunSource(File.ReadAllText(ExamplePath("bowling_score.dude"))));
    }

    [Fact]
    public void NihilistsTryCatch_CatchesEveryKindOfError_AndCarriesOn()
    {
        Assert.Equal(
            "2.5\n"
            + "Caught: Mark it zero! Division by zero—you're entering a world of pain.\n"
            + "NOSSING\n"
            + "84\n"
            + "6.28\n"
            + "Obviously you're not a golfer. 'BONES_OR_CLAMS' can't read \"1e3\" as a number.\n"
            + "Obviously you're not a golfer. 'BONES_OR_CLAMS' can't read \"nossing\" as a number.\n"
            + "[\"We believe in\", NOSSING, FAR OUT]\n"
            + "Were you listening to the Dude's story, Donny? 'the_rug' has no frame of reference.\n"
            + "Over the line, Smokey! Index 6 is out of bounds.\n"
            + "Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.\n"
            + "Nothing is fucked?! Maximum recursion depth (512) exceeded.\n"
            + "The Dude abides.\n",
            RunSource(File.ReadAllText(ExamplePath("nihilists_try_catch.dude"))));
    }

    // The same programs through the real command line: file reading, exit code and the two streams.
    [Theory]
    [InlineData("hello.dude")]
    [InlineData("fizzbuzz.dude")]
    [InlineData("bowling_score.dude")]
    [InlineData("nihilists_try_catch.dude")]
    public void EveryExample_RunsThroughTheCli_WithExitCodeZeroAndNothingOnStderr(string name)
    {
        var stdout = new StringWriter { NewLine = "\n" };
        var stderr = new StringWriter { NewLine = "\n" };

        var code = CliApp.Run(["run", ExamplePath(name)], TextReader.Null, stdout, stderr);

        Assert.Equal(0, code);
        Assert.Equal("", stderr.ToString());
        Assert.Equal(RunSource(File.ReadAllText(ExamplePath(name))), stdout.ToString());
    }

    // ------------------------------------------------------------ conformance samples (plan §3)

    // C1: a merged call prefix followed by more expression.
    [Fact]
    public void C1_MergedCallPrefixFollowedByMoreExpression_Prints12()
    {
        const string source =
            "THIS IS WHAT HAPPENS WHEN YOU f(n)\n"
            + "    THROWING ROCKS TONIGHT n TIMES 10\n"
            + "SHUT THE FUCK UP DONNY\n"
            + "THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 0\n"
            + "NEW SHIT HAS COME TO LIGHT FOR x IT'S YOUR ROLL f(1) PLUS 2\n"
            + Print + "x\n";

        Assert.Equal("12\n", RunSource(source));
    }

    // C2: redeclaration is caught at runtime.
    [Fact]
    public void C2_RedeclarationIsCaughtAtRuntime()
    {
        const string source =
            "NOTHING IS FUCKED HERE\n"
            + "    THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 1\n"
            + "    THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 2\n"
            + "THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err\n"
            + "    " + Print + "err\n"
            + "SHUT THE FUCK UP DONNY\n";

        Assert.Equal("That's just, like, your opinion, man. 'x' is already declared in this scope.\n", RunSource(source));
    }

    // C3: logic, display, and constant lists.
    [Fact]
    public void C3_LogicDisplayAndConstantLists()
    {
        const string source =
            Print + "42 AND ALSO DUDE \"Hello\"\n"
            + Print + "-0.0\n"
            + "DRAWING A LINE IN THE SAND FOR stuff AS [1, \"two\", NOT FAR OUT]\n"
            + Print + "stuff\n"
            + "SLIP 4 UNDER MY DOOR stuff\n"
            + Print + "stuff\n";

        Assert.Equal("FAR OUT\n0\n[1, \"two\", BUMMER]\n[1, \"two\", BUMMER, 4]\n", RunSource(source));
    }

    // C4: rejected before running, so the first line never prints.
    [Fact]
    public void C4_ChainedComparison_IsRejectedBeforeAnythingRuns()
    {
        var path = Path.Combine(_directory, "c4.dude");
        File.WriteAllText(path, Print + "\"never printed\"\n" + Print + "1 IS 1 IS 1\n");
        var stdout = new StringWriter { NewLine = "\n" };
        var stderr = new StringWriter { NewLine = "\n" };

        var code = CliApp.Run(["run", path], TextReader.Null, stdout, stderr);

        Assert.Equal(1, code);
        Assert.Equal("", stdout.ToString());
        Assert.Equal(
            $"{path}:2:{Print.Length + 8}: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Comparisons can't be chained)\n",
            stderr.ToString());
    }
}
