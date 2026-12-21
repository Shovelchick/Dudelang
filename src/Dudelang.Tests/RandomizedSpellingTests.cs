using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

/// <summary>
/// Deterministic randomized checks (plan §5 Step 10A): every program is rewritten many times with random keyword
/// casing, curly or straight apostrophes, optional commas, extra spaces and tabs, and symbol or phrase operators. Each
/// rewrite must give the same <see cref="AstPrinter"/> output and the same results as the original.
/// </summary>
/// <remarks>
/// The seed is fixed, so every run checks the same rewrites. Set <c>DUDELANG_TEST_SEED</c> to try others; a failure
/// names its seed and the rewritten source, and setting the variable to that seed repeats it.
/// </remarks>
public sealed class RandomizedSpellingTests
{
    private const int DefaultSeed = 10_000;
    private const int RewritesPerProgram = 40;
    private const string Input = "dude\nwalter\n";

    private static readonly Dictionary<TokenType, string> Symbols = new()
    {
        [TokenType.Or] = "||",
        [TokenType.And] = "&&",
        [TokenType.Not] = "!",
        [TokenType.Equal] = "==",
        [TokenType.NotEqual] = "!=",
        [TokenType.Greater] = ">",
        [TokenType.Less] = "<",
        [TokenType.GreaterOrEqual] = ">=",
        [TokenType.LessOrEqual] = "<=",
        [TokenType.Plus] = "+",
        [TokenType.Minus] = "-",
        [TokenType.Times] = "*",
        [TokenType.Divide] = "/",
        [TokenType.Modulo] = "%",
    };

    private static readonly Dictionary<TokenType, Phrase> Phrases =
        PhraseTable.Keywords.ToDictionary(keyword => keyword.Type, keyword => keyword.Phrase);

    // Uses every keyword phrase and every operator at least once, in both spellings where there are two.
    private const string EveryPhrase = """
        THIS STORY I'M ABOUT TO UNFOLD
        THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 0
        DRAWING A LINE IN THE SAND FOR limit AS 5
        THIS WAS A VALUED items IT REALLY TIED THE ROOM TOGETHER AS OUR MOST MODESTLY PRICED RECEPTACLE [1, 2.5, "three", FAR OUT, NOSSING,]
        THIS WAS A VALUED name IT REALLY TIED THE ROOM TOGETHER AS WHERE'S THE FUCKING MONEY LEBOWSKI
        THIS IS WHAT HAPPENS WHEN YOU adder(by,)
            THIS IS WHAT HAPPENS WHEN YOU add(x)
                THROWING ROCKS TONIGHT x PLUS by
            SHUT THE FUCK UP DONNY
            THROWING ROCKS TONIGHT add
        SHUT THE FUCK UP DONNY
        THIS IS WHAT HAPPENS WHEN YOU shout(text)
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT text + "!"
            FUCK IT, LET'S GO BOWLING
        SHUT THE FUCK UP DONNY
        THIS WAS A VALUED plus2 IT REALLY TIED THE ROOM TOGETHER AS adder(2)
        NEW SHIT HAS COME TO LIGHT FOR n IT'S YOUR ROLL plus2(n)
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT IT'S YOUR ROLL (adder(10))(n) TIMES 3 MINUS - 4 DIVIDED BY 2 MODULO 3
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT 7 * 3 / 2 % 4 - -1
        KEEP ROLLING WHILE n DRAWS LESS WATER THAN limit TIMES 2
            NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
            AM I WRONG THAT n MODULO 2 IS 0 AND ALSO DUDE NOT n IS 6
                NEXT FRAME
            HAS IT EVER OCCURRED TO YOU MAN THAT n AT LEAST DRAWS AS MUCH WATER AS 9 OR MAYBE n IS NOT n
                OVER THE LINE
            ALL RIGHT, PLAN B
                SLIP n UNDER MY DOOR items
            SHUT THE FUCK UP DONNY
        SHUT THE FUCK UP DONNY
        FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER item IN items
            AM I WRONG THAT item IS FAR OUT OR MAYBE item IS NOSSING
                shout(WHITE_RUSSIAN(item))
            HAS IT EVER OCCURRED TO YOU MAN THAT STRANDS(WHITE_RUSSIAN(item)) DRAWS MORE WATER THAN 2 AND ALSO DUDE STRANDS(WHITE_RUSSIAN(item)) AT MOST DRAWS AS MUCH WATER AS 7
                I'LL TELL YOU WHAT I'M BLATHERING ABOUT "mid " PLUS item
            SHUT THE FUCK UP DONNY
        SHUT THE FUCK UP DONNY
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT n > 1 && n < 100 || !(n >= 3) && n <= 4 && n == n && n != 0
        NEW SHIT HAS COME TO LIGHT FOR items[0] IT'S BONES_OR_CLAMS("41") PLUS 1
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT items
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT STRANDS(items) PLUS STRANDS(name) PLUS STRANDS(WHERE'S THE FUCKING MONEY LEBOWSKI)
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT SOMETIMES_YOU_EAT_THE_BAR(1, 6)
        SHOMER_SHABBAS(1)
        NOTHING IS FUCKED HERE
            THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES n IS 9
            YOU'RE ENTERING A WORLD OF PAIN [name, n]
        THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS e
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT "caught " PLUS e
        SHUT THE FUCK UP DONNY
        NOTHING IS FUCKED HERE
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT 1 DIVIDED BY 0
        THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS e
            I'LL TELL YOU WHAT I'M BLATHERING ABOUT e
        SHUT THE FUCK UP DONNY
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT name[0] PLUS [NOT FAR OUT, -n, (1 PLUS 2) TIMES 3]
        WELP, THAT ABOUT DOES HER
        """;

