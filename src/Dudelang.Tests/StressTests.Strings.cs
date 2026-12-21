namespace Dudelang.Tests;

/// <summary>
/// The maximum string length (plan §3 Limits, decision 38): 1,000,000 UTF-16 code units in a string made by
/// <c>PLUS</c> or in the display string of a list, checked at the exact boundary and one past it.
/// </summary>
public sealed partial class StressTests
{
    private const int MaxLength = 1_000_000;
    private const string TooLong = "Nothing is fucked?! Maximum string length (1000000) exceeded.";

    // The long string comes in as input, so the program's own source stays short.
    private static string Text(int length, char c = 'a') => new string(c, length) + "\n";

    private static string ReadS => Var("s", ReadLine);

    // ------------------------------------------------------------ PLUS

    [Theory]
    [InlineData("s PLUS \"a\"", MaxLength - 1)]
    [InlineData("\"a\" PLUS s", MaxLength - 1)]
    [InlineData("s PLUS 1", MaxLength - 1)]
    [InlineData("1 PLUS s", MaxLength - 1)]
    [InlineData("s PLUS \"\"", MaxLength)]
    [InlineData("s PLUS []", MaxLength - 2)]
    public void Plus_ExactlyAtTheMaximum_Works(string expression, int inputLength) =>
        Assert.Equal("1000000\n", Run(Lines(ReadS, Print + "STRANDS(" + expression + ")"), Text(inputLength)));

    [Theory]
    [InlineData("s PLUS \"ab\"", 3)]
    [InlineData("\"ab\" PLUS s", 6)]
    [InlineData("s PLUS 10", 3)]
    [InlineData("10 PLUS s", 4)]
    [InlineData("s PLUS [1]", 3)]
    public void Plus_OnePastTheMaximum_FailsAtTheOperator(string expression, int plusAt) =>
        Assert.Equal(At(2, Print.Length + plusAt, TooLong), Run(Lines(ReadS, Print + expression), Text(MaxLength - 1)));

    [Fact]
    public void Plus_OfALongStringAndAList_CountsTheListsDisplayString()
    {
        Assert.Equal("1000000\n", Run(Lines(ReadS, Print + "STRANDS(s PLUS [1])"), Text(MaxLength - 3)));
        Assert.Equal(At(2, Print.Length + 3, TooLong), Run(Lines(ReadS, Print + "s PLUS [12]"), Text(MaxLength - 3)));
    }

    // ------------------------------------------------------------ the display string of a list

    // [s] displays as ["sss"]: the string, its quotes and the brackets, so 4 more than the string.
    [Theory]
    [InlineData(Print + "STRANDS(WHITE_RUSSIAN([s]))")]
    [InlineData(Print + "STRANDS(\"\" PLUS [s])")]
    [InlineData(Try + "\n" + Throw + "[s]\n" + Catch + "\n" + Print + "STRANDS(e)\n" + End)]
    public void ListDisplay_ExactlyAtTheMaximum_Works(string statement) =>
        Assert.Equal("1000000\n", Run(Lines(ReadS, statement), Text(MaxLength - 4)));

    [Fact]
    public void ListDisplay_ExactlyAtTheMaximum_Prints() =>
        Assert.Equal("[\"" + new string('a', MaxLength - 4) + "\"]\n", Run(Lines(ReadS, Print + "[s]"), Text(MaxLength - 4)));

    // The error points where the nesting-depth error would: the printed or thrown value, the built-in's argument,
    // or the operator.
    [Theory]
    [InlineData(Print + "[s]", 41)]
    [InlineData(Print + "WHITE_RUSSIAN([s])", 55)]
    [InlineData(Print + "\"\" PLUS [s]", 44)]
    [InlineData(Throw + "[s]", 33)]
    public void ListDisplay_OnePastTheMaximum_FailsWhereTheNestingLimitWould(string statement, int column) =>
        Assert.Equal(At(2, column, TooLong), Run(Lines(ReadS, statement), Text(MaxLength - 3)));

