using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;
using static Dudelang.Tests.TestCultures;

namespace Dudelang.Tests;

public partial class InterpreterTests
{
    private const string RandomCall = "SOMETIMES_YOU_EAT_THE_BAR";

    /// <summary>2^53, the largest bound the random built-in takes.</summary>
    private const string Max = "9007199254740992";

    private static string BadBound(string value) =>
        NotAGolfer($"'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got {value}.");

    private static string BadSleep(string value) =>
        NotAGolfer($"'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got {value}.");

    // ------------------------------------------------------------ names

    // These fail if the built-ins ever move into the global scope.
    [Theory]
    [InlineData("WHITE_RUSSIAN")]
    [InlineData("BONES_OR_CLAMS")]
    [InlineData("STRANDS")]
    [InlineData("SOMETIMES_YOU_EAT_THE_BAR")]
    [InlineData("SHOMER_SHABBAS")]
    public void Programs_CanReuseTheNameOfABuiltIn(string name)
    {
        AssertPrints([Var(name, "1"), Set(name, "2"), Print + name], "2");
        AssertPrints([Const(name, "1"), Print + name], "1");
        AssertPrints([Function + name + "()", Return + "\"mine\"", End, Print + name + "()"], "mine");
    }

    [Fact]
    public void ShadowingABuiltIn_EndsWithItsBlock() =>
        AssertPrints([If + "FAR OUT", Var("STRANDS", "1"), Print + "STRANDS", End, Print + "STRANDS([])"], "1", "0");

    [Fact]
    public void BuiltIns_AreConstants_AndTheirNamesAreCaseSensitive()
    {
        AssertFails([Set("STRANDS", "1")], Constant("STRANDS"), (1, Assign.Length + 1));
        AssertExpressionFails("strands([])", Undefined("strands"), 1);
    }

    [Fact]
    public void BuiltIns_AreValues() =>
        AssertPrints(
            [Var("size", "STRANDS"), Print + "[size, size IS STRANDS, size IS WHITE_RUSSIAN, size([1])]"],
            "[<built-in STRANDS>, FAR OUT, BUMMER, 1]");

    [Theory]
    [InlineData("WHITE_RUSSIAN()", "WHITE_RUSSIAN", 1, 0)]
    [InlineData("BONES_OR_CLAMS(1, 2)", "BONES_OR_CLAMS", 1, 2)]
    [InlineData("STRANDS()", "STRANDS", 1, 0)]
    [InlineData("SOMETIMES_YOU_EAT_THE_BAR(1)", "SOMETIMES_YOU_EAT_THE_BAR", 2, 1)]
    [InlineData("SHOMER_SHABBAS(1, 2)", "SHOMER_SHABBAS", 1, 2)]
    public void BuiltIns_CheckTheirArgumentCount(string call, string name, int expected, int actual) =>
        AssertExpressionFails(call, WrongCount(name, expected, actual), 1);

    // ------------------------------------------------------------ WHITE_RUSSIAN