    // A program that stops with a runtime error: the message must not change either.
    private const string EndsInAnError = """
        THIS WAS A VALUED xs IT REALLY TIED THE ROOM TOGETHER AS [1, 2]
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT xs[0] IS NOT xs[1]
        I'LL TELL YOU WHAT I'M BLATHERING ABOUT xs PLUS 1
        """;

    public static TheoryData<string> Programs()
    {
        var data = new TheoryData<string> { "every phrase", "ends in an error" };
        foreach (var file in Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory, "examples"), "*.dude").Order(StringComparer.Ordinal))
        {
            data.Add(Path.GetFileName(file));
        }

        return data;
    }

    private static string Source(string name) => name switch
    {
        "every phrase" => EveryPhrase,
        "ends in an error" => EndsInAnError,
        _ => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "examples", name)),
    };

    private static int BaseSeed =>
        int.TryParse(Environment.GetEnvironmentVariable("DUDELANG_TEST_SEED"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed)
            ? seed
            : DefaultSeed;

    [Theory]
    [MemberData(nameof(Programs))]
    public void Rewrites_GiveTheSameTreeAndResults(string program)
    {
        var original = Source(program);
        var expectedTree = Tree(original);
        var expectedResult = Result(original);
        Assert.DoesNotContain("syntax:", expectedResult, StringComparison.Ordinal);

        for (var seed = BaseSeed; seed < BaseSeed + RewritesPerProgram; seed++)
        {
            var rewritten = Rewrite(original, new Random(seed));
            var context = $"Seed {seed} (set DUDELANG_TEST_SEED={seed} to start there) gave this source:\n{rewritten}";

            Assert.True(expectedTree == Tree(rewritten), "The AST changed. " + context);
            Assert.True(expectedResult == Result(rewritten), "The result changed. " + context);
        }
    }

    // The rewrite must actually change things, or the test above proves nothing.
    [Fact]
    public void Rewrite_ChangesCaseApostrophesSpacingAndOperators()
    {
        var rewrites = Enumerable.Range(DefaultSeed, 20).Select(seed => Rewrite(EveryPhrase, new Random(seed))).ToList();

        Assert.All(rewrites, rewrite => Assert.NotEqual(EveryPhrase, rewrite));
        Assert.Contains(rewrites, rewrite => rewrite.Contains('\u2019', StringComparison.Ordinal));
        Assert.Contains(rewrites, rewrite => rewrite.Contains('\u2018', StringComparison.Ordinal));
        Assert.Contains(rewrites, rewrite => rewrite.Contains('\t', StringComparison.Ordinal));
        Assert.All(rewrites, rewrite => Assert.DoesNotContain("SHUT THE FUCK UP DONNY", rewrite, StringComparison.Ordinal));
        Assert.Contains(rewrites, rewrite => Regex.IsMatch(rewrite, @"(?i)ALL[ \t]*,[ \t]*RIGHT|RIGHT[ \t]*,[ \t]*PLAN"));
        Assert.Contains(rewrites, rewrite => Regex.IsMatch(rewrite, @"(?i)RIGHT[ \t]+PLAN"));
        Assert.Contains(rewrites, rewrite => !rewrite.Contains(" + ", StringComparison.Ordinal));
        Assert.Contains(rewrites, rewrite => rewrite.Contains(" + ", StringComparison.Ordinal) && rewrite.Contains(" - ", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------ helpers

    private static string Tree(string source) => DudeRunner.OnLargeStack(() =>
    {
        var parsed = Parser.Parse(source);
        return parsed.Succeeded
            ? AstPrinter.Print(parsed.Program)
            : "syntax: " + string.Join('\n', parsed.Errors.Select(error => error.Message));
    });

    // Output, then the message of a runtime error. Locations are left out because spacing moves columns, and
    // blank lines and comments are dropped by the rewrite, which moves lines.
    private static string Result(string source)
    {
        var output = new StringWriter { NewLine = "\n" };
        var runner = new DudeRunner(new InterpreterOptions
        {
            Output = output,
            Input = new StringReader(Input),
            Random = new Random(7),
            Sleep = _ => { },
        });

        try
        {
            var parsed = runner.Run(source);
            foreach (var error in parsed.Errors)
            {
                output.WriteLine("syntax: " + error.Message);
            }
        }
        catch (DudeRuntimeException e)
        {
            output.WriteLine("error: " + e.Message);
        }

        return output.ToString();
    }

    /// <summary>
    /// Writes <paramref name="source"/> again token by token: keywords in random case with random apostrophes,
    /// optional commas and gaps, operators as phrase or symbol, and random spaces and tabs between tokens.
    /// Names, literals and brackets stay as written; comments and blank lines are dropped.
    /// </summary>
    internal static string Rewrite(string source, Random random)
    {
        var lexed = Lexer.Tokenize(source);
        Assert.Empty(lexed.Errors);

        var text = new StringBuilder();
        var lineStart = true;
        foreach (var token in lexed.Tokens)
        {
            switch (token.Type)
            {
                case TokenType.EndOfInput:
                    break;
                case TokenType.Newline:
                    text.Append(Gap(random, 0)).Append('\n');
                    lineStart = true;
                    break;
                default:
                    text.Append(Gap(random, lineStart ? 0 : 1)).Append(Spell(token, random));
                    lineStart = false;
                    break;
            }
        }

        return text.ToString();
    }

    private static string Spell(Token token, Random random)
    {
        if (Symbols.TryGetValue(token.Type, out var symbol) && random.Next(2) == 0)
        {
            return symbol;
        }

        return Phrases.TryGetValue(token.Type, out var phrase) ? Spell(phrase, random) : token.Text;
    }

    private static string Spell(Phrase phrase, Random random)
    {
        var text = new StringBuilder();
        var words = phrase.Text.Split(' ');
        for (var i = 0; i < words.Length; i++)
        {
            var word = words[i];
            var commaAfter = word.EndsWith(',');
            foreach (var c in commaAfter ? word[..^1] : word)
            {
                text.Append(c switch
                {
                    '\'' => "'\u2019\u2018"[random.Next(3)],
                    _ when random.Next(2) == 0 => char.ToLowerInvariant(c),
                    _ => c,
                });
            }

            if (i == words.Length - 1)
            {
                break;
            }

            // The gap between words can't be empty, but a comma alone is enough.
            if (commaAfter && random.Next(2) == 0)
            {
                text.Append(Gap(random, 0)).Append(',').Append(Gap(random, 0));
            }
            else
            {
                text.Append(Gap(random, 1));
            }
        }

        return text.ToString();
    }

    private static string Gap(Random random, int least)
    {
        var length = random.Next(least, least + 4);
        var gap = new char[length];
        for (var i = 0; i < length; i++)
        {
            gap[i] = random.Next(3) == 0 ? '\t' : ' ';
        }

        return new string(gap);
    }
}