    // Escapes are counted as they are shown: every quote inside the string takes two characters.
    [Fact]
    public void ListDisplay_CountsEscapes()
    {
        const string program = Print + "STRANDS(WHITE_RUSSIAN([s]))";
        var half = (MaxLength - 4) / 2;

        Assert.Equal("1000000\n", Run(Lines(ReadS, program), Text(half, '"')));
        Assert.Equal(At(2, Print.Length + 23, TooLong), Run(Lines(ReadS, program), Text(half + 1, '"')));
    }

    // ["sss", "sss"]: two strings, four quotes, one separator and the brackets.
    [Fact]
    public void ListDisplay_CountsSeparatorsAndNestedLists()
    {
        var length = (MaxLength - 8) / 2;

        Assert.Equal("1000000\n", Run(Lines(ReadS, Print + "STRANDS(WHITE_RUSSIAN([s, s]))"), Text(length)));
        Assert.Equal(At(2, Print.Length + 23, TooLong), Run(Lines(ReadS, Print + "STRANDS(WHITE_RUSSIAN([s, s]))"), Text(length + 1)));
        Assert.Equal("1000000\n", Run(Lines(ReadS, Print + "STRANDS(WHITE_RUSSIAN([[s]]))"), Text(MaxLength - 6)));
        Assert.Equal(At(2, Print.Length + 23, TooLong), Run(Lines(ReadS, Print + "STRANDS(WHITE_RUSSIAN([[s]]))"), Text(MaxLength - 5)));
    }

    // 10,000 elements of 100 characters would be a million characters before the display limit cuts the text.
    [Fact]
    public void ListDisplay_OfManyLongStrings_FailsBeforeTheElementLimit()
    {
        var source = Lines(
            ReadS,
            Var("xs", "[]"),
            Var("i", "0"),
            While + "i DRAWS LESS WATER THAN 20000",
            Slip("s", "xs"),
            Set("i", "i PLUS 1"),
            End,
            Print + "xs");

        Assert.Equal(At(8, Print.Length + 1, TooLong), Run(source, Text(100)));
    }

    // ------------------------------------------------------------ catching, doubling, literals

    [Fact]
    public void TooLongAString_CanBeCaught_AndLeavesTheVariableAsItWas()
    {
        var source = Lines(ReadS, Try, Set("s", "s PLUS s"), Catch, Print + "e", End, Print + "STRANDS(s)");

        Assert.Equal(TooLong + "\n600000\n", Run(source, Text(600_000)));
    }

    [Fact]
    public void DoublingAStringInALoop_EndsInTheThemedError()
    {
        var source = Lines(
            Var("s", "\"Dude\""),
            Var("n", "0"),
            Try,
            While + "FAR OUT",
            Set("s", "s PLUS s"),
            Set("n", "n PLUS 1"),
            End,
            Catch,
            Print + "e",
            End,
            Print + "n",
            Print + "STRANDS(s)",
            Set("s", "s PLUS s"));

        // "Dude" has 4 code units: 17 doublings make 524,288, and the 18th would make 1,048,576.
        Assert.Equal(TooLong + "\n17\n524288\n" + At(13, "NEW SHIT HAS COME TO LIGHT FOR s IT'S s ".Length + 1, TooLong), Run(source));
    }

    // Literals are not limited (decision 38): they print, but PLUS can't make them any longer.
    [Fact]
    public void LiteralsLongerThanTheMaximum_AreAllowed_ButCannotGrow()
    {
        var literal = "\"" + new string('x', MaxLength + 1) + "\"";
        var source = Lines(Var("s", literal), Print + "STRANDS(s)", Print + "STRANDS(WHITE_RUSSIAN(s))", Print + "s PLUS \"\"");

        Assert.Equal("1000001\n1000001\n" + At(4, Print.Length + 3, TooLong), Run(source));
    }

    [Fact]
    public void AStringAtTheMaximum_CanStillBeUsed()
    {
        var source = Lines(
            ReadS,
            Print + "s IS s",
            Print + "s[999999]",
            Print + "STRANDS(s)",
            Var("count", "0"),
            "FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER c IN s",
            Set("count", "count PLUS 1"),
            End,
            Print + "count");

        Assert.Equal("FAR OUT\na\n1000000\n1000000\n", Run(source, Text(MaxLength)));
    }
}
