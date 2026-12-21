using System.Globalization;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using static Dudelang.Tests.TestCultures;

namespace Dudelang.Tests;

public class LexerTests
{
    // Curly quotes are written as escapes so an editor can't silently change them.
    private const string LeftSingle = "\u2018";
    private const string RightSingle = "\u2019";
    private const string LeftDouble = "\u201C";
    private const string RightDouble = "\u201D";

    public static TheoryData<string> Cultures => TestCultures.All;

    // Typed out from plan §3, not read from PhraseTable, so a typo in either place fails a test.
    public static TheoryData<string, TokenType> KeywordPhrases => new()
    {
        { "THIS STORY I'M ABOUT TO UNFOLD", TokenType.ProgramStart },
        { "WELP, THAT ABOUT DOES HER", TokenType.ProgramEnd },
        { "THIS WAS A VALUED", TokenType.DeclareVariable },
        { "IT REALLY TIED THE ROOM TOGETHER AS", TokenType.VariableValue },
        { "DRAWING A LINE IN THE SAND FOR", TokenType.DeclareConstant },
        { "AS", TokenType.As },
        { "NEW SHIT HAS COME TO LIGHT FOR", TokenType.Reassign },
        { "IT'S", TokenType.ItsSeparator },
        { "I'LL TELL YOU WHAT I'M BLATHERING ABOUT", TokenType.Print },
        { "WHERE'S THE FUCKING MONEY LEBOWSKI", TokenType.ReadLine },
        { "AM I WRONG THAT", TokenType.If },
        { "HAS IT EVER OCCURRED TO YOU MAN THAT", TokenType.ElseIf },
        { "ALL RIGHT, PLAN B", TokenType.Else },
        { "KEEP ROLLING WHILE", TokenType.While },
        { "FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER", TokenType.ForEach },
        { "IN", TokenType.In },
        { "OVER THE LINE", TokenType.Break },
        { "NEXT FRAME", TokenType.Continue },
        { "THIS IS WHAT HAPPENS WHEN YOU", TokenType.DefineFunction },
        { "IT'S YOUR ROLL", TokenType.ItsYourRoll },
        { "THROWING ROCKS TONIGHT", TokenType.ReturnValue },
        { "FUCK IT, LET'S GO BOWLING", TokenType.ReturnVoid },
        { "NOTHING IS FUCKED HERE", TokenType.Try },
        { "THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS", TokenType.Catch },
        { "YOU'RE ENTERING A WORLD OF PAIN", TokenType.Throw },
        { "THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES", TokenType.Assert },
        { "SLIP", TokenType.Append },
        { "UNDER MY DOOR", TokenType.AppendTarget },
        { "SHUT THE FUCK UP DONNY", TokenType.BlockEnd },
        { "FAR OUT", TokenType.True },
        { "BUMMER", TokenType.False },
        { "NOSSING", TokenType.Null },
        { "OUR MOST MODESTLY PRICED RECEPTACLE", TokenType.ListPrefix },
        { "OR MAYBE", TokenType.Or },
        { "AND ALSO DUDE", TokenType.And },
        { "NOT", TokenType.Not },
        { "IS", TokenType.Equal },
        { "IS NOT", TokenType.NotEqual },
        { "DRAWS MORE WATER THAN", TokenType.Greater },
        { "DRAWS LESS WATER THAN", TokenType.Less },
        { "AT LEAST DRAWS AS MUCH WATER AS", TokenType.GreaterOrEqual },
        { "AT MOST DRAWS AS MUCH WATER AS", TokenType.LessOrEqual },
        { "PLUS", TokenType.Plus },
        { "MINUS", TokenType.Minus },
        { "TIMES", TokenType.Times },
        { "DIVIDED BY", TokenType.Divide },
        { "MODULO", TokenType.Modulo },
    };

    private static string Theme(string detail) => $"Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})";

    /// <summary>The tokens of source that must lex cleanly, without the end-of-input token.</summary>
    private static Token[] Lex(string source)
    {
        var result = Lexer.Tokenize(source);

        Assert.Empty(result.Errors);
        Assert.False(result.IsIncomplete);
        return WithoutEnd(result);
    }

    private static Token[] WithoutEnd(LexResult result)
    {
        Assert.Equal(TokenType.EndOfInput, result.Tokens[^1].Type);
        return [.. result.Tokens.SkipLast(1)];
    }

    private static TokenType[] Types(string source) => [.. Lex(source).Select(token => token.Type)];

    /// <summary>Types, but with each identifier shown by name, for checking where words were split.</summary>
    private static string Outline(string source) =>
        string.Join(' ', Lex(source).Select(token => token.Type == TokenType.Identifier ? token.Text : $"<{token.Type}>"));

