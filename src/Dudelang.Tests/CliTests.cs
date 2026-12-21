using Dudelang.Cli;

namespace Dudelang.Tests;

/// <summary>Each command, flag and exit code of <see cref="CliApp"/>, and the stderr format (plan §4 Detail 6).</summary>
public sealed class CliTests : IDisposable
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string End = "SHUT THE FUCK UP DONNY";
    private const string UsageText =
        "Usage: dudelang [run] <file.dude> | dudelang --tokens <file.dude> | dudelang --ast <file.dude> | dudelang";

    private readonly string _directory = Directory.CreateTempSubdirectory("dudelang-cli-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private string Write(string source)
    {
        var path = Path.Combine(_directory, $"{Guid.NewGuid():N}.dude");
        File.WriteAllText(path, source);
        return path;
    }

    private static (int Code, string Out, string Err) Invoke(string input, params string[] args)
    {
        var stdout = new StringWriter { NewLine = "\n" };
        var stderr = new StringWriter { NewLine = "\n" };
        var code = CliApp.Run(args, new StringReader(input), stdout, stderr);
        return (code, stdout.ToString(), stderr.ToString());
    }

    // ------------------------------------------------------------ running files

    [Fact]
    public void BareFile_RunsTheProgram()
    {
        var (code, output, error) = Invoke("", Write(Print + "1 PLUS 2"));

        Assert.Equal(0, code);
        Assert.Equal("3\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void RunCommand_RunsTheProgram()
    {
        var (code, output, error) = Invoke("", "run", Write(Print + "\"hi\""));

        Assert.Equal(0, code);
        Assert.Equal("hi\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Program_ReadsFromStdin()
    {
        var (code, output, _) = Invoke("dude\n", Write(Print + "WHERE'S THE FUCKING MONEY LEBOWSKI"));

        Assert.Equal(0, code);
        Assert.Equal("dude\n", output);
    }

    [Fact]
    public void ProgramEnd_IsAccepted()
    {
        var (code, output, _) = Invoke("", Write(Print + "1\nWELP, THAT ABOUT DOES HER"));

        Assert.Equal(0, code);
        Assert.Equal("1\n", output);
    }

    // ------------------------------------------------------------ errors and exit codes

    [Fact]
    public void RuntimeError_ExitsWithOne_AndKeepsEarlierOutput()
    {
        var file = Write(Print + "1\n" + Print + "x");

        var (code, output, error) = Invoke("", file);

        Assert.Equal(1, code);
        Assert.Equal("1\n", output);
        Assert.StartsWith($"{file}:2:{Print.Length + 1}: ", error);
        Assert.EndsWith("\n", error);
        Assert.Single(error.TrimEnd('\n').Split('\n'));
    }

    // The two checks in the plan's verification matrix (§6), with the exact text from §3.
    [Fact]
    public void UndefinedVariable_IsReportedAsFileLineColumnMessage()
    {
        var file = Write(Print + "dude");

        var (code, output, error) = Invoke("", file);

        Assert.Equal(1, code);
        Assert.Equal("", output);
        Assert.Equal(
            $"{file}:1:{Print.Length + 1}: Were you listening to the Dude's story, Donny? 'dude' has no frame of reference.\n",
            error);
    }

    [Fact]
    public void DivisionByZero_IsReportedAsFileLineColumnMessage()
    {
        var file = Write(Print + "1\n" + Print + "1 DIVIDED BY 0");

        var (code, output, error) = Invoke("", file);

        Assert.Equal(1, code);
        Assert.Equal("1\n", output);
        Assert.Equal(
            $"{file}:2:{Print.Length + 3}: Mark it zero! Division by zero—you're entering a world of pain.\n",
            error);
    }

    [Fact]
    public void SeveralSyntaxErrors_AreAllReported_OnePerLine()
    {
        var file = Write("x PLUS 1\n" + Print + "1\nSHUT THE FUCK UP DONNY");

        var (code, output, error) = Invoke("", file);

        Assert.Equal(1, code);
        Assert.Equal("", output);
        Assert.Equal(
            $"{file}:1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Only a call can stand alone as a statement)\n"
                + $"{file}:3:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Found 'SHUT THE FUCK UP DONNY' with no block to close)\n",
            error);
    }

    [Fact]
    public void SyntaxError_ExitsWithOne_AndRunsNothing()
    {
        var file = Write(Print + "1\nAM I WRONG THAT");

        var (code, output, error) = Invoke("", "run", file);

        Assert.Equal(1, code);
        Assert.Equal("", output);
        Assert.StartsWith($"{file}:2:", error);
    }

    [Fact]
    public void UnfinishedBlock_AtTheEndOfAFile_IsAnError()
    {
        var file = Write("AM I WRONG THAT 1 IS 1\n" + Print + "1");

        var (code, _, error) = Invoke("", file);

        Assert.Equal(1, code);
        Assert.StartsWith($"{file}:1:1: ", error);
        Assert.Contains("Missing SHUT THE FUCK UP DONNY for the block opened at line 1", error);
    }

    [Fact]
    public void UnfinishedBlockComment_AtTheEndOfAFile_IsAnError()
    {
        var file = Write("I AM THE WALRUS never closed");

        var (code, _, error) = Invoke("", file);

        Assert.Equal(1, code);
        Assert.StartsWith($"{file}:1:1: ", error);
        Assert.Contains("Missing V.I. LENIN for the comment opened at line 1", error);
    }

    [Fact]
    public void ErrorWithoutALocation_PrintsFileAndMessage()
    {
        var error = new Dudelang.Core.Diagnostics.DudeError("boom");

        Assert.Equal("f.dude: boom", CliApp.Format("f.dude", error));
        Assert.Equal("f.dude:3:4: boom", CliApp.Format("f.dude", new("boom", new(3, 4, 1))));
    }

    [Fact]
    public void MissingFile_ExitsWithTwo()
    {
        var missing = Path.Combine(_directory, "nope.dude");

        var (code, output, error) = Invoke("", missing);

        Assert.Equal(2, code);
        Assert.Equal("", output);
        Assert.Equal($"dudelang: can't find file '{missing}'\n", error);
    }

    [Theory]
    [InlineData("run")]
    [InlineData("--tokens")]
    [InlineData("--ast")]
    public void MissingFile_ExitsWithTwo_ForEveryCommand(string command)
    {
        var missing = Path.Combine(_directory, "nope.dude");

        var (code, output, error) = Invoke("", command, missing);

        Assert.Equal(2, code);
        Assert.Equal("", output);
        Assert.Equal($"dudelang: can't find file '{missing}'\n", error);
    }

    [Theory]
    [InlineData("run")]
    [InlineData("--tokens")]
    [InlineData("--ast")]
    public void FlagWithoutAFile_IsAUsageError(string command)
    {
        var (code, output, error) = Invoke("", command);

        Assert.Equal(2, code);
        Assert.Equal("", output);
        Assert.Equal(UsageText + "\n", error);
    }

    [Theory]
    [InlineData("--nonsense")]
    [InlineData("-x")]
    public void UnknownOption_IsAUsageError(string option)
    {
        var (code, _, error) = Invoke("", option, Write(Print + "1"));

        Assert.Equal(2, code);
        Assert.Equal(UsageText + "\n", error);
    }

    [Fact]
    public void TooManyArguments_IsAUsageError()
    {
        var file = Write(Print + "1");

        Assert.Equal(2, Invoke("", file, file).Code);
        Assert.Equal(2, Invoke("", "run", file, file).Code);
        Assert.Equal(2, Invoke("", "--ast", file, file).Code);
    }

    // ------------------------------------------------------------ --tokens and --ast

    [Fact]
    public void Tokens_PrintsOneTokenPerLine_ThroughEndOfInput()
    {
        var (code, output, error) = Invoke("", "--tokens", Write(Print + "42"));

        Assert.Equal(0, code);
        Assert.Equal("", error);
        Assert.Equal(
            $"1:1  Print  {Print.TrimEnd()}\n1:{Print.Length + 1}  NumberLiteral  42\n1:{Print.Length + 3}  EndOfInput  \n",
            output);
    }

    [Fact]
    public void Tokens_EscapesNewlinesInText()
    {
        var (_, output, _) = Invoke("", "--tokens", Write(Print + "\"a\\nb\""));

        Assert.Contains("StringLiteral  \"a\\nb\"", output);
    }

    [Fact]
    public void Tokens_ReportsLexErrors_WithExitOne()
    {
        var file = Write(Print + "\"open");

        var (code, output, error) = Invoke("", "--tokens", file);

        Assert.Equal(1, code);
        Assert.Contains("EndOfInput", output);
        Assert.StartsWith($"{file}:1:", error);
    }

    [Fact]
    public void Tokens_DoesNotRunTheProgram()
    {
        var (_, output, _) = Invoke("", "--tokens", Write(Print + "1"));

        Assert.DoesNotContain("\n1\n", "\n" + output);
        Assert.DoesNotMatch(@"^1\n", output);
    }

    [Fact]
    public void Ast_PrintsTheCanonicalDump()
    {
        var (code, output, error) = Invoke("", "--ast", Write(Print + "1 PLUS 2"));

        Assert.Equal(0, code);
        Assert.Equal("", error);
        Assert.Equal(Core.Parsing.AstPrinter.Print(Core.Parsing.Parser.Parse(Print + "1 PLUS 2").Program!) + "\n", output);
        Assert.StartsWith("(program", output);
    }

    [Fact]
    public void Ast_ReportsSyntaxErrors_WithExitOne()
    {
        var file = Write("AM I WRONG THAT");

        var (code, output, error) = Invoke("", "--ast", file);

        Assert.Equal(1, code);
        Assert.Equal("", output);
        Assert.StartsWith($"{file}:", error);
    }

    [Fact]
    public void Ast_OfDeepNesting_IsADiagnostic_NotACrash()
    {
        var source = Print + new string('(', 200) + "1" + new string(')', 200);

        var (code, output, error) = Invoke("", "--ast", Write(source));

        Assert.Equal(0, code);
        Assert.StartsWith("(program", output);
        Assert.Equal("", error);

        var tooDeep = Print + new string('(', 300) + "1" + new string(')', 300);
        var (failCode, _, failError) = Invoke("", "--ast", Write(tooDeep));

        Assert.Equal(1, failCode);
        Assert.Contains("Nested deeper than", failError);
    }

    // ------------------------------------------------------------ no arguments

    [Fact]
    public void NoArguments_StartsTheRepl()
    {
        var (code, output, _) = Invoke(Print + "1\n.exit\n");

        Assert.Equal(0, code);
        Assert.Equal("> 1\n> ", output);
    }
}
