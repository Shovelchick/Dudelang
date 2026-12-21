using System.Reflection;
using System.Text.RegularExpressions;
using Dudelang.Cli;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

/// <summary>
/// Keeps <c>docs/man/LANGUAGE-REFERENCE.md</c> honest (plan §5 Step 8). Every <c>dudelang</c> snippet in the
/// manual runs through <see cref="DudeRunner"/> and must give exactly the output and errors written under it,
/// and the manual must mention every message template, keyword, operator spelling, built-in, reserved word,
/// and limit the implementation has.
/// </summary>
/// <remarks>
/// A <c>dudelang</c> code block is followed, in this order, by up to three blocks that say what happens:
/// <c>input</c> (the lines the program reads), <c>output</c> (what it prints) and <c>error</c> (the
/// <c>line:column: message</c> diagnostics, one per line). At least one must follow.
/// </remarks>
public sealed partial class LanguageReferenceTests
{
    private static readonly string[] ExpectationLanguages = ["input", "output", "error"];

    private static string ManualPath => Path.Combine(AppContext.BaseDirectory, "docs", "man", "LANGUAGE-REFERENCE.md");

    private static string ManualText => ReadManual();

    private static string ReadManual() => File.ReadAllText(ManualPath).Replace("\r\n", "\n");

    /// <summary>One <c>dudelang</c> block with the blocks that describe its result.</summary>
    private sealed record Snippet(int Line, string Source, string? Input, string? Output, string? Error);

    private sealed record Block(int Line, string Language, string Text);

    private static List<Block> FencedBlocks(string manual)
    {
        var blocks = new List<Block>();
        var lines = manual.Split('\n');

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (!line.StartsWith("```", StringComparison.Ordinal))
            {
                continue;
            }

            var start = i + 1;
            var body = new List<string>();
            for (i++; i < lines.Length && !lines[i].StartsWith("```", StringComparison.Ordinal); i++)
            {
                body.Add(lines[i]);
            }

            Assert.True(i < lines.Length, $"The code block at line {start} of the manual is never closed.");
            blocks.Add(new Block(start, line[3..].Trim(), body.Count == 0 ? "" : string.Join('\n', body) + "\n"));
        }