    private static string StringValue(string source)
    {
        var token = Assert.Single(Lex(source));
        Assert.Equal(TokenType.StringLiteral, token.Type);
        Assert.Equal(source, token.Text);
        return token.StringValue!;
    }

    private static LexResult AssertOnlyError(string source, string detail, int line, int column, int length)
    {
        var result = Lexer.Tokenize(source);

        var error = Assert.Single(result.Errors);
        Assert.Equal(Theme(detail), error.Message);
        Assert.Equal(new SourceSpan(line, column, length), error.Span);
        return result;
    }

    // ------------------------------------------------------------------ keywords

    [Fact]
    public void KeywordPhrases_CoverTheWholeTable()
    {
        Assert.Equal(
            KeywordPhrases.Select(row => row.Data.Item1).Order(StringComparer.Ordinal),
            PhraseTable.Keywords.Select(keyword => keyword.Phrase.Text).Order(StringComparer.Ordinal));
    }

    [Theory]
    [MemberData(nameof(KeywordPhrases))]
    public void Keyword_IsOneTokenSpanningThePhrase(string phrase, TokenType type)
    {
        var token = Assert.Single(Lex(phrase));

        Assert.Equal(new Token(type, phrase, new SourceSpan(1, 1, phrase.Length)), token);
    }

    [Theory]
    [MemberData(nameof(KeywordPhrases))]
    public void Keyword_AllowsExtraSpacesTabsAndCurlyApostrophes(string phrase, TokenType type)
    {
        Assert.Equal([type], Types(phrase.Replace(" ", " \t  ", StringComparison.Ordinal)));
        Assert.Equal([type], Types(phrase.Replace("'", RightSingle, StringComparison.Ordinal)));
        Assert.Equal([type], Types(phrase.Replace("'", LeftSingle, StringComparison.Ordinal)));
    }

