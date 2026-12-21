namespace Dudelang.Core.Lexing;

/// <summary>
/// One or more words matched as a unit: in any letter case, with any run of spaces and tabs between
/// words, and with at most one optional comma where the canonical spelling has one.
/// </summary>
public sealed class Phrase
{
    private readonly (string Word, bool CommaAfter)[] _words;

    /// <summary>Creates a phrase from its canonical spelling.</summary>
    /// <param name="text">The words separated by single spaces, commas included.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="text"/> is empty or only whitespace.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> is null.
    /// </exception>
    public Phrase(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        Text = text;
        _words = [.. text.Split(' ').Select(word => (word.TrimEnd(','), word.EndsWith(',')))];
    }

    /// <summary>The canonical spelling, commas included.</summary>
    public string Text { get; }

    /// <summary>The words without their commas.</summary>
    public IEnumerable<string> Words => _words.Select(word => word.Word);

    /// <summary>How many words the phrase has.</summary>
    public int WordCount => _words.Length;

    /// <summary>
    /// Matches the phrase at <paramref name="position"/>, which must be the start of a word. Curly
    /// apostrophes must already be straight (see <see cref="PhraseTable.NormalizeApostrophes"/>).
    /// </summary>
    internal bool TryMatch(string text, int position, out int length)
    {
        length = 0;
        var current = position;

        for (var i = 0; i < _words.Length; i++)
        {
            var (word, commaAfter) = _words[i];
            if (string.Compare(text, current, word, 0, word.Length, StringComparison.OrdinalIgnoreCase) != 0)
            {
                return false;
            }

            current += word.Length;
            if (i == _words.Length - 1)
            {
                break;
            }

            var gapStart = current;
            current = SkipSpaces(text, current);
            if (commaAfter && current < text.Length && text[current] == ',')
            {
                current = SkipSpaces(text, current + 1);
            }

            if (current == gapStart)
            {
                return false;
            }
        }

        // IS must not match the start of ISLAND. "DONNY:" already ends in punctuation, so anything may follow it.
        if (current < text.Length && PhraseTable.IsWordCharacter(text[current - 1]) && PhraseTable.IsWordCharacter(text[current]))
        {
            return false;
        }

        length = current - position;
        return true;
    }

    private static int SkipSpaces(string text, int position)
    {
        while (position < text.Length && text[position] is ' ' or '\t')
        {
            position++;
        }

        return position;
    }
}

/// <summary>A keyword phrase and the token it produces.</summary>
/// <param name="Phrase">The phrase.</param>
/// <param name="Type">The token it produces.</param>
public sealed record Keyword(Phrase Phrase, TokenType Type);