    [Theory]
    [InlineData("1.50", "1.5")]
    [InlineData("\"a\"", "a")]
    [InlineData("FAR OUT", "FAR OUT")]
    [InlineData("NOSSING", "NOSSING")]
    [InlineData("[1, \"two\"]", "[1, \"two\"]")]
    [InlineData("STRANDS", "<built-in STRANDS>")]
    public void WhiteRussian_GivesTheDisplayString(string value, string expected) =>
        AssertValue($"[WHITE_RUSSIAN({value}) IS \"{expected.Replace("\"", "\\\"", StringComparison.Ordinal)}\"]", "[FAR OUT]");

    [Fact]
    public void WhiteRussian_PastTheNestingLimit_FailsAtTheArgument() =>
        AssertFails(
            [.. Nested(129), "WHITE_RUSSIAN(x)"],
            Nesting,
            (7, 15));

    // ------------------------------------------------------------ BONES_OR_CLAMS

    [Theory]
    [InlineData("4.5", "4.5")]
    [InlineData("FAR OUT", "1")]
    [InlineData("BUMMER", "0")]
    [InlineData("\"42\"", "42")]
    [InlineData("\"007\"", "7")]
    [InlineData("\"3.14\"", "3.14")]
    [InlineData("\"-2\"", "-2")]
    [InlineData("\"+2.5\"", "2.5")]
    [InlineData("\"-0\"", "0")]
    [InlineData("\" \\t\\r\\n 5 \\n\"", "5")]
    [InlineData("\"5\\r\\n\\r\\t\"", "5")]
    public void BonesOrClams_MakesANumber(string value, string expected) =>
        AssertValue($"[BONES_OR_CLAMS({value})]", $"[{expected}]");

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("dude")]
    [InlineData("1e3")]
    [InlineData("1E3")]
    [InlineData("1,000")]
    [InlineData("3,14")]
    [InlineData(".5")]
    [InlineData("5.")]
    [InlineData("- 5")]
    [InlineData("--5")]
    [InlineData("1 2")]
    [InlineData("0x10")]
    [InlineData("Infinity")]
    [InlineData("NaN")]
    [InlineData("\u00A05")]
    [InlineData("5\u00A0")]
    [InlineData("\u0665")]
    [InlineData("1.\u0665")]
    [InlineData("FAR OUT")]
    public void BonesOrClams_RejectsOtherStrings(string text) =>
        AssertExpressionFails($"BONES_OR_CLAMS(\"{text}\")", NotAGolfer($"'BONES_OR_CLAMS' can't read \"{text}\" as a number."), 16);

    [Fact]
    public void BonesOrClams_ShowsTheStringAsALiteral() =>
        AssertExpressionFails("BONES_OR_CLAMS(\"a\\n\")", NotAGolfer("'BONES_OR_CLAMS' can't read \"a\\n\" as a number."), 16);

    [Fact]
    public void BonesOrClams_RejectsNumbersTooLargeForAFiniteDouble()
    {
        var largest = "17976931348623157" + Repeat("0", 292);
        var tooLarge = "1" + Repeat("0", 309);

        AssertValue($"BONES_OR_CLAMS(\"{largest}\")", largest);
        AssertExpressionFails(
            $"BONES_OR_CLAMS(\"{tooLarge}\")",
            NotAGolfer($"'BONES_OR_CLAMS' can't read \"{tooLarge}\" as a number."),
            16);
    }

    [Theory]
    [InlineData("NOSSING", "NOSSING")]
    [InlineData("[1]", "a list")]
    [InlineData("STRANDS", "a built-in")]
    public void BonesOrClams_RejectsOtherTypes(string value, string description) =>
        AssertExpressionFails(
            $"BONES_OR_CLAMS({value})",
            NotAGolfer($"'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got {description}."),
            16);

    [Theory]
    [MemberData(nameof(Cultures))]
    public void BonesOrClams_IgnoresTheCurrentCulture(string culture) =>
        InCulture(culture, () => AssertValue("BONES_OR_CLAMS(\"-1234.5\")", "-1234.5"));

    // ------------------------------------------------------------ STRANDS

    [Theory]
    [InlineData("\"\"", "0")]
    [InlineData("\"dude\"", "4")]
    [InlineData("\"\U0001F600\"", "2")]
    [InlineData("[]", "0")]
    [InlineData("[1, [2, 3]]", "2")]
    public void Strands_CountsCodeUnitsOrElements(string value, string expected) => AssertValue($"STRANDS({value})", expected);

    [Theory]
    [InlineData("5", "a number")]
    [InlineData("BUMMER", "a Boolean")]
    [InlineData("NOSSING", "NOSSING")]
    public void Strands_RejectsOtherTypes(string value, string description) =>
        AssertExpressionFails($"STRANDS({value})", NotAGolfer($"'STRANDS' needs a list or a string, but got {description}."), 9);

    // ------------------------------------------------------------ SOMETIMES_YOU_EAT_THE_BAR

    [Fact]
    public void Random_ReachesBothEndsAndNothingElse()
    {
        var session = new Session();

        session.Run(Var("i", "0"), While + "i < 200", Print + $"{RandomCall}(-1, 1)", Set("i", "i PLUS 1"), End);

        Assert.Equal(["-1", "0", "1"], session.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Random_UsesTheInjectedGenerator()
    {
        var session = new Session();
        var expected = new Random(7);

        session.Run(Print + $"[{RandomCall}(1, 1000000), {RandomCall}(1, 1000000)]");

        Assert.Equal($"[{expected.NextInt64(1, 1000001)}, {expected.NextInt64(1, 1000001)}]\n", session.Output);
    }

    [Theory]
    [InlineData("5", "5")]
    [InlineData("-0.0", "0")]
    [InlineData(Max, Max)]
    [InlineData("-" + Max, "-" + Max)]
    public void Random_WithEqualBounds_GivesThatNumber(string bound, string expected) =>
        AssertValue($"{RandomCall}({bound}, {bound})", expected);

    // The generator is asked for its highest value, so this shows that the top of the range is included.
    [Fact]
    public void Random_CoversTheWholeRange()
    {
        var output = new StringWriter { NewLine = "\n" };
        var interpreter = new Interpreter(
            new InterpreterOptions { Output = output, Input = TextReader.Null, Random = new HighestRandom() });

        interpreter.Run(Parser.Parse(Print + $"{RandomCall}(-{Max}, {Max})").Program!);

        Assert.Equal(Max + "\n", output.ToString());
    }

    [Theory]
    [InlineData("1.5, 2", "1.5", 1)]
    [InlineData("1, 2.5", "2.5", 4)]
    [InlineData("\"1\", 2", "a string", 1)]
    [InlineData("1, NOSSING", "NOSSING", 4)]
    [InlineData("BUMMER, 1.5", "a Boolean", 1)]
    [InlineData("-9007199254740994, 0", "-9007199254740994", 1)]
    [InlineData("0, 9007199254740994", "9007199254740994", 4)]
    [InlineData("nan, 1", "NaN", 1)]
    [InlineData("1, inf", "Infinity", 4)]
    public void Random_RejectsBadBoundsAtTheArgument(string arguments, string shown, int column) =>
        AssertFails(
            [Var("inf", "1" + Repeat("0", 308) + " TIMES 10"), Var("nan", "inf MINUS inf"), $"{RandomCall}({arguments})"],
            BadBound(shown),
            (3, RandomCall.Length + 1 + column));

    [Fact]
    public void Random_WithTheHigherNumberFirst_FailsAtTheCall() =>
        AssertExpressionFails(
            $"1 PLUS {RandomCall}(5, 1)",
            NotAGolfer("'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got 5 and 1."),
            8);

    private sealed class HighestRandom : Random
    {
        public override long NextInt64(long minValue, long maxValue) => maxValue - 1;
    }

    // ------------------------------------------------------------ SHOMER_SHABBAS

    [Fact]
    public void Sleep_PassesTheMillisecondsOn_AndGivesNossing()
    {
        var session = new Session();

        session.Run(Print + "[SHOMER_SHABBAS(0), SHOMER_SHABBAS(25), SHOMER_SHABBAS(2147483647)]");

        Assert.Equal("[NOSSING, NOSSING, NOSSING]\n", session.Output);
        Assert.Equal([0, 25, int.MaxValue], session.Slept);
    }

    [Theory]
    [InlineData("-1", "-1", 1)]
    [InlineData("2147483648", "2147483648", 1)]
    [InlineData("0.5", "0.5", 1)]
    [InlineData("\"5\"", "a string", 1)]
    [InlineData("1 PLUS 0.5", "1.5", 3)]
    public void Sleep_RejectsBadTimesAtTheArgument(string time, string shown, int column)
    {
        var session = new Session();

        var error = session.Fails($"SHOMER_SHABBAS({time})");

        Assert.Equal(BadSleep(shown), error.Message);
        Assert.Equal((1, 15 + column), (error.Span!.Value.Line, error.Span.Value.Column));
        Assert.Empty(session.Slept);
    }
}