    [Theory]
    [MemberData(nameof(KeywordPhrases))]
    public void Keyword_NeedsAWordBoundaryAfterIt(string phrase, TokenType type)
    {
        Assert.DoesNotContain(type, Lexer.Tokenize(phrase + "X").Tokens.Select(token => token.Type));
        Assert.DoesNotContain(type, Lexer.Tokenize(phrase + "_").Tokens.Select(token => token.Type));
        Assert.DoesNotContain(type, Lexer.Tokenize(phrase + "1").Tokens.Select(token => token.Type));
        Assert.Equal(type, Lexer.Tokenize(phrase + "(").Tokens[0].Type);
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Keywords_MatchInAnyCase_InEveryCulture(string culture)
    {
        InCulture(culture, () =>
        {
            foreach (var (phrase, type) in KeywordPhrases.Select(row => row.Data))
            {
                var mixed = string.Concat(phrase.Select((c, i) => i % 2 == 0 ? char.ToLowerInvariant(c) : c));

                Assert.Equal([type], Types(phrase.ToLowerInvariant()));
                Assert.Equal([type], Types(mixed));
            }
        });
    }

    [Fact]
    public void Keywords_UnderTurkishCasing_StillMatchAsciiOnly()
    {
        InCulture("tr-TR", () =>
        {
            // Proves the culture is active: a culture-sensitive comparison would get this wrong.
            Assert.NotEqual("IS", "is".ToUpper(CultureInfo.CurrentCulture));

            Assert.Equal([TokenType.Equal], Types("is"));
            Assert.Equal([TokenType.In], Types("in"));
            Assert.DoesNotContain(TokenType.Equal, Lexer.Tokenize("\u0130S").Tokens.Select(token => token.Type));
            Assert.DoesNotContain(TokenType.Equal, Lexer.Tokenize("\u0131s").Tokens.Select(token => token.Type));
        });
    }

    [Theory]
    [InlineData("I\u017F")]
    [InlineData("NO\u017F\u017FING")]
    [InlineData("\u212AEEP ROLLING WHILE")]
    public void Keywords_DoNotMatchUnicodeLookalikes(string source)
    {
        Assert.NotEmpty(Lexer.Tokenize(source).Errors);
        Assert.All(WithoutEnd(Lexer.Tokenize(source)), token => Assert.Equal(TokenType.Identifier, token.Type));
    }

    [Theory]
    [InlineData("||", TokenType.Or)]
    [InlineData("&&", TokenType.And)]
    [InlineData("!", TokenType.Not)]
    [InlineData("==", TokenType.Equal)]
    [InlineData("!=", TokenType.NotEqual)]
    [InlineData(">", TokenType.Greater)]
    [InlineData("<", TokenType.Less)]
    [InlineData(">=", TokenType.GreaterOrEqual)]
    [InlineData("<=", TokenType.LessOrEqual)]
    [InlineData("+", TokenType.Plus)]
    [InlineData("-", TokenType.Minus)]
    [InlineData("*", TokenType.Times)]
    [InlineData("/", TokenType.Divide)]
    [InlineData("%", TokenType.Modulo)]
    [InlineData(",", TokenType.Comma)]
    public void Symbol_IsOneToken(string symbol, TokenType type)
    {
        Assert.Equal(new Token(type, symbol, new SourceSpan(1, 1, symbol.Length)), Assert.Single(Lex(symbol)));
        Assert.Equal([TokenType.Identifier, type, TokenType.Identifier], Types($"a{symbol}b"));
    }

    [Fact]
    public void Brackets_AreTokens()
    {
        Assert.Equal(
            [TokenType.LeftParen, TokenType.LeftBracket, TokenType.RightBracket, TokenType.RightParen],
            Types("([])"));
    }

    [Fact]
    public void Symbols_MatchLongestFirst()
    {
        Assert.Equal([TokenType.NotEqual, TokenType.Not], Types("!=!"));
        Assert.Equal([TokenType.GreaterOrEqual, TokenType.Equal], Types(">==="));
        Assert.Equal([TokenType.Not, TokenType.Not], Types("!!"));
    }

    [Theory]
    [InlineData("&")]
    [InlineData("|")]
    [InlineData("=")]
    public void HalfASymbol_IsAnUnexpectedCharacter(string symbol)
    {
        AssertOnlyError($"a {symbol} b", $"Unexpected character '{symbol}'", 1, 3, 1);
    }

    // ------------------------------------------------- longest match and boundaries

    [Theory]
    [InlineData("x IS NOT y", "x <NotEqual> y")]
    [InlineData("x IS NOTHING", "x <Equal> NOTHING")]
    [InlineData("x IS  \t not y", "x <NotEqual> y")]
    [InlineData("x IS NOT NOT y", "x <NotEqual> <Not> y")]
    [InlineData("IT'S YOUR x", "<ItsSeparator> YOUR x")]
    [InlineData("IT'S IT'S YOUR ROLL f", "<ItsSeparator> <ItsYourRoll> f")]
    [InlineData("IT'S YOUR ROLLER", "<ItsSeparator> YOUR ROLLER")]
    [InlineData("THIS IS NOT NAM", "THIS <NotEqual> NAM")]
    [InlineData("FOR x IN y", "FOR x <In> y")]
    [InlineData("AT MOST x", "AT MOST x")]
    public void LongestPhraseWins(string source, string expected)
    {
        Assert.Equal(expected, Outline(source));
    }

    [Theory]
    [InlineData("ISLAND")]
    [InlineData("NOTHINGNESS")]
    [InlineData("NOTE")]
    [InlineData("island")]
    [InlineData("INN")]
    [InlineData("ASK")]
    [InlineData("THIS")]
    [InlineData("IS_")]
    [InlineData("IS2")]
    [InlineData("_IS")]
    [InlineData("xIS")]
    [InlineData("x1IS")]
    [InlineData("SLIPPER")]
    [InlineData("DONNY")]
    [InlineData("_")]
    [InlineData("fizz_Buzz9")]
    public void WordsThatOnlyContainAKeyword_AreIdentifiers(string word)
    {
        Assert.Equal(new Token(TokenType.Identifier, word, new SourceSpan(1, 1, word.Length)), Assert.Single(Lex(word)));
    }

    [Fact]
    public void Keywords_MayTouchPunctuation()
    {
        Assert.Equal(
            [TokenType.RightParen, TokenType.Plus, TokenType.LeftParen],
            Types("(1)PLUS(2)").Skip(2).Take(3));
        Assert.Equal([TokenType.StringLiteral, TokenType.Equal, TokenType.StringLiteral], Types("\"a\"IS\"b\""));
        Assert.Equal([TokenType.Not, TokenType.Not, TokenType.Identifier], Types("!NOT x"));
    }

    [Theory]
    [InlineData("KEEP ROLLING\nWHILE", "KEEP ROLLING <Newline> WHILE")]
    [InlineData("x IS\nNOT y", "x <Equal> <Newline> <Not> y")]
    [InlineData("[a AND ALSO\nDUDE b]", "<LeftBracket> a AND ALSO DUDE b <RightBracket>")]
    public void Phrases_NeverCrossALineBreak(string source, string expected)
    {
        Assert.Equal(expected, Outline(source));
    }

    // -------------------------------------------------------------------- commas

    [Theory]
    [InlineData("ALL RIGHT, PLAN B")]
    [InlineData("ALL RIGHT PLAN B")]
    [InlineData("ALL RIGHT , PLAN B")]
    [InlineData("ALL RIGHT,PLAN B")]
    [InlineData("ALL RIGHT \t,\t PLAN B")]
    [InlineData("all right ,plan b")]
    public void OptionalComma_MatchesWithAnySpacing(string source)
    {
        Assert.Equal([TokenType.Else], Types(source));
    }

    [Theory]
    [InlineData("WELP THAT ABOUT DOES HER", TokenType.ProgramEnd)]
    [InlineData("WELP,THAT ABOUT DOES HER", TokenType.ProgramEnd)]
    [InlineData("FUCK IT LET'S GO BOWLING", TokenType.ReturnVoid)]
    [InlineData("FUCK IT ,LET'S GO BOWLING", TokenType.ReturnVoid)]
    [InlineData("THIS IS NOT NAM THIS IS BOWLING THERE ARE RULES", TokenType.Assert)]
    [InlineData("THIS IS NOT NAM, THIS IS BOWLING THERE ARE RULES", TokenType.Assert)]
    [InlineData("THIS IS NOT NAM THIS IS BOWLING , THERE ARE RULES", TokenType.Assert)]
    public void OptionalComma_IsIndependentInEveryPhrase(string source, TokenType type)
    {
        Assert.Equal([type], Types(source));
    }

    [Theory]
    [InlineData("ALL RIGHT,, PLAN B", "ALL RIGHT <Comma> <Comma> PLAN B")]
    [InlineData("ALL RIGHT, , PLAN B", "ALL RIGHT <Comma> <Comma> PLAN B")]
    [InlineData("ALL, RIGHT PLAN B", "ALL <Comma> RIGHT PLAN B")]
    [InlineData("ALLRIGHT, PLAN B", "ALLRIGHT <Comma> PLAN B")]
    [InlineData("KEEP, ROLLING WHILE", "KEEP <Comma> ROLLING WHILE")]
    [InlineData("ALL RIGHT,\nPLAN B", "ALL RIGHT <Comma> <Newline> PLAN B")]
    public void Comma_AnywhereElseOrTwice_BreaksThePhrase(string source, string expected)
    {
        Assert.Equal(expected, Outline(source));
    }

    // ------------------------------------------------------------------ comments

    [Theory]
    [InlineData("x DONNY: IS y \" [ I AM THE WALRUS", "x")]
    [InlineData("donny:no space needed", "")]
    [InlineData("a DONNY: one\nb", "a <Newline> b")]
    [InlineData("SHUT THE FUCK UP DONNY DONNY: end", "<BlockEnd>")]
    [InlineData("f(DONNY: first\n1)", "f <LeftParen> <NumberLiteral> <RightParen>")]
    public void LineComment_RunsToTheEndOfTheLine(string source, string expected)
    {
        Assert.Equal(expected, Outline(source));
    }

    [Theory]
    [InlineData("a I AM THE WALRUS IS \" [ DONNY: V.I. LENIN b", "a b")]
    [InlineData("a i am  the walrus x\r\ny\nv.i. \t lenin b", "a b")]
    [InlineData("a I AM THE WALRUS V.I. LENIN b", "a b")]
    [InlineData("I AM THE WALRUS I AM THE WALRUS V.I. LENIN x", "x")]
    [InlineData("I AM THE WALRUS V.I. LENINGRAD V.I.\nLENIN xV.I. LENIN V.I. LENIN x", "x")]
    [InlineData("I AM THE WALRUSES", "I AM THE WALRUSES")]
    public void BlockComment_IsIgnored(string source, string expected)
    {
        Assert.Equal(expected, Outline(source));
    }

    [Theory]
    [InlineData("KEEP ROLLING I AM THE WALRUS x V.I. LENIN WHILE FAR OUT", "KEEP ROLLING WHILE <True>")]
    [InlineData("x IS I AM THE WALRUS V.I. LENIN NOT y", "x <Equal> <Not> y")]
    [InlineData("ALL RIGHT I AM THE WALRUS , V.I. LENIN PLAN B", "ALL RIGHT PLAN B")]
    [InlineData("NEXT DONNY: x\nFRAME", "NEXT <Newline> FRAME")]
    public void Comment_EndsAPhrase(string source, string expected)
    {
        Assert.Equal(expected, Outline(source));
    }

    [Fact]
    public void CommentMarkers_InsideStrings_AreText()
    {
        Assert.Equal("DONNY: I AM THE WALRUS", StringValue("\"DONNY: I AM THE WALRUS\""));
        Assert.Equal("IS NOT", StringValue("\"IS NOT\""));
    }

    [Fact]
    public void UnterminatedBlockComment_IsIncompleteAndReportedAtItsOpener()
    {
        var result = AssertOnlyError(
            "x\n  I AM  THE WALRUS\nmore [", "Missing V.I. LENIN for the comment opened at line 2", 2, 3, 16);

        Assert.True(result.IsIncomplete);
    }

    // ------------------------------------------------------------------- strings

    public static TheoryData<string, string> DelimiterPairs
    {
        get
        {
            string[] quotes = ["\"", LeftDouble, RightDouble];
            var data = new TheoryData<string, string>();
            foreach (var open in quotes)
            {
                foreach (var close in quotes)
                {
                    data.Add(open, close);
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(DelimiterPairs))]
    public void String_OpensAndClosesWithAnyDoubleQuote(string open, string close)
    {
        Assert.Equal("Hello World", StringValue($"{open}Hello World{close}"));
        Assert.Equal("", StringValue(open + close));
    }

    [Theory]
    [InlineData("\\n", "\n")]
    [InlineData("\\r", "\r")]
    [InlineData("\\t", "\t")]
    [InlineData("\\\"", "\"")]
    [InlineData("\\" + LeftDouble, LeftDouble)]
    [InlineData("\\" + RightDouble, RightDouble)]
    [InlineData("\\\\", "\\")]
    [InlineData("\\\\n", "\\n")]
    public void String_DecodesEscapes(string written, string expected)
    {
        Assert.Equal($"a{expected}b", StringValue($"\"a{written}b\""));
    }

    [Fact]
    public void String_KeepsEverythingElseUnchanged()
    {
        const string text = "It" + RightSingle + "s  " + LeftSingle + "a\tb 😀 \u00A0 é";

        Assert.Equal(text, StringValue($"\"{text}\""));
    }

    [Theory]
    [InlineData("\"a\\qb\"", "Unknown escape '\\q'", 3, 2)]
    [InlineData("\"a\\Nb\"", "Unknown escape '\\N'", 3, 2)]
    [InlineData("\"a\\'b\"", "Unknown escape '\\''", 3, 2)]
    [InlineData("\"\\😀\"", "Unknown escape '\\😀'", 2, 3)]
    public void String_UnknownEscape_IsReportedAtTheBackslash(string source, string detail, int column, int length)
    {
        var result = AssertOnlyError(source, detail, 1, column, length);

        Assert.Equal(TokenType.StringLiteral, Assert.Single(WithoutEnd(result)).Type);
    }

    [Theory]
    [InlineData("x \"abc", 4)]
    [InlineData("x \"abc\ny", 4)]
    [InlineData("x \"abc\r\ny", 4)]
    [InlineData("x \"abc\\", 5)]
    [InlineData("x \"abc\\\ny\"", 5)]
    [InlineData("x \"abc\\\"", 6)]
    [InlineData("x \"", 1)]
    public void String_Unterminated_IsReportedAtTheOpeningQuote(string source, int length)
    {
        var result = Lexer.Tokenize(source);

        Assert.Equal(Theme("Missing closing quote for this string"), result.Errors[0].Message);
        Assert.Equal(new SourceSpan(1, 3, length), result.Errors[0].Span);
        Assert.False(result.IsIncomplete);
    }

    [Fact]
    public void String_Unterminated_LexingContinuesOnTheNextLine()
    {
        var result = AssertOnlyError("\"abc\nx IS y", "Missing closing quote for this string", 1, 1, 4);

        Assert.Equal(
            [TokenType.StringLiteral, TokenType.Newline, TokenType.Identifier, TokenType.Equal, TokenType.Identifier],
            WithoutEnd(result).Select(token => token.Type));
    }

    [Fact]
    public void String_UnterminatedInsideBrackets_DoesNotAlsoBlameTheBracket()
    {
        var result = AssertOnlyError("f(\"abc)", "Missing closing quote for this string", 1, 3, 5);

        Assert.False(result.IsIncomplete);
    }

    // ------------------------------------------------------------------- numbers

    [Theory]
    [InlineData("42", 42)]
    [InlineData("3.14", 3.14)]
    [InlineData("0", 0)]
    [InlineData("0.5", 0.5)]
    [InlineData("007", 7)]
    [InlineData("9007199254740992", 9007199254740992)]
    public void Number_IsParsed(string source, double expected)
    {
        var token = Assert.Single(Lex(source));

        Assert.Equal(TokenType.NumberLiteral, token.Type);
        Assert.Equal(source, token.Text);
        Assert.Equal(expected, token.NumberValue);
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Number_AlwaysUsesADecimalPoint(string culture)
    {
        InCulture(culture, () =>
        {
            if (culture is "de-DE" or "fr-FR")
            {
                Assert.Equal("3,14", 3.14.ToString(CultureInfo.CurrentCulture));
            }

            Assert.Equal(3.14, Assert.Single(Lex("3.14")).NumberValue);
            Assert.Equal([TokenType.NumberLiteral, TokenType.Comma, TokenType.NumberLiteral], Types("3,14"));
            Assert.Equal(1.234, Assert.Single(Lex("1.234")).NumberValue);
        });
    }

    [Fact]
    public void Number_SignIsASeparateToken()
    {
        Assert.Equal([TokenType.Minus, TokenType.NumberLiteral], Types("-0.0"));
    }

    [Fact]
    public void Number_TooLargeForADouble_IsAnError()
    {
        var largest = double.MaxValue.ToString("F0", CultureInfo.InvariantCulture);
        Assert.Equal(double.MaxValue, Assert.Single(Lex(largest)).NumberValue);

        var tooLarge = "1" + new string('0', 309);
        AssertOnlyError($"x {tooLarge}", "Number is too large", 1, 3, 310);
        AssertOnlyError($"{tooLarge}.5", "Number is too large", 1, 1, 312);
    }

    [Fact]
    public void Number_TooSmallForADouble_IsZero()
    {
        Assert.Equal(0, Assert.Single(Lex("0." + new string('0', 400) + "1")).NumberValue);
    }

    [Theory]
    [InlineData("5PLUS 3", "PLUS", 2)]
    [InlineData("1e3", "e3", 2)]
    [InlineData("12abc", "abc", 3)]
    [InlineData("0x1F", "x1F", 2)]
    [InlineData("1.5_0", "_0", 4)]
    [InlineData("5DONNY: hi", "DONNY", 2)]
    public void Number_TouchingAWord_IsAnError(string source, string word, int column)
    {
        var error = Lexer.Tokenize(source).Errors[0];

        Assert.Equal(Theme($"Unexpected '{word}' right after a number"), error.Message);
        Assert.Equal(new SourceSpan(1, column, word.Length), error.Span);
    }

    [Theory]
    [InlineData(".5", 1)]
    [InlineData("5.", 2)]
    [InlineData("1.2.3", 4)]
    [InlineData("1..2", 2)]
    public void Number_NeedsADigitOnBothSidesOfThePoint(string source, int column)
    {
        var error = Lexer.Tokenize(source).Errors[0];

        Assert.Equal(Theme("Unexpected character '.'"), error.Message);
        Assert.Equal(new SourceSpan(1, column, 1), error.Span);
    }

    // --------------------------------------------------------- unexpected characters

    [Theory]
    [InlineData("@", "'@'", 1)]
    [InlineData("'", "'''", 1)]
    [InlineData(RightSingle, "'" + RightSingle + "'", 1)]
    [InlineData("é", "'é'", 1)]
    [InlineData("😀", "'😀'", 2)]
    [InlineData("\u00A0", "U+00A0", 1)]
    [InlineData("\u3000", "U+3000", 1)]
    [InlineData("\u200B", "U+200B", 1)]
    [InlineData("\uFEFF", "U+FEFF", 1)]
    [InlineData("\u2028", "U+2028", 1)]
    [InlineData("\0", "U+0000", 1)]
    [InlineData("\f", "U+000C", 1)]
    [InlineData("\u0665", "'\u0665'", 1)]
    public void UnexpectedCharacter_IsNamed(string character, string description, int length)
    {
        var result = AssertOnlyError($"a {character} b", $"Unexpected character {description}", 1, 3, length);

        Assert.Equal(["a", "b"], WithoutEnd(result).Select(token => token.Text));
    }

    [Fact]
    public void UnexpectedCharacter_LoneSurrogate_IsNamed()
    {
        // Not a theory row: test runners can't pass an invalid string through intact.
        AssertOnlyError("a \uD800 b", "Unexpected character U+D800", 1, 3, 1);
    }

    [Fact]
    public void Errors_AreAllReportedInSourceOrder()
    {
        var result = Lexer.Tokenize("f(@\n\"\\q\"\n#");

        Assert.Equal(
            [
                Theme("Missing ')' for the '(' opened at line 1"),
                Theme("Unexpected character '@'"),
                Theme("Unknown escape '\\q'"),
                Theme("Unexpected character '#'"),
            ],
            result.Errors.Select(error => error.Message));
        Assert.False(result.IsIncomplete);
    }

    // ------------------------------------------------------------ lines and brackets

    [Theory]
    [InlineData("a\nb")]
    [InlineData("a\r\nb")]
    [InlineData("a\rb")]
    public void LineBreak_EndsALine(string source)
    {
        var tokens = Lex(source);

        Assert.Equal([TokenType.Identifier, TokenType.Newline, TokenType.Identifier], tokens.Select(token => token.Type));
        Assert.Equal(new SourceSpan(1, 2, source.Length - 2), tokens[1].Span);
        Assert.Equal(new SourceSpan(2, 1, 1), tokens[2].Span);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("\n \t\n\r\n", "")]
    [InlineData("\n\n  a  \n\n\t\n  b\n\n", "a <Newline> b <Newline>")]
    [InlineData("DONNY: one\n\nI AM THE WALRUS\n\nV.I. LENIN\na", "a")]
    public void BlankAndCommentOnlyLines_AreIgnored(string source, string expected)
    {
        Assert.Equal(expected, Outline(source));
    }

    [Fact]
    public void ByteOrderMark_AtTheStart_IsIgnored()
    {
        Assert.Equal(new SourceSpan(1, 1, 1), Assert.Single(Lex("\uFEFFa")).Span);
    }

    [Fact]
    public void LineBreaks_InsideBrackets_AreWhitespace()
    {
        Assert.Equal(
            "<LeftBracket> <NumberLiteral> <Comma> f <LeftParen> a <RightParen> <Comma> <RightBracket> <Newline> b",
            Outline("[\n  1,\r\n\n  f(\n a\n ),\n]\nb"));
    }

    [Theory]
    [InlineData("[1, 2)", "Expected ']' to close the '[' opened at line 1, but found ')'", 1, 6)]
    [InlineData("(1]", "Expected ')' to close the '(' opened at line 1, but found ']'", 1, 3)]
    [InlineData("x\n[1,\n 2)", "Expected ']' to close the '[' opened at line 2, but found ')'", 3, 3)]
    [InlineData("f([1, 2)", "Expected ']' to close the '[' opened at line 1, but found ')'", 1, 8)]
    [InlineData(")", "Found ')' with no '(' to close", 1, 1)]
    [InlineData("a\n ]", "Found ']' with no '[' to close", 2, 2)]
    [InlineData("()]", "Found ']' with no '[' to close", 1, 3)]
    public void WrongCloser_IsReportedAtTheCloser(string source, string detail, int line, int column)
    {
        var result = AssertOnlyError(source, detail, line, column, 1);

        Assert.False(result.IsIncomplete);
    }

    [Theory]
    [InlineData("[1, 2)\na\nb")]
    [InlineData("f([1, 2)\na\nb")]
    [InlineData(")\na\nb")]
    public void WrongCloser_DoesNotSwallowTheFollowingLines(string source)
    {
        var tokens = WithoutEnd(Lexer.Tokenize(source));

        Assert.Equal(
            [TokenType.Newline, TokenType.Identifier, TokenType.Newline, TokenType.Identifier],
            tokens.TakeLast(4).Select(token => token.Type));
    }

    [Theory]
    [InlineData("[1, 2", "Missing ']' for the '[' opened at line 1", 1, 1)]
    [InlineData("x\n f(1,\n\n", "Missing ')' for the '(' opened at line 2", 2, 3)]
    [InlineData("f([1]", "Missing ')' for the '(' opened at line 1", 1, 2)]
    [InlineData("f([1", "Missing ']' for the '[' opened at line 1", 1, 3)]
    [InlineData("[ DONNY: ]", "Missing ']' for the '[' opened at line 1", 1, 1)]
    public void OpenBracket_AtTheEnd_IsIncompleteAndReportedAtItsOpener(string source, string detail, int line, int column)
    {
        var result = AssertOnlyError(source, detail, line, column, 1);

        Assert.True(result.IsIncomplete);
    }

    [Fact]
    public void OpenCommentInsideOpenBracket_IsIncomplete()
    {
        var result = AssertOnlyError(
            "[1, I AM THE WALRUS", "Missing V.I. LENIN for the comment opened at line 1", 1, 5, 15);

        Assert.True(result.IsIncomplete);
    }

    [Theory]
    [InlineData("@ [1")]
    [InlineData("[1, 2) [")]
    [InlineData("[\"abc")]
    [InlineData("1e3 I AM THE WALRUS")]
    public void IsIncomplete_IsFalse_WhenSomethingElseIsWrong(string source)
    {
        var result = Lexer.Tokenize(source);

        Assert.NotEmpty(result.Errors);
        Assert.False(result.IsIncomplete);
    }

    [Theory]
    [InlineData("")]
    [InlineData("KEEP ROLLING WHILE FAR OUT\n")]
    [InlineData("\"[\" DONNY: [ I AM THE WALRUS")]
    [InlineData("I AM THE WALRUS [ V.I. LENIN")]
    public void IsIncomplete_IsFalse_WhenNothingIsOpen(string source)
    {
        Assert.Empty(Lexer.Tokenize(source).Errors);
        Assert.False(Lexer.Tokenize(source).IsIncomplete);
    }

    // --------------------------------------------------------------------- spans

    [Fact]
    public void Spans_AreExact()
    {
        const string source =
            "THIS WAS A VALUED x  IT REALLY TIED THE ROOM TOGETHER AS\t[1,\r\n" +
            "  \"two\"] DONNY: note\r\n" +
            "\r\n" +
            "\tx IS I AM THE WALRUS a\n" +
            "b V.I. LENIN 3.5";

        Assert.Equal(
            [
                (TokenType.DeclareVariable, new SourceSpan(1, 1, 17)),
                (TokenType.Identifier, new SourceSpan(1, 19, 1)),
                (TokenType.VariableValue, new SourceSpan(1, 22, 35)),
                (TokenType.LeftBracket, new SourceSpan(1, 58, 1)),
                (TokenType.NumberLiteral, new SourceSpan(1, 59, 1)),
                (TokenType.Comma, new SourceSpan(1, 60, 1)),
                (TokenType.StringLiteral, new SourceSpan(2, 3, 5)),
                (TokenType.RightBracket, new SourceSpan(2, 8, 1)),
                (TokenType.Newline, new SourceSpan(2, 21, 2)),
                (TokenType.Identifier, new SourceSpan(4, 2, 1)),
                (TokenType.Equal, new SourceSpan(4, 4, 2)),
                (TokenType.NumberLiteral, new SourceSpan(5, 14, 3)),
                (TokenType.EndOfInput, new SourceSpan(5, 17, 0)),
            ],
            Lexer.Tokenize(source).Tokens.Select(token => (token.Type, token.Span)));
    }

    [Fact]
    public void Text_IsTheSourceAsWritten()
    {
        const string source = "it" + RightSingle + "s   your\tROLL";

        Assert.Equal(new Token(TokenType.ItsYourRoll, source, new SourceSpan(1, 1, 16)), Assert.Single(Lex(source)));
    }

    [Fact]
    public void Tokenize_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => Lexer.Tokenize(null!));
    }

    [Fact]
    public void ReferenceSampleProgram_LexesCleanly()
    {
        const string source = """
            THIS STORY I'M ABOUT TO UNFOLD

            DONNY: A function to run FizzBuzz Lebowski-style
            THIS IS WHAT HAPPENS WHEN YOU fizzbuzz(limit)
                THIS WAS A VALUED n IT REALLY TIED THE ROOM TOGETHER AS 1

                KEEP ROLLING WHILE n AT MOST DRAWS AS MUCH WATER AS limit
                    AM I WRONG THAT (n MODULO 15) IS 0
                        I'LL TELL YOU WHAT I'M BLATHERING ABOUT "THE DUDE ABIDES"
                    ALL RIGHT, PLAN B
                        I'LL TELL YOU WHAT I'M BLATHERING ABOUT n
                    SHUT THE FUCK UP DONNY

                    NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1
                SHUT THE FUCK UP DONNY
            SHUT THE FUCK UP DONNY

            IT'S YOUR ROLL fizzbuzz(15)

            WELP, THAT ABOUT DOES HER
            """;

        Assert.Equal(
            """
            <ProgramStart>
            <DefineFunction> fizzbuzz <LeftParen> limit <RightParen>
            <DeclareVariable> n <VariableValue> <NumberLiteral>
            <While> n <LessOrEqual> limit
            <If> <LeftParen> n <Modulo> <NumberLiteral> <RightParen> <Equal> <NumberLiteral>
            <Print> <StringLiteral>
            <Else>
            <Print> n
            <BlockEnd>
            <Reassign> n <ItsSeparator> n <Plus> <NumberLiteral>
            <BlockEnd>
            <BlockEnd>
            <ItsYourRoll> fizzbuzz <LeftParen> <NumberLiteral> <RightParen>
            <ProgramEnd>
            """.ReplaceLineEndings("\n"),
            Outline(source).Replace(" <Newline> ", "\n", StringComparison.Ordinal));
    }
}
