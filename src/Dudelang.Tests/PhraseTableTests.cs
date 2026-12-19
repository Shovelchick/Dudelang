using Dudelang.Core.Lexing;

namespace Dudelang.Tests;

/// <summary>Self-checks of the phrase table (plan §4 Detail 1), so a new keyword can't quietly break an old one.</summary>
public class PhraseTableTests
{
    // Plan §7: the only phrases allowed to start with another whole phrase.
    private static readonly (string Shorter, string Longer)[] AllowedOverlaps =
    [
        ("IS", "IS NOT"),
        ("IT'S", "IT'S YOUR ROLL"),
    ];

    // Plan §7: the single words users can't use as names.
    private static readonly string[] ReservedWords =
    [
        "IS", "IN", "AS", "NOT", "PLUS", "MINUS", "TIMES", "MODULO", "NOSSING", "BUMMER", "SLIP",
    ];

    private static IEnumerable<string> AllPhrases =>
    [
        .. PhraseTable.Keywords.Select(keyword => keyword.Phrase.Text),
        PhraseTable.LineComment.Text,
        PhraseTable.BlockCommentStart.Text,
        PhraseTable.BlockCommentEnd.Text,
    ];

    /// <summary>
    /// The shortest input that two phrases both claim (a duplicate, or a phrase that starts with another
    /// one), or null if there is none. Commas are ignored because they are optional in source.
    /// </summary>
    private static string? ShortestConflict(IEnumerable<string> phrases, params (string Shorter, string Longer)[] allowed)
    {
        var all = phrases.Select(text => (Text: text, Words: new Phrase(text).Words.ToArray())).ToArray();
        var conflicts =
            from first in Enumerable.Range(0, all.Length)
            from second in Enumerable.Range(0, all.Length)
            where first != second
            let shorter = all[first]
            let longer = all[second]
            where longer.Words.Take(shorter.Words.Length).SequenceEqual(shorter.Words, StringComparer.OrdinalIgnoreCase)
            where !allowed.Contains((shorter.Text, longer.Text))
            orderby longer.Text.Length, longer.Text
            select $"'{longer.Text}' also matches '{shorter.Text}'";

        return conflicts.FirstOrDefault();
    }

    [Fact]
    public void Phrases_HaveNoDuplicatesOrUnlistedOverlaps()
    {
        Assert.Null(ShortestConflict(AllPhrases, AllowedOverlaps));
    }

    [Fact]
    public void AllowedOverlaps_AllStillExist()
    {
        Assert.All(AllowedOverlaps, overlap =>
        {
            Assert.Contains(overlap.Shorter, AllPhrases);
            Assert.Contains(overlap.Longer, AllPhrases);
        });
    }

    [Fact]
    public void ShortestConflict_NamesTheShortestConflictingInput()
    {
        Assert.Equal("'OVER THE LINE' also matches 'OVER'", ShortestConflict(["OVER THE LINE SMOKEY", "OVER", "OVER THE LINE", "OVERT"]));
        Assert.Equal("'ALL RIGHT, PLAN B' also matches 'ALL RIGHT PLAN B'", ShortestConflict(["ALL RIGHT, PLAN B", "ALL RIGHT PLAN B", "IN"], ("ALL RIGHT, PLAN B", "ALL RIGHT PLAN B")));
        Assert.Equal("'IN' also matches 'IN'", ShortestConflict(["IN", "IS", "IN"]));
        Assert.Null(ShortestConflict(["IS", "ISLAND", "THIS IS"]));
    }

    [Fact]
    public void SingleWordKeywords_AreExactlyTheReservedList()
    {
        // IT'S is left out because its apostrophe already rules it out as a name.
        var singleWords = PhraseTable.Keywords
            .Where(keyword => keyword.Phrase.WordCount == 1)
            .Select(keyword => keyword.Phrase.Text)
            .Where(text => text.All(char.IsAsciiLetter));

        Assert.Equal(ReservedWords.Order(StringComparer.Ordinal), singleWords.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Keywords_AreSortedByWordCountThenLength()
    {
        var keys = PhraseTable.Keywords.Select(keyword => (keyword.Phrase.WordCount, keyword.Phrase.Text.Length)).ToArray();

        Assert.Equal(keys.OrderByDescending(key => key), keys);
    }
}
