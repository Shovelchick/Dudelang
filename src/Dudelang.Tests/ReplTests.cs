using Dudelang.Cli;

namespace Dudelang.Tests;

/// <summary>The REPL driven through readers and writers (plan §4 Detail 6).</summary>
public class ReplTests
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string If = "AM I WRONG THAT ";
    private const string End = "SHUT THE FUCK UP DONNY";
    private const string Quit = "WELP, THAT ABOUT DOES HER";
    private const string P = "> ";
    private const string C = "... > ";

    private static string Var(string name, string value) => $"THIS WAS A VALUED {name} IT REALLY TIED THE ROOM TOGETHER AS {value}";

    private static (int Code, string Out, string Err) Session(params string[] lines)
    {
        var stdout = new StringWriter { NewLine = "\n" };
        var stderr = new StringWriter { NewLine = "\n" };
        var input = new StringReader(string.Concat(lines.Select(l => l + "\n")));
        var code = new Repl(input, stdout, stderr).Run();
        return (code, stdout.ToString(), stderr.ToString());
    }

    // ------------------------------------------------------------ complete, incomplete, invalid

    [Fact]
    public void SingleLine_RunsAtOnce()
    {
        var (code, output, error) = Session(Print + "1 PLUS 1", ".exit");

        Assert.Equal(0, code);
        Assert.Equal($"{P}2\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void MultiLineBlock_PromptsForMore_ThenRuns()
    {
        var (_, output, error) = Session(If + "1 IS 1", Print + "\"yes\"", End, ".exit");

        Assert.Equal($"{P}{C}{C}yes\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void NestedBlocks_WaitForEveryEnd()
    {
        var (_, output, _) = Session(If + "1 IS 1", If + "2 IS 2", Print + "\"deep\"", End, End, ".exit");

        Assert.Equal($"{P}{C}{C}{C}{C}deep\n{P}", output);
    }

    [Fact]
    public void BlankLines_AtThePrompt_AreIgnored()
    {
        var (_, output, error) = Session("", "   ", ".exit");

        Assert.Equal($"{P}{P}{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void KeywordsInsideAString_AreNotBlockOpeners()
    {
        var (_, output, _) = Session(Print + "\"" + If + "\"", ".exit");

        Assert.Equal($"{P}{If}\n{P}", output);
    }

    [Fact]
    public void KeywordsInsideALineComment_AreNotBlockOpeners()
    {
        var (_, output, error) = Session("DONNY: " + If + "1 IS 1", Print + "1", ".exit");

        Assert.Equal($"{P}{P}1\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void BlockComment_AcrossLines_KeepsAsking()
    {
        var (_, output, error) = Session("I AM THE WALRUS " + If, "still a comment", "V.I. LENIN " + Print + "7", ".exit");

        Assert.Equal($"{P}{C}{C}7\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void OpenBracket_KeepsAsking()
    {
        var (_, output, _) = Session(Print + "[1, 2,", "3]", ".exit");

        Assert.Equal($"{P}{C}[1, 2, 3]\n{P}", output);
    }

    [Fact]
    public void IfWithNoCondition_IsInvalid_NotIncomplete()
    {
        var (_, output, error) = Session(If.TrimEnd(), ".exit");

        Assert.Equal($"{P}{P}", output);
        Assert.StartsWith("<repl>:1:", error);
    }

    [Fact]
    public void MismatchedBrackets_AreInvalid()
    {
        var (_, output, error) = Session(Print + "[1, 2)", ".exit");

        Assert.Equal($"{P}{P}", output);
        Assert.StartsWith("<repl>:1:", error);
    }

    [Fact]
    public void MismatchedBrackets_InsideAnOpenBlock_AreInvalidAtOnce()
    {
        // The error is reported on the line that has it, not when the block is closed, and the whole
        // submission is dropped, so the terminator that follows has nothing to close.
        var (_, output, error) = Session(If + "1 IS 1", Print + "[1, 2)", End, Print + "5", ".exit");

        Assert.Equal($"{P}{C}{P}{P}5\n{P}", output);
        Assert.Equal(
            $"<repl>:2:{Print.Length + 6}: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected ']' to close the '[' opened at line 2, but found ')')\n"
                + "<repl>:1:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Found 'SHUT THE FUCK UP DONNY' with no block to close)\n",
            error);
    }

    // The entry was still open, so only the real mistake is reported, not the missing terminator.
    [Fact]
    public void SyntaxError_InsideAnOpenBlock_IsReportedWithoutTheMissingTerminator()
    {
        var (_, output, error) = Session(If + "FAR OUT", "print x", Print + "5", ".exit");

        Assert.Equal($"{P}{C}{P}5\n{P}", output);
        Assert.Equal(
            "<repl>:2:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a statement, but found 'print')\n",
            error);
    }

    [Fact]
    public void IfWithNoCondition_IsReportedWithoutTheMissingTerminator()
    {
        var (_, _, error) = Session(If.TrimEnd(), ".exit");

        Assert.Equal(
            "<repl>:1:16: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a value, but found the end of the line)\n",
            error);
    }

    [Fact]
    public void SyntaxError_InsideNestedOpenBlocks_IsReportedWithoutTheMissingTerminator()
    {
        var (_, _, error) = Session("KEEP ROLLING WHILE FAR OUT", If + "FAR OUT", "x PLUS 1");

        Assert.Equal(
            "<repl>:3:1: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Only a call can stand alone as a statement)\n",
            error);
    }

    [Theory]
    [InlineData(Print + "(1 PLUS @", "<repl>:1:49: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Unexpected character '@')\n")]
    [InlineData(Print + "[1, @", "<repl>:1:45: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Unexpected character '@')\n")]
    public void LexicalError_InsideAnOpenBracket_IsReportedWithoutTheMissingCloser(string line, string expected)
    {
        var (_, _, error) = Session(line, ".exit");

        Assert.Equal(expected, error);
    }

    [Fact]
    public void ParserError_InsideAnOpenBracket_IsReportedWithoutTheMissingCloser()
    {
        var (_, output, error) = Session(Print + "[1,", "2 PLUS PLUS", ".exit");

        Assert.Equal($"{P}{C}{P}", output);
        Assert.Equal(
            "<repl>:2:8: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Expected a value, but found 'PLUS')\n",
            error);
    }

    [Fact]
    public void OpenBracket_InsideAnOpenBlock_KeepsAsking()
    {
        var (_, output, error) = Session(If + "1 IS 1", Print + "(1 PLUS", "2)", End, ".exit");

        Assert.Equal($"{P}{C}{C}{C}3\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void InvalidInput_IsDropped_AndTheSessionContinues()
    {
        var (_, output, error) = Session(Print + "[1, 2)", Print + "5", ".exit");

        Assert.Equal($"{P}{P}5\n{P}", output);
        Assert.Single(error.TrimEnd('\n').Split('\n'));
    }

    // ------------------------------------------------------------ session state

    [Fact]
    public void Names_PersistAcrossSubmissions()
    {
        var (_, output, error) = Session(Var("x", "41"), Print + "x PLUS 1", ".exit");

        Assert.Equal($"{P}{P}42\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Functions_PersistAcrossSubmissions()
    {
        var (_, output, error) = Session(
            Var("base", "10"),
            "THIS IS WHAT HAPPENS WHEN YOU add(n)",
            "THROWING ROCKS TONIGHT base PLUS n",
            End,
            Print + "add(5)",
            ".exit");

        Assert.Equal($"{P}{P}{C}{C}{P}15\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Redeclaring_ANameFromAnEarlierSubmission_IsARuntimeError()
    {
        var (_, output, error) = Session(Var("x", "1"), Var("x", "2"), Print + "x", ".exit");

        Assert.Equal($"{P}{P}{P}1\n{P}", output);
        Assert.Equal(
            "<repl>:1:19: That's just, like, your opinion, man. 'x' is already declared in this scope.\n",
            error);
    }

    [Fact]
    public void RuntimeError_PrintsAndTheSessionContinues()
    {
        var (code, output, error) = Session(Print + "missing", Print + "3", ".exit");

        Assert.Equal(0, code);
        Assert.Equal($"{P}{P}3\n{P}", output);
        Assert.Equal(
            $"<repl>:1:{Print.Length + 1}: Were you listening to the Dude's story, Donny? 'missing' has no frame of reference.\n",
            error);
    }

    [Fact]
    public void ReadingInput_TakesTheNextLineOfTheSession()
    {
        // The program and the session read the same input, so the line after the read is the value.
        var (_, output, error) = Session(
            Var("x", "WHERE'S THE FUCKING MONEY LEBOWSKI"),
            ".exit is just text here",
            Print + "x",
            ".exit");

        Assert.Equal($"{P}{P}.exit is just text here\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void SideEffects_BeforeAnError_Stay()
    {
        var (_, output, error) = Session(
            Var("x", "1"),
            If + "1 IS 1",
            "NEW SHIT HAS COME TO LIGHT FOR x IT'S 2",
            Print + "\"seen\"",
            Print + "missing",
            End,
            Print + "x",
            ".exit");

        // The fourth line fails, but the assignment and the print before it already happened.
        Assert.Equal($"{P}{P}{C}{C}{C}{C}seen\n{P}2\n{P}", output);
        Assert.StartsWith("<repl>:4:", error);
    }

    [Fact]
    public void ErrorInsideAnOpenBlock_LeavesNoPendingBuffer()
    {
        var (_, output, error) = Session(If + "1 IS 1", Print + "missing", End, Print + "9", ".exit");

        Assert.Equal($"{P}{C}{C}{P}9\n{P}", output);
        Assert.StartsWith("<repl>:2:", error);
    }

    // ------------------------------------------------------------ commands

    [Fact]
    public void Cancel_DiscardsThePendingSubmission_KeepingTheSession()
    {
        var (_, output, error) = Session(Var("x", "5"), If + "1 IS 1", ".cancel", Print + "x", ".exit");

        Assert.Equal($"{P}{P}{C}{P}5\n{P}", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Cancel_WithNothingPending_Does_Nothing()
    {
        var (_, output, _) = Session(".cancel", ".exit");

        Assert.Equal($"{P}{P}", output);
    }

    [Theory]
    [InlineData(".exit")]
    [InlineData(Quit)]
    public void QuitCommand_EndsTheSession(string command)
    {
        var (code, output, _) = Session(command, Print + "1");

        Assert.Equal(0, code);
        Assert.Equal(P, output);
    }

    [Theory]
    [InlineData(".exit")]
    [InlineData(Quit)]
    public void QuitCommand_EndsTheSession_EvenMidSubmission(string command)
    {
        var (code, output, error) = Session(If + "1 IS 1", command, Print + "1");

        Assert.Equal(0, code);
        Assert.Equal($"{P}{C}", output);
        Assert.Equal("", error);
    }

    // Any spelling the language accepts for the end bookend quits, as the owner decided in the Step 6 review.
    [Theory]
    [InlineData("welp, that about does her")]
    [InlineData("WELP THAT ABOUT DOES HER")]
    [InlineData("WELP ,THAT ABOUT DOES HER")]
    [InlineData("  WELP,   THAT \t ABOUT DOES HER  ")]
    [InlineData("WELP, THAT ABOUT DOES HER DONNY: see you")]
    [InlineData("I AM THE WALRUS bye V.I. LENIN WELP, THAT ABOUT DOES HER")]
    public void QuitPhrase_InAnyAcceptedSpelling_EndsTheSession(string line)
    {
        var (code, output, error) = Session(If + "1 IS 1", line, Print + "1");

        Assert.Equal(0, code);
        Assert.Equal($"{P}{C}", output);
        Assert.Equal("", error);
    }

    [Theory]
    [InlineData("WELP,, THAT ABOUT DOES HER")]
    [InlineData("WELP, THAT ABOUT DOES HER NOW")]
    [InlineData(Print + "1 " + Quit)]
    public void QuitPhrase_WithAnythingElseOnTheLine_IsNotACommand(string line)
    {
        var (_, output, error) = Session(line, Print + "2", ".exit");

        Assert.EndsWith($"{P}2\n{P}", output);
        Assert.StartsWith("<repl>:1:", error);
    }

    [Fact]
    public void Commands_AreOnlyWholeLines()
    {
        var (_, output, error) = Session(Print + "\".exit\"", ".exit now", ".exit");

        Assert.Equal($"{P}.exit\n{P}{P}", output);
        Assert.StartsWith("<repl>:1:", error);
    }

    // ------------------------------------------------------------ end of input

    [Fact]
    public void EndOfInput_AtThePrompt_ExitsQuietly()
    {
        var (code, output, error) = Session();

        Assert.Equal(0, code);
        Assert.Equal($"{P}\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void EndOfInput_WithAPendingBlock_IsReportedLikeTheEndOfAFile()
    {
        var (code, output, error) = Session(If + "1 IS 1", Print + "1");

        Assert.Equal(0, code);
        Assert.Equal($"{P}{C}{C}\n", output);
        Assert.StartsWith("<repl>:1:1: ", error);
        Assert.Contains("Missing SHUT THE FUCK UP DONNY for the block opened at line 1", error);
    }

    [Fact]
    public void EndOfInput_InsideABlockComment_IsReported()
    {
        var (code, _, error) = Session("I AM THE WALRUS never closed");

        Assert.Equal(0, code);
        Assert.Contains("Missing V.I. LENIN for the comment opened at line 1", error);
    }
}
