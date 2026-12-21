using System.Text;
using Dudelang.Cli;

namespace Dudelang.Tests;

/// <summary>
/// Source files as different platforms and editors save them (plan §5 Step 10A): LF, CRLF and CR line endings, and
/// UTF-8 with and without a byte order mark. The same program must give the same results and the same locations.
/// </summary>
public sealed class LineEndingTests : IDisposable
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";

    // Curly quotes and apostrophes, a non-ASCII letter and an emoji (two UTF-16 code units), across several lines.
    private static readonly string[] ProgramLines =
    [
        "THIS STORY I\u2019M ABOUT TO UNFOLD",
        "DONNY: a comment",
        "THIS WAS A VALUED greeting IT REALLY TIED THE ROOM TOGETHER AS \u201CEl Duderino \u00E9 \U0001F3B3\u201D",
        "I AM THE WALRUS",
        "a block comment",
        "V.I. LENIN",
        "AM I WRONG THAT STRANDS(greeting) IS 16",
        "    I\u2019LL TELL YOU WHAT I\u2019M BLATHERING ABOUT greeting",
        "SHUT THE FUCK UP DONNY",
        Print + "[1,",
        "    2]",
        "",
        Print + "x",
    ];

    private const string ExpectedOutput = "El Duderino \u00E9 \U0001F3B3\n[1, 2]\n";

    private readonly string _directory = Directory.CreateTempSubdirectory("dudelang-lines-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    public static TheoryData<string, bool> Encodings => new()
    {
        { "\n", false },
        { "\n", true },
        { "\r\n", false },
        { "\r\n", true },
        { "\r", false },
        { "\r", true },
    };

    private string Write(string newline, bool byteOrderMark, IEnumerable<string> lines)
    {
        var path = Path.Combine(_directory, $"{Guid.NewGuid():N}.dude");
        File.WriteAllText(path, string.Join(newline, lines), new UTF8Encoding(byteOrderMark));
        Assert.Equal(byteOrderMark, File.ReadAllBytes(path).AsSpan().StartsWith((byte[])[0xEF, 0xBB, 0xBF]));
        return path;
    }

    private static (int Code, string Out, string Err) Invoke(params string[] args)
    {
        var stdout = new StringWriter { NewLine = "\n" };
        var stderr = new StringWriter { NewLine = "\n" };
        var code = CliApp.Run(args, TextReader.Null, stdout, stderr);
        return (code, stdout.ToString(), stderr.ToString());
    }

    [Theory]
    [MemberData(nameof(Encodings))]
    public void Run_GivesTheSameOutputAndErrorLocation(string newline, bool byteOrderMark)
    {
        var file = Write(newline, byteOrderMark, ProgramLines);

        var (code, output, error) = Invoke("run", file);

        Assert.Equal(1, code);
        Assert.Equal(ExpectedOutput, output);
        Assert.Equal($"{file}:13:{Print.Length + 1}: Were you listening to the Dude's story, Donny? 'x' has no frame of reference.\n", error);
    }

    [Theory]
    [MemberData(nameof(Encodings))]
    public void SyntaxErrors_HaveTheSameLocations(string newline, bool byteOrderMark)
    {
        var file = Write(newline, byteOrderMark, ["DONNY: first", "", Print + "1 PLUS", Print + "\u201Cunfinished"]);

        var (code, _, error) = Invoke("run", file);

        Assert.Equal(1, code);
        Assert.Equal(
            $"{file}:4:{Print.Length + 1}: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Missing closing quote for this string)\n",
            error);
    }

    // The byte order mark is not a character of the program, so the first statement starts at column 1.
    [Theory]
    [MemberData(nameof(Encodings))]
    public void FirstLineErrors_StartAtColumnOne(string newline, bool byteOrderMark)
    {
        var file = Write(newline, byteOrderMark, ["x(1)", Print + "1"]);

        var (_, _, error) = Invoke("run", file);

        Assert.Equal($"{file}:1:1: Were you listening to the Dude's story, Donny? 'x' has no frame of reference.\n", error);
    }

    [Theory]
    [MemberData(nameof(Encodings))]
    public void Ast_IsTheSame(string newline, bool byteOrderMark)
    {
        var expected = Invoke("--ast", Write("\n", false, ProgramLines[..^1])).Out;

        var (code, output, _) = Invoke("--ast", Write(newline, byteOrderMark, ProgramLines[..^1]));

        Assert.Equal(0, code);
        Assert.Equal(expected, output);
    }

    [Theory]
    [MemberData(nameof(Encodings))]
    public void Tokens_HaveTheSamePositions(string newline, bool byteOrderMark)
    {
        static IEnumerable<string> Positions(string dump) =>
            dump.TrimEnd('\n').Split('\n').Select(line => string.Join("  ", line.Split("  ")[..2]));

        var expected = Invoke("--tokens", Write("\n", false, ProgramLines)).Out;

        var (code, output, _) = Invoke("--tokens", Write(newline, byteOrderMark, ProgramLines));

        Assert.Equal(0, code);
        Assert.Equal(Positions(expected), Positions(output));
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void Repl_AcceptsEitherLineEnding(string newline)
    {
        var stdout = new StringWriter { NewLine = "\n" };
        var stderr = new StringWriter { NewLine = "\n" };
        string[] lines = ["AM I WRONG THAT FAR OUT", Print + "\"yes\"", "SHUT THE FUCK UP DONNY", "WELP, THAT ABOUT DOES HER"];

        var code = new Repl(new StringReader(string.Join(newline, lines) + newline), stdout, stderr).Run();

        Assert.Equal(0, code);
        Assert.Equal("> ... > ... > yes\n> ", stdout.ToString());
        Assert.Equal("", stderr.ToString());
    }
}