/// <summary>
/// Every keyword phrase in the language, longest first, plus the comment markers. A new phrase must not
/// begin with a keyword that can come directly before it in valid code (plan §7).
/// </summary>
public static class PhraseTable
{
    /// <summary>All keywords by descending word count, then descending length, so the first match is the longest.</summary>
    public static IReadOnlyList<Keyword> Keywords { get; } = Sort(
    [
        new(new("THIS STORY I'M ABOUT TO UNFOLD"), TokenType.ProgramStart),
        new(new("WELP, THAT ABOUT DOES HER"), TokenType.ProgramEnd),

        new(new("THIS WAS A VALUED"), TokenType.DeclareVariable),
        new(new("IT REALLY TIED THE ROOM TOGETHER AS"), TokenType.VariableValue),
        new(new("DRAWING A LINE IN THE SAND FOR"), TokenType.DeclareConstant),
        new(new("AS"), TokenType.As),
        new(new("NEW SHIT HAS COME TO LIGHT FOR"), TokenType.Reassign),
        new(new("IT'S"), TokenType.ItsSeparator),

        new(new("I'LL TELL YOU WHAT I'M BLATHERING ABOUT"), TokenType.Print),
        new(new("WHERE'S THE FUCKING MONEY LEBOWSKI"), TokenType.ReadLine),

        new(new("AM I WRONG THAT"), TokenType.If),
        new(new("HAS IT EVER OCCURRED TO YOU MAN THAT"), TokenType.ElseIf),
        new(new("ALL RIGHT, PLAN B"), TokenType.Else),
        new(new("KEEP ROLLING WHILE"), TokenType.While),
        new(new("FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER"), TokenType.ForEach),
        new(new("IN"), TokenType.In),
        new(new("NOTHING IS FUCKED HERE"), TokenType.Try),
        new(new("THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS"), TokenType.Catch),
        new(new("SHUT THE FUCK UP DONNY"), TokenType.BlockEnd),

        new(new("OVER THE LINE"), TokenType.Break),
        new(new("NEXT FRAME"), TokenType.Continue),

        new(new("THIS IS WHAT HAPPENS WHEN YOU"), TokenType.DefineFunction),
        new(new("IT'S YOUR ROLL"), TokenType.ItsYourRoll),
        new(new("THROWING ROCKS TONIGHT"), TokenType.ReturnValue),
        new(new("FUCK IT, LET'S GO BOWLING"), TokenType.ReturnVoid),

        new(new("YOU'RE ENTERING A WORLD OF PAIN"), TokenType.Throw),
        new(new("THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES"), TokenType.Assert),
        new(new("SLIP"), TokenType.Append),
        new(new("UNDER MY DOOR"), TokenType.AppendTarget),

        new(new("FAR OUT"), TokenType.True),
        new(new("BUMMER"), TokenType.False),
        new(new("NOSSING"), TokenType.Null),
        new(new("OUR MOST MODESTLY PRICED RECEPTACLE"), TokenType.ListPrefix),

        new(new("OR MAYBE"), TokenType.Or),
        new(new("AND ALSO DUDE"), TokenType.And),
        new(new("NOT"), TokenType.Not),
        new(new("IS"), TokenType.Equal),
        new(new("IS NOT"), TokenType.NotEqual),
        new(new("DRAWS MORE WATER THAN"), TokenType.Greater),
        new(new("DRAWS LESS WATER THAN"), TokenType.Less),
        new(new("AT LEAST DRAWS AS MUCH WATER AS"), TokenType.GreaterOrEqual),
        new(new("AT MOST DRAWS AS MUCH WATER AS"), TokenType.LessOrEqual),
        new(new("PLUS"), TokenType.Plus),
        new(new("MINUS"), TokenType.Minus),
        new(new("TIMES"), TokenType.Times),
        new(new("DIVIDED BY"), TokenType.Divide),
        new(new("MODULO"), TokenType.Modulo),
    ]);

    private static readonly Dictionary<TokenType, string> Spellings =
        Keywords.ToDictionary(keyword => keyword.Type, keyword => keyword.Phrase.Text);

    /// <summary>Starts a comment that runs to the end of the line.</summary>
    public static Phrase LineComment { get; } = new("DONNY:");

    /// <summary>Starts a block comment.</summary>
    public static Phrase BlockCommentStart { get; } = new("I AM THE WALRUS");

    /// <summary>Ends a block comment.</summary>
    public static Phrase BlockCommentEnd { get; } = new("V.I. LENIN");

    /// <summary>The canonical spelling of a keyword, for error messages.</summary>
    internal static string SpellingOf(TokenType keyword) => Spellings[keyword];

    /// <summary>
    /// Straightens curly apostrophes so phrases can be compared. Characters are swapped one for one, so
    /// positions in the result are positions in the source.
    /// </summary>
    internal static string NormalizeApostrophes(string source) => source.Replace('\u2019', '\'').Replace('\u2018', '\'');

    /// <summary>True for characters that can appear in an identifier, and so can't touch the end of a keyword.</summary>
    internal static bool IsWordCharacter(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

    private static Keyword[] Sort(Keyword[] keywords) =>
    [
        .. keywords
            .OrderByDescending(keyword => keyword.Phrase.WordCount)
            .ThenByDescending(keyword => keyword.Phrase.Text.Length)
            .ThenBy(keyword => keyword.Phrase.Text, StringComparer.Ordinal),
    ];
}