        return blocks;
    }

    private static List<Snippet> Snippets()
    {
        var blocks = FencedBlocks(ReadManual());
        var snippets = new List<Snippet>();

        for (var i = 0; i < blocks.Count; i++)
        {
            if (blocks[i].Language != "dudelang")
            {
                continue;
            }

            string? input = null, output = null, error = null;
            var next = i + 1;
            foreach (var language in ExpectationLanguages)
            {
                if (next < blocks.Count && blocks[next].Language == language)
                {
                    var text = blocks[next].Text;
                    switch (language)
                    {
                        case "input":
                            input = text;
                            break;
                        case "output":
                            output = text;
                            break;
                        default:
                            error = text;
                            break;
                    }

                    next++;
                }
            }

            snippets.Add(new Snippet(blocks[i].Line, blocks[i].Text, input, output, error));
        }

        return snippets;
    }

    public static TheoryData<int> SnippetLines()
    {
        var data = new TheoryData<int>();
        foreach (var snippet in Snippets())
        {
            data.Add(snippet.Line);
        }

        return data;
    }

    private static string Describe(DudeError error) =>
        error.Span is { } span ? $"{span.Line}:{span.Column}: {error.Message}" : error.Message;

    // ------------------------------------------------------------ every snippet runs as written

    [Theory]
    [MemberData(nameof(SnippetLines))]
    public void Snippet_GivesTheDocumentedOutputAndErrors(int line)
    {
        var snippet = Snippets().Single(candidate => candidate.Line == line);
        Assert.True(
            snippet.Input is not null || snippet.Output is not null || snippet.Error is not null,
            $"The dudelang block at line {line} of the manual has no input, output or error block after it.");

        var output = new StringWriter { NewLine = "\n" };
        var runner = new DudeRunner(new InterpreterOptions
        {
            Output = output,
            Input = new StringReader(snippet.Input ?? ""),
        });

        var errors = new List<string>();
        try
        {
            var parsed = runner.Run(snippet.Source);
            errors.AddRange(parsed.Errors.Select(Describe));
        }
        catch (DudeRuntimeException e)
        {
            errors.Add(Describe(e.Error));
        }

        Assert.Equal(snippet.Output ?? "", output.ToString());
        Assert.Equal(snippet.Error ?? "", errors.Count == 0 ? "" : string.Join('\n', errors) + "\n");
    }

    // ------------------------------------------------------------ the syntax errors too long to show as snippets

    private const string UnprintableErrorsParagraph = "Three syntax errors have no snippet";

    /// <summary>The source of each syntax error the manual describes in words, the detail it names, and the error.</summary>
    public static TheoryData<string, string, string> UnprintableSyntaxErrors() => new()
    {
        {
            Print + "2" + new string('0', 308),
            Messages.NumberTooLargeDetail,
            "1:41: " + Messages.NumberTooLarge()
        },
        {
            Print + "1\u00A0",
            "Unexpected character U+00A0",
            "1:42: " + Messages.UnexpectedCharacter("U+00A0")
        },
        {
            Print + new string('(', 257) + "1" + new string(')', 257),
            "Nested deeper than 256 levels",
            "1:297: " + Messages.ParseDepthExceeded(DudeLimits.MaxParseDepth)
        },
    };

    [Theory]
    [MemberData(nameof(UnprintableSyntaxErrors))]
    public void SyntaxErrorsWithoutASnippet_GiveTheDetailTheManualNames(string source, string detail, string expected)
    {
        var manual = ManualText;
        var start = manual.IndexOf(UnprintableErrorsParagraph, StringComparison.Ordinal);
        Assert.True(start >= 0, $"The manual has no paragraph starting '{UnprintableErrorsParagraph}'.");
        var paragraph = manual[start..manual.IndexOf("\n\n", start, StringComparison.Ordinal)];
        Assert.Contains("`" + detail + "`", paragraph, StringComparison.Ordinal);

        var output = new StringWriter { NewLine = "\n" };
        var runner = new DudeRunner(new InterpreterOptions { Output = output, Input = TextReader.Null });
        var parsed = runner.Run(source);

        Assert.Equal([expected], parsed.Errors.Select(Describe));
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Manual_HasASubstantialNumberOfRunnableSnippets()
    {
        Assert.True(Snippets().Count >= 100, $"Only {Snippets().Count} runnable snippets found.");
    }

    // ------------------------------------------------------------ the command-line examples

    private static string SmallProgram =>
        "THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS 2 PLUS 3\n" + Print + "x\n";

    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";

    private static string FencedText(string content) => "```text\n" + content + "```";

    [Fact]
    public void ErrorOutputExample_MatchesTheCliFormat()
    {
        var source = Print + "\"This will not print\"\n" + Print + "1 IS 1 IS 1\n";
        var parsed = Parser.Parse(source);
        Assert.False(parsed.Succeeded);

        var expected = string.Concat(parsed.Errors.Select(error => CliApp.Format("bad.dude", error) + "\n"));
        Assert.Equal(
            "bad.dude:2:48: Smokey, this is not 'Nam. This is Dudelang. There are rules. (Comparisons can't be chained)\n",
            expected);
        Assert.Contains(FencedText(source), ManualText, StringComparison.Ordinal);
        Assert.Contains(FencedText(expected), ManualText, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("--tokens")]
    [InlineData("--ast")]
    public void TokensAndAstExamples_MatchWhatTheCliPrints(string flag)
    {
        var directory = Directory.CreateTempSubdirectory("dudelang-man-");
        try
        {
            var path = Path.Combine(directory.FullName, "small.dude");
            File.WriteAllText(path, SmallProgram);
            var stdout = new StringWriter { NewLine = "\n" };
            var stderr = new StringWriter { NewLine = "\n" };

            Assert.Equal(CliApp.Success, CliApp.Run([flag, path], TextReader.Null, stdout, stderr));

            Assert.Equal("", stderr.ToString());
            Assert.Contains(FencedText(SmallProgram), ManualText, StringComparison.Ordinal);
            Assert.Contains(FencedText(stdout.ToString()), ManualText, StringComparison.Ordinal);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    /// <summary>Echoes each line it hands out into a writer, so the writer ends up holding what a terminal shows.</summary>
    private sealed class EchoReader(TextReader inner, TextWriter echo) : TextReader
    {
        public override string? ReadLine()
        {
            var line = inner.ReadLine();
            if (line is not null)
            {
                echo.WriteLine(line);
            }

            return line;
        }

        public override int Peek() => inner.Peek();

        public override int Read() => inner.Read();
    }

    [Fact]
    public void ReplExample_MatchesTheTerminalTranscript()
    {
        string[] lines =
        [
            "THIS WAS A VALUED score IT REALLY TIED THE ROOM TOGETHER AS 7",
            "AM I WRONG THAT score IS 7",
            "    " + Print + "\"Strike!\"",
            "SHUT THE FUCK UP DONNY",
            Print + "score TIMES 2",
            Print + "missing",
            "AM I WRONG THAT FAR OUT",
            ".cancel",
            Print + "score",
            ".exit",
        ];

        // One writer for both streams, and an echo of every line typed, gives the terminal's view of the session.
        var terminal = new StringWriter { NewLine = "\n" };
        var input = new EchoReader(new StringReader(string.Join('\n', lines) + "\n"), terminal);

        Assert.Equal(CliApp.Success, CliApp.Run([], input, terminal, terminal));

        Assert.Contains(FencedText(terminal.ToString()), ManualText, StringComparison.Ordinal);
    }

    // ------------------------------------------------------------ nothing implemented goes unmentioned

    [Fact]
    public void EveryMessageTemplate_AppearsInTheManualWordForWord()
    {
        var manual = ManualText;
        var templates = typeof(Messages)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (field.Name, Text: (string)field.GetRawConstantValue()!))
            .ToArray();

        Assert.NotEmpty(templates);
        var missing = templates.Where(template => !manual.Contains(template.Text, StringComparison.Ordinal)).ToArray();
        Assert.True(missing.Length == 0, "Missing from the manual: " + string.Join(", ", missing.Select(m => m.Name)));
    }

    [Fact]
    public void EveryKeywordAndCommentPhrase_AppearsInTheManualInItsCanonicalSpelling()
    {
        var manual = ManualText;
        var phrases = PhraseTable.Keywords.Select(keyword => keyword.Phrase.Text)
            .Append(PhraseTable.LineComment.Text)
            .Append(PhraseTable.BlockCommentStart.Text)
            .Append(PhraseTable.BlockCommentEnd.Text);

        var missing = phrases.Where(phrase => !manual.Contains(phrase, StringComparison.Ordinal)).ToArray();
        Assert.True(missing.Length == 0, "Missing from the manual: " + string.Join("; ", missing));
    }

    [Fact]
    public void EveryTokenKind_IsUsedByARunnableSnippet_AndEveryOperatorInBothSpellings()
    {
        var tokens = Snippets()
            .SelectMany(snippet => Lexer.Tokenize(snippet.Source).Tokens)
            .ToArray();

        var unused = Enum.GetValues<TokenType>().Where(type => tokens.All(token => token.Type != type)).ToArray();
        Assert.True(unused.Length == 0, "No runnable snippet uses: " + string.Join(", ", unused));

        TokenType[] operators =
        [
            TokenType.Or, TokenType.And, TokenType.Not, TokenType.Equal, TokenType.NotEqual, TokenType.Greater,
            TokenType.Less, TokenType.GreaterOrEqual, TokenType.LessOrEqual, TokenType.Plus, TokenType.Minus,
            TokenType.Times, TokenType.Divide, TokenType.Modulo,
        ];

        foreach (var type in operators)
        {
            var spellings = tokens.Where(token => token.Type == type).Select(token => token.Text).ToArray();
            Assert.Contains(spellings, text => char.IsAsciiLetter(text[0]));
            Assert.Contains(spellings, text => !char.IsAsciiLetter(text[0]));
        }
    }

    [Fact]
    public void EveryBuiltIn_IsUsedByARunnableSnippet()
    {
        var sources = string.Join('\n', Snippets().Select(snippet => snippet.Source));

        foreach (var name in new[]
        {
            "WHITE_RUSSIAN", "BONES_OR_CLAMS", "STRANDS", "SOMETIMES_YOU_EAT_THE_BAR", "SHOMER_SHABBAS",
        })
        {
            Assert.Contains(name + "(", sources);
        }
    }

    [Fact]
    public void ReservedWordsSection_ListsExactlyTheSingleWordKeywords()
    {
        var manual = ManualText;
        var start = manual.IndexOf("### 3.5 Reserved words", StringComparison.Ordinal);
        Assert.True(start >= 0, "The manual has no '### 3.5 Reserved words' section.");

        var end = manual.IndexOf("\n#", start + 1, StringComparison.Ordinal);
        var section = manual[start..(end < 0 ? manual.Length : end)];
        var listed = section.Split('\n')
            .Where(line => line.StartsWith("| `", StringComparison.Ordinal))
            .Select(line => line.Split('`')[1])
            .ToArray();

        // IT'S is left out of the table because its apostrophe already rules it out as a name.
        var reserved = PhraseTable.Keywords
            .Where(keyword => keyword.Phrase.WordCount == 1)
            .Select(keyword => keyword.Phrase.Text)
            .Where(text => text.All(char.IsAsciiLetter));

        Assert.Equal(reserved.Order(StringComparer.Ordinal), listed.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void LimitsTable_StatesEveryDefaultLimit()
    {
        var manual = ManualText;

        Assert.Matches(new Regex($@"`MaxCallDepth`[^\n]*\| {DudeLimits.MaxCallDepth} \|"), manual);
        Assert.Matches(new Regex($@"`MaxParseDepth`[^\n]*\| {DudeLimits.MaxParseDepth} \|"), manual);
        Assert.Matches(new Regex($@"`MaxValueDepth`[^\n]*\| {DudeLimits.MaxValueDepth} \|"), manual);
        Assert.Matches(new Regex($@"`MaxDisplayElements`[^\n]*\| {DudeLimits.MaxDisplayElements:N0} \|"), manual);
        Assert.Matches(new Regex($@"`MaxStringLength`[^\n]*\| {DudeLimits.MaxStringLength:N0} \|"), manual);
    }

    [Fact]
    public void CommandLineSection_QuotesTheUsageLineAndTheExitCodes()
    {
        var manual = ManualText;

        // The usage line is internal to the CLI, so the test states it again and checks it against the real thing.
        const string usage =
            "Usage: dudelang [run] <file.dude> | dudelang --tokens <file.dude> | dudelang --ast <file.dude> | dudelang";
        var stderr = new StringWriter { NewLine = "\n" };
        Assert.Equal(CliApp.UsageError, CliApp.Run(["--bogus"], TextReader.Null, TextWriter.Null, stderr));
        Assert.Equal(usage + "\n", stderr.ToString());
        Assert.Contains(usage, manual, StringComparison.Ordinal);
        Assert.Matches(new Regex($@"\| `{CliApp.Success}` \|"), manual);
        Assert.Matches(new Regex($@"\| `{CliApp.DudelangError}` \|"), manual);
        Assert.Matches(new Regex($@"\| `{CliApp.UsageError}` \|"), manual);
    }

    [Fact]
    public void AstExample_MatchesWhatTheParserAndPrinterProduce()
    {
        const string source = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT 2 PLUS 3 TIMES 4";
        var parsed = Parser.Parse(source);
        Assert.True(parsed.Succeeded);

        var printed = AstPrinter.Print(parsed.Program);
        Assert.Equal("(program\n  (print (+ 2 (* 3 4))))", printed);
        Assert.Contains(printed + "\n```", ManualText, StringComparison.Ordinal);
    }

    [Fact]
    public void ManualIndex_LinksToEveryManualPage()
    {
        var index = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "docs", "man", "README.md"));

        Assert.Contains("(LANGUAGE-REFERENCE.md)", index, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryLinkFromTheIndexIntoTheManual_PointsAtAnAnchorThatExists()
    {
        var index = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "docs", "man", "README.md"));
        var anchors = HeadingAnchors(ManualText);

        var links = ManualLink().Matches(index).Select(match => match.Groups[1].Value).Distinct().ToArray();
        Assert.NotEmpty(links);

        var broken = links.Where(anchor => !anchors.Contains(anchor)).ToArray();
        Assert.True(broken.Length == 0, "Broken links: " + string.Join(", ", broken));
    }

    private static HashSet<string> HeadingAnchors(string manual) =>
        manual.Split('\n')
            .Where(line => line.StartsWith('#'))
            .Select(line => Slug(line.TrimStart('#').Trim()))
            .ToHashSet(StringComparer.Ordinal);

    [Fact]
    public void EveryLocalLinkInTheManual_PointsAtAnAnchorThatExists()
    {
        var manual = ManualText;
        var anchors = HeadingAnchors(manual);

        var broken = LocalLink().Matches(manual)
            .Select(match => match.Groups[1].Value)
            .Where(anchor => !anchors.Contains(anchor))
            .Distinct()
            .ToArray();

        Assert.True(broken.Length == 0, "Broken links: " + string.Join(", ", broken));
    }

    // GitHub's heading anchors: lower case, spaces to hyphens, everything but letters, digits, hyphens and underscores dropped.
    private static string Slug(string heading) =>
        new([.. heading.ToLowerInvariant().Replace(' ', '-').Where(c => char.IsLetterOrDigit(c) || c is '-' or '_')]);

    [GeneratedRegex(@"\]\(#([^)]+)\)")]
    private static partial Regex LocalLink();

    [GeneratedRegex(@"\]\(LANGUAGE-REFERENCE\.md#([^)]+)\)")]
    private static partial Regex ManualLink();
}
