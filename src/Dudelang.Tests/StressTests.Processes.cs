namespace Dudelang.Tests;

/// <summary>
/// Probes that could end the process if a limit or the host-stack backstop failed, so they run the real CLI in a child
/// process (<see cref="CliProcess"/>). Each must exit normally, with a themed message where it fails.
/// </summary>
public sealed partial class StressTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("dudelang-stress-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private string WriteFile(string source)
    {
        var path = Path.Combine(_directory, $"{Guid.NewGuid():N}.dude");
        File.WriteAllText(path, source);
        return path;
    }

    // A crash would show up as an exit code other than 0 or 1, and as a host message on stderr.
    private static void AssertNoCrash(int code, string error)
    {
        Assert.True(code is 0 or 1, $"Exit code {code}.\n{error}");
        Assert.DoesNotContain("Unhandled exception", error, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Stack overflow", error, StringComparison.OrdinalIgnoreCase);
    }

    public static TheoryData<string, string> ProcessProbes => new()
    {
        {
            "THIS IS WHAT HAPPENS WHEN YOU forever(n)\n" + Return + "forever(n PLUS 1)\n" + End + "\n" + Print + "forever(0)",
            "2:" + (Return.Length + 1) + ": " + Recursion
        },
        { Print + Repeat("(", 1_000_000) + "1" + Repeat(")", 1_000_000), "1:" + (Print.Length + 257) + ": " + TooDeep },
        { Repeat(If + "FAR OUT\n", 100_000), "257:1: " + TooDeep },
        { Lines(Deep("deep", 100_000), Print + "deep"), "7:" + (Print.Length + 1) + ": " + Nesting },
        { Lines(Deep("a", 100_000), Deep("b", 100_000), Print + "a IS b"), "13:" + (Print.Length + 3) + ": " + Nesting },
        { Lines(Var("s", "\"Dude\""), While + "FAR OUT", Set("s", "s PLUS s"), End), "3:41: " + TooLong },
    };

    [Theory]
    [MemberData(nameof(ProcessProbes))]
    public void ChildProcess_FailsWithAThemedMessage_AndExitsNormally(string source, string expected)
    {
        var file = WriteFile(source);

        var (code, output, error) = CliProcess.Run("", "run", file);

        AssertNoCrash(code, error);
        Assert.Equal(1, code);
        Assert.Equal("", output);
        Assert.StartsWith($"{file}:{expected}\n", error, StringComparison.Ordinal);
    }

    // Each call nests 250 levels of unary minus around the next one, which needs much more stack than a plain call.
    [Fact]
    public void ChildProcess_DeepRecursionThatNestsInEveryCall_EndsNormally()
    {
        var file = WriteFile(Lines(
            "THIS IS WHAT HAPPENS WHEN YOU down(n)",
            If + "n IS 0",
            Return + "0",
            End,
            Return + Repeat("- ", 250) + "down(n MINUS 1)",
            End,
            Print + "down(511)"));

        var (code, output, error) = CliProcess.Run("", "run", file);

        AssertNoCrash(code, error);
        Assert.True(output == "0\n" || error.EndsWith(Nesting + "\n", StringComparison.Ordinal), output + error);
    }

    [Fact]
    public void ChildProcess_AstOfALongChain_Prints()
    {
        var file = WriteFile(Print + "1" + Repeat(" PLUS 1", 100_000));

        var (code, output, error) = CliProcess.Run("", "--ast", file);

        AssertNoCrash(code, error);
        Assert.Equal(0, code);
        Assert.StartsWith("(program\n  (print (+ (+ (+", output, StringComparison.Ordinal);
    }

    [Fact]
    public void ChildProcess_AstOfDeepNesting_IsASyntaxError()
    {
        var file = WriteFile(Print + Repeat("[", 1_000_000) + Repeat("]", 1_000_000));

        var (code, _, error) = CliProcess.Run("", "--ast", file);

        AssertNoCrash(code, error);
        Assert.Equal(1, code);
        Assert.Equal($"{file}:1:{Print.Length + 257}: {TooDeep}\n", error);
    }

    [Fact]
    public void ChildProcess_Repl_KeepsGoingAfterEveryProbe()
    {
        var input = Lines(
        [
            Var("kept", "\"abides\""),
            Print + Repeat("(", 100_000) + "1" + Repeat(")", 100_000),
            "THIS IS WHAT HAPPENS WHEN YOU forever(n)",
            Return + "forever(n PLUS 1)",
            End,
            Print + "forever(0)",
            Deep("deep", 100_000),
            Print + "deep",
            Var("s", "\"Dude\""),
            While + "FAR OUT",
            Set("s", "s PLUS s"),
            End,
            Print + "kept",
            ".exit",
        ]) + "\n";

        var (code, output, error) = CliProcess.Run(input);

        AssertNoCrash(code, error);
        Assert.Equal(0, code);
        Assert.EndsWith("abides\n> ", output, StringComparison.Ordinal);
        Assert.Equal(
            [TooDeep, Recursion, Nesting, TooLong],
            error.TrimEnd('\n').Split('\n').Select(line => line[(line.IndexOf(": ", StringComparison.Ordinal) + 2)..]));
    }
}
