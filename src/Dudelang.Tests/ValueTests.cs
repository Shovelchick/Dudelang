using System.Globalization;
using System.Runtime.CompilerServices;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

public class ValueTests
{
    private const string NestingDepth128Message = "Nothing is fucked?! Maximum nesting depth (128) exceeded.";

    public static TheoryData<string> Cultures => ["", "de-DE", "fr-FR", "tr-TR"];

    private static DudeNumber Num(double value) => new(value);

    private static DudeString Str(string value) => new(value);

    private static DudeList List(params DudeValue[] items) => new(items);

    /// <summary>A list nested <paramref name="levels"/> deep: 1 is <c>[]</c>, 2 is <c>[[]]</c>.</summary>
    private static DudeList Nest(int levels)
    {
        var list = new DudeList();
        for (var i = 1; i < levels; i++)
        {
            list = List(list);
        }

        return list;
    }

    private static void InCulture(string name, Action action)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            var culture = CultureInfo.GetCultureInfo(name);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }
    }

    // ---------------------------------------------------------------- truthiness

    public static TheoryData<string, DudeValue, bool> TruthinessCases => new()
    {
        { "BUMMER", DudeBool.False, false },
        { "NOSSING", DudeNull.Instance, false },
        { "0", Num(0), false },
        { "-0.0", Num(-0.0), false },
        { "NaN", Num(double.NaN), false },
        { "empty string", Str(""), false },
        { "empty list", new DudeList(), false },
        { "FAR OUT", DudeBool.True, true },
        { "1", Num(1), true },
        { "-1", Num(-1), true },
        { "0.5", Num(0.5), true },
        { "smallest positive", Num(double.Epsilon), true },
        { "Infinity", Num(double.PositiveInfinity), true },
        { "-Infinity", Num(double.NegativeInfinity), true },
        { "\"0\"", Str("0"), true },
        { "\"BUMMER\"", Str("BUMMER"), true },
        { "single space", Str(" "), true },
        { "[0]", List(Num(0)), true },
        { "[[]]", List(new DudeList()), true },
        { "function", new DudeFunction("f"), true },
        { "built-in", new DudeBuiltIn("STRANDS"), true },
    };

    [Theory]
    [MemberData(nameof(TruthinessCases))]
    public void IsTruthy_FollowsTheLanguageRules(string label, DudeValue value, bool expected)
    {
        Assert.True(expected == value.IsTruthy(), $"{label} should be {(expected ? "truthy" : "falsy")}");
    }

    [Fact]
    public void BoolAndNull_AreSingletons()
    {
        Assert.Same(DudeBool.True, DudeBool.From(true));
        Assert.Same(DudeBool.False, DudeBool.From(false));
        Assert.Same(DudeNull.Instance, DudeNull.Instance);
    }

    // ------------------------------------------------------------------ equality

    [Fact]
    public void ValueEquals_Numbers_CompareByValue()
    {
        Assert.True(DudeValue.ValueEquals(Num(3.14), Num(3.14)));
        Assert.False(DudeValue.ValueEquals(Num(1), Num(2)));
        Assert.True(DudeValue.ValueEquals(Num(0), Num(-0.0)));
        Assert.True(DudeValue.ValueEquals(Num(double.PositiveInfinity), Num(double.PositiveInfinity)));
        Assert.False(DudeValue.ValueEquals(Num(double.PositiveInfinity), Num(double.NegativeInfinity)));
    }

    [Fact]
    public void ValueEquals_NaN_NeverEqualsAnything_NotEvenItself()
    {
        var nan = Num(double.NaN);

        Assert.False(DudeValue.ValueEquals(nan, nan));
        Assert.False(DudeValue.ValueEquals(nan, Num(double.NaN)));
        Assert.False(DudeValue.ValueEquals(nan, Num(0)));
    }

    [Fact]
    public void ValueEquals_ListHoldingNaN_IsNotEqualToItself()
    {
        var list = List(Num(double.NaN));

        Assert.False(DudeValue.ValueEquals(list, list));
    }

    [Fact]
    public void ValueEquals_Strings_CompareOrdinally()
    {
        Assert.True(DudeValue.ValueEquals(Str("abc"), Str("abc")));
        Assert.False(DudeValue.ValueEquals(Str("abc"), Str("ABC")));
        Assert.False(DudeValue.ValueEquals(Str("abc"), Str("abc ")));
        Assert.True(DudeValue.ValueEquals(Str(""), Str("")));
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void ValueEquals_Strings_IgnoreTheCurrentCulture(string culture)
    {
        InCulture(culture, () =>
        {
            Assert.False(DudeValue.ValueEquals(Str("i"), Str("I")));
            Assert.False(DudeValue.ValueEquals(Str("i"), Str("\u0130")));
            Assert.False(DudeValue.ValueEquals(Str("I"), Str("\u0131")));
            Assert.True(DudeValue.ValueEquals(Str("IS"), Str("IS")));
        });
    }

    [Fact]
    public void ValueEquals_BoolAndNull()
    {
        Assert.True(DudeValue.ValueEquals(DudeBool.True, DudeBool.From(true)));
        Assert.False(DudeValue.ValueEquals(DudeBool.True, DudeBool.False));
        Assert.True(DudeValue.ValueEquals(DudeNull.Instance, DudeNull.Instance));
    }

    public static TheoryData<string, DudeValue, DudeValue> NoCoercionCases => new()
    {
        { "1 vs \"1\"", Num(1), Str("1") },
        { "0 vs BUMMER", Num(0), DudeBool.False },
        { "1 vs FAR OUT", Num(1), DudeBool.True },
        { "0 vs NOSSING", Num(0), DudeNull.Instance },
        { "\"\" vs NOSSING", Str(""), DudeNull.Instance },
        { "BUMMER vs NOSSING", DudeBool.False, DudeNull.Instance },
        { "[] vs \"\"", new DudeList(), Str("") },
        { "[] vs NOSSING", new DudeList(), DudeNull.Instance },
        { "[1] vs 1", List(Num(1)), Num(1) },
        { "\"FAR OUT\" vs FAR OUT", Str("FAR OUT"), DudeBool.True },
    };

    [Theory]
    [MemberData(nameof(NoCoercionCases))]
    public void ValueEquals_DifferentTypes_AreNeverEqual(string label, DudeValue a, DudeValue b)
    {
        Assert.False(DudeValue.ValueEquals(a, b), label);
        Assert.False(DudeValue.ValueEquals(b, a), label);
    }

    [Fact]
    public void ValueEquals_Lists_CompareStructurally()
    {
        var a = List(Num(1), Str("two"), List(Num(3), DudeBool.True));
        var b = List(Num(1), Str("two"), List(Num(3), DudeBool.True));

        Assert.True(DudeValue.ValueEquals(a, b));
        Assert.True(DudeValue.ValueEquals(new DudeList(), new DudeList()));
        Assert.True(DudeValue.ValueEquals(a, a));
    }

    [Fact]
    public void ValueEquals_Lists_DifferInLengthOrderOrContent()
    {
        Assert.False(DudeValue.ValueEquals(List(Num(1)), List(Num(1), Num(2))));
        Assert.False(DudeValue.ValueEquals(List(Num(1), Num(2)), List(Num(2), Num(1))));
        Assert.False(DudeValue.ValueEquals(List(Num(1), List(Num(2))), List(Num(1), List(Num(3)))));
        Assert.False(DudeValue.ValueEquals(List(Num(1)), List(Str("1"))));
        Assert.False(DudeValue.ValueEquals(List(new DudeList()), new DudeList()));
    }

    [Fact]
    public void ValueEquals_SharedButAcyclicSublists_AreFullyCompared()
    {
        var shared = List(Num(1));

        Assert.True(DudeValue.ValueEquals(List(shared, shared), List(List(Num(1)), List(Num(1)))));
        Assert.False(DudeValue.ValueEquals(List(shared, shared), List(List(Num(1)), List(Num(2)))));
    }

    [Fact]
    public void ValueEquals_FunctionsAndBuiltIns_CompareByReference()
    {
        var function = new DudeFunction("greet");
        var builtIn = new DudeBuiltIn("STRANDS");

        Assert.True(DudeValue.ValueEquals(function, function));
        Assert.False(DudeValue.ValueEquals(function, new DudeFunction("greet")));
        Assert.True(DudeValue.ValueEquals(builtIn, builtIn));
        Assert.False(DudeValue.ValueEquals(builtIn, new DudeBuiltIn("STRANDS")));
        Assert.False(DudeValue.ValueEquals(new DudeFunction("STRANDS"), new DudeBuiltIn("STRANDS")));
        Assert.True(DudeValue.ValueEquals(List(function), List(function)));
    }

    [Fact]
    public void ValueEquals_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => DudeValue.ValueEquals(null!, Num(1)));
        Assert.Throws<ArgumentNullException>(() => DudeValue.ValueEquals(Num(1), null!));
    }

    [Fact]
    public void ValueEquals_SelfContainingLists_TerminateAndCountAsEqual()
    {
        var x = List(Num(1));
        x.Items.Add(x);
        var y = List(Num(1));
        y.Items.Add(y);

        Assert.True(DudeValue.ValueEquals(x, x));
        Assert.True(DudeValue.ValueEquals(x, y));
    }

    [Fact]
    public void ValueEquals_SelfContainingLists_StillNoticeDifferences()
    {
        var x = List(Num(1));
        x.Items.Add(x);
        var differentLeaf = List(Num(2));
        differentLeaf.Items.Add(differentLeaf);
        var differentLength = List(Num(1), Num(1));
        differentLength.Items.Add(differentLength);

        Assert.False(DudeValue.ValueEquals(x, differentLeaf));
        Assert.False(DudeValue.ValueEquals(x, differentLength));
    }

    [Fact]
    public void ValueEquals_MutuallyContainingLists_Terminate()
    {
        var a = new DudeList();
        var b = new DudeList();
        a.Items.Add(b);
        b.Items.Add(a);
        var c = new DudeList();
        var d = new DudeList();
        c.Items.Add(d);
        d.Items.Add(c);

        Assert.True(DudeValue.ValueEquals(a, c));
    }

    [Fact]
    public void ValueEquals_CyclesOfDifferentShape_AreEqualWhenTheyUnfoldTheSame()
    {
        var x = new DudeList();
        x.Items.Add(x);
        var y = new DudeList();
        var wrapper = List(y);
        y.Items.Add(wrapper);

        // x is [[[...]]] forever and so is y, so no difference is ever found.
        Assert.True(DudeValue.ValueEquals(x, y));
    }

    [Fact]
    public void ValueEquals_ManySharedSublists_FinishesQuickly()
    {
        // Each level holds the previous one twice: a naive walk would do 2^100 comparisons.
        var a = new DudeList();
        var b = new DudeList();
        for (var i = 0; i < 100; i++)
        {
            a = List(a, a);
            b = List(b, b);
        }

        Assert.True(DudeValue.ValueEquals(a, b));
    }

    [Fact]
    public void ValueEquals_AtMaxValueDepth_Works()
    {
        Assert.True(DudeValue.ValueEquals(Nest(128), Nest(128)));
        Assert.False(DudeValue.ValueEquals(Nest(128), List(Num(1))));
    }

    [Fact]
    public void ValueEquals_PastMaxValueDepth_RaisesTheNestingDepthGuard()
    {
        var exception = Assert.Throws<DudeRuntimeException>(() => DudeValue.ValueEquals(Nest(129), Nest(129)));

        Assert.Equal(NestingDepth128Message, exception.Message);
    }

    [Fact]
    public void ValueEquals_PastMaxValueDepth_RaisesEvenWhenBothSidesAreTheSameList()
    {
        var deep = Nest(129);

        Assert.Throws<DudeRuntimeException>(() => DudeValue.ValueEquals(deep, deep));
    }

    [Fact]
    public void ValueEquals_SharedSublistReachedAgainPastTheLimit_RaisesWhicheverSideComesFirst()
    {
        // The same 100-level list sits at level 2 and again at level 41, where it reaches level 140.
        var shared = Nest(100);
        var buried = shared;
        for (var i = 0; i < 39; i++)
        {
            buried = List(buried);
        }

        var shallowFirst = List(shared, buried);
        var deepFirst = List(buried, shared);

        Assert.Throws<DudeRuntimeException>(() => DudeValue.ValueEquals(deepFirst, deepFirst));
        Assert.Throws<DudeRuntimeException>(() => DudeValue.ValueEquals(shallowFirst, shallowFirst));
    }

    [Fact]
    public void ValueEquals_SharedSublistReachedAgainExactlyAtTheLimit_Works()
    {
        var shared = Nest(100);
        var buried = shared;
        for (var i = 0; i < 27; i++)
        {
            buried = List(buried);
        }

        var list = List(shared, buried);

        Assert.True(DudeValue.ValueEquals(list, list));
    }

    [Fact]
    public void CycleThroughExactly128Lists_ComparesAndDisplays()
    {
        // The only thing at level 129 is the way back to the first list, which is a cycle, not nesting.
        var first = new DudeList();
        var list = first;
        for (var i = 1; i < 128; i++)
        {
            list = List(list);
        }

        first.Items.Add(list);

        Assert.True(DudeValue.ValueEquals(list, list));
        Assert.Equal(new string('[', 128) + "[...]" + new string(']', 128), list.ToDisplayString());
    }

    // ------------------------------------------------------------------- display

    public static TheoryData<double, string> NumberDisplayCases => new()
    {
        { 0, "0" },
        { -0.0, "0" },
        { 1, "1" },
        { -3, "-3" },
        { 42, "42" },
        { 3.14, "3.14" },
        { -2.5, "-2.5" },
        { 0.1, "0.1" },
        { 0.1 + 0.2, "0.30000000000000004" },
        { 1234567.5, "1234567.5" },
        { 9007199254740992, "9007199254740992" },
        { 0.001, "0.001" },
        { double.NaN, "NaN" },
        { double.PositiveInfinity, "Infinity" },
        { double.NegativeInfinity, "-Infinity" },
    };

    [Theory]
    [MemberData(nameof(NumberDisplayCases))]
    public void ToDisplayString_Numbers(double value, string expected)
    {
        Assert.Equal(expected, Num(value).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_NegativeZero_IsZero_AlsoInsideLists()
    {
        Assert.Equal("0", Num(-0.0).ToDisplayString());
        Assert.Equal("[0]", List(Num(-0.0)).ToDisplayString());
    }

    public static TheoryData<double, string> ExponentFreeCases => new()
    {
        { 1e16, "10000000000000000" },
        { 1e21, "1000000000000000000000" },
        { -1e21, "-1000000000000000000000" },
        { 1.5e300, "15" + new string('0', 299) },
        { 1.2345678901234568E+17, "123456789012345680" },
        { 0.0001, "0.0001" },
        { 0.00001, "0.00001" },
        { 1e-7, "0.0000001" },
        { -1.5e-7, "-0.00000015" },
        { 1.234e-10, "0.0000000001234" },
    };

    [Theory]
    [MemberData(nameof(ExponentFreeCases))]
    public void ToDisplayString_Numbers_NeverUseExponentNotation(double value, string expected)
    {
        Assert.Equal(expected, Num(value).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_ExtremeNumbers_HaveNoExponentAndReadBackExactly()
    {
        foreach (var value in new[] { double.MaxValue, double.MinValue, double.Epsilon, -double.Epsilon, 1e100, 5e-324 })
        {
            var text = Num(value).ToDisplayString();

            Assert.DoesNotContain('E', text);
            Assert.Equal(value, double.Parse(text, CultureInfo.InvariantCulture));
        }
    }

    [Fact]
    public void ToDisplayString_Strings_AreRawAtTopLevel()
    {
        Assert.Equal("hello", Str("hello").ToDisplayString());
        Assert.Equal("say \"hi\"\\", Str("say \"hi\"\\").ToDisplayString());
        Assert.Equal("", Str("").ToDisplayString());
        Assert.Equal("a\nb", Str("a\nb").ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_Strings_AreQuotedInsideLists()
    {
        Assert.Equal("[\"two\"]", List(Str("two")).ToDisplayString());
        Assert.Equal("[\"\"]", List(Str("")).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_StringsInLists_AreEscaped()
    {
        var list = List(Str("a\"b"), Str("c\\d"), Str("line\nbreak"), Str("tab\t"), Str("cr\r"));

        Assert.Equal("[\"a\\\"b\", \"c\\\\d\", \"line\\nbreak\", \"tab\\t\", \"cr\\r\"]", list.ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_CurlyDoubleQuotesInListStrings_AreEscaped()
    {
        var list = List(Str("\u201Cquoted\u201D"));

        Assert.Equal("[\"\\\u201Cquoted\\\u201D\"]", list.ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_ApostrophesAndCurlySingleQuotes_AreNotEscaped()
    {
        Assert.Equal("[\"it's \u2019 \u2018\"]", List(Str("it's \u2019 \u2018")).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_BoolNullFunctionBuiltIn()
    {
        Assert.Equal("FAR OUT", DudeBool.True.ToDisplayString());
        Assert.Equal("BUMMER", DudeBool.False.ToDisplayString());
        Assert.Equal("NOSSING", DudeNull.Instance.ToDisplayString());
        Assert.Equal("<function greet>", new DudeFunction("greet").ToDisplayString());
        Assert.Equal("<built-in STRANDS>", new DudeBuiltIn("STRANDS").ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_Lists()
    {
        Assert.Equal("[]", new DudeList().ToDisplayString());
        Assert.Equal("[1, \"two\", FAR OUT]", List(Num(1), Str("two"), DudeBool.True).ToDisplayString());
        Assert.Equal("[1, [2, [3]], []]", List(Num(1), List(Num(2), List(Num(3))), new DudeList()).ToDisplayString());
        Assert.Equal(
            "[NOSSING, BUMMER, <function f>, <built-in STRANDS>]",
            List(DudeNull.Instance, DudeBool.False, new DudeFunction("f"), new DudeBuiltIn("STRANDS")).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_ListsShareReferences_Visibly()
    {
        var list = List(Num(1));
        var alias = list;
        alias.Items.Add(Num(2));

        Assert.Equal("[1, 2]", list.ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_SelfContainingList_PrintsTheInnerReferenceAsEllipsis()
    {
        var x = List(Num(1));
        x.Items.Add(x);
        var onlySelf = new DudeList();
        onlySelf.Items.Add(onlySelf);

        Assert.Equal("[1, [...]]", x.ToDisplayString());
        Assert.Equal("[[...]]", onlySelf.ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_MutuallyContainingLists_PrintEachOnceThenEllipsis()
    {
        var a = new DudeList();
        var b = new DudeList();
        a.Items.Add(b);
        b.Items.Add(a);

        Assert.Equal("[[[...]]]", a.ToDisplayString());
        Assert.Equal("[[[...]]]", b.ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_SharedButAcyclicSublist_PrintsInFullEachTime()
    {
        var shared = List(Num(1));

        Assert.Equal("[[1], [1]]", List(shared, shared).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_SelfContainingList_DoesNotChangeAfterwards()
    {
        var x = List(Num(1));
        x.Items.Add(x);

        Assert.Equal(x.ToDisplayString(), x.ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_At128Levels_Prints()
    {
        var expected = new string('[', 128) + new string(']', 128);

        Assert.Equal(expected, Nest(128).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_At129Levels_RaisesTheNestingDepthGuard()
    {
        var exception = Assert.Throws<DudeRuntimeException>(() => Nest(129).ToDisplayString());

        Assert.Equal(NestingDepth128Message, exception.Message);
        Assert.Null(exception.Span);
    }

    [Fact]
    public void ToDisplayString_AfterTheGuardFires_StillWorks()
    {
        Assert.Throws<DudeRuntimeException>(() => Nest(129).ToDisplayString());

        Assert.Equal("[[]]", Nest(2).ToDisplayString());
    }

    private static DudeList Zeros(int count) => new(Enumerable.Repeat<DudeValue>(Num(0), count));

    [Fact]
    public void ToDisplayString_Exactly10000Elements_PrintsInFull()
    {
        Assert.Equal("[" + string.Join(", ", Enumerable.Repeat("0", 10_000)) + "]", Zeros(10_000).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_Past10000Elements_StopsAndEndsWithAnEllipsis()
    {
        var expected = "[" + string.Join(", ", Enumerable.Repeat("0", 10_000)) + ", ...";

        Assert.Equal(expected, Zeros(10_001).ToDisplayString());
        Assert.Equal(expected, Zeros(50_000).ToDisplayString());
    }

    [Fact]
    public void ToDisplayString_CountsElementsOfEveryNestedList()
    {
        // Two inner lists plus their contents: 2 + 4,999 + 4,999 is exactly 10,000.
        var full = List(Zeros(4_999), Zeros(4_999)).ToDisplayString();
        var cut = List(Zeros(4_999), Zeros(5_000)).ToDisplayString();

        Assert.EndsWith("0, 0]]", full, StringComparison.Ordinal);
        Assert.DoesNotContain("...", full, StringComparison.Ordinal);
        Assert.Equal(full[..^2] + ", ...", cut);
    }

    [Fact]
    public void ToDisplayString_WhenTheBudgetEndsRightBeforeANestedList_StillEndsWithAnEllipsis()
    {
        // The inner list is element 10,000, so it opens but none of its own elements fit.
        var list = Zeros(9_999);
        list.Items.Add(List(Num(1)));

        Assert.EndsWith("0, [...", list.ToDisplayString(), StringComparison.Ordinal);
    }

    [Fact]
    public void ToDisplayString_ManySharedSublists_FinishesQuicklyAndIsCutShort()
    {
        // Each level holds the previous one twice: printing it in full would take 2^100 elements.
        var list = new DudeList();
        for (var i = 0; i < 100; i++)
        {
            list = List(list, list);
        }

        var text = list.ToDisplayString();

        Assert.StartsWith(new string('[', 101) + "]", text, StringComparison.Ordinal);
        Assert.EndsWith("...", text, StringComparison.Ordinal);
        Assert.InRange(text.Length, 10_000, 50_000);
    }

    [Fact]
    public void ToDisplayString_EachCallGetsAFreshBudget()
    {
        var list = Zeros(10_000);

        Assert.Equal(list.ToDisplayString(), list.ToDisplayString());
        Assert.EndsWith("]", list.ToDisplayString(), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void ToDisplayString_IsTheSameInEveryCulture(string culture)
    {
        InCulture(culture, () =>
        {
            Assert.Equal("3.14", Num(3.14).ToDisplayString());
            Assert.Equal("-2.5", Num(-2.5).ToDisplayString());
            Assert.Equal("1234567.5", Num(1234567.5).ToDisplayString());
            Assert.Equal("0", Num(-0.0).ToDisplayString());
            Assert.Equal("NaN", Num(double.NaN).ToDisplayString());
            Assert.Equal("Infinity", Num(double.PositiveInfinity).ToDisplayString());
            Assert.Equal("-Infinity", Num(double.NegativeInfinity).ToDisplayString());
            Assert.Equal("0.00001", Num(0.00001).ToDisplayString());
            Assert.Equal("[3.14, \"x\", FAR OUT]", List(Num(3.14), Str("x"), DudeBool.True).ToDisplayString());
        });
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("fr-FR")]
    public void ToDisplayString_UsesADotEvenWhenTheHostUsesACommaDecimalSeparator(string culture)
    {
        InCulture(culture, () =>
        {
            // Proves the culture is really active before checking that Dudelang ignores it.
            Assert.Equal("3,14", 3.14.ToString(CultureInfo.CurrentCulture));

            Assert.Equal("3.14", Num(3.14).ToDisplayString());
            Assert.Equal("[3.14, 2.5]", List(Num(3.14), Num(2.5)).ToDisplayString());
        });
    }

    [Fact]
    public void ToDisplayString_UnderTurkish_KeepsDottedAndDotlessIAsWritten()
    {
        InCulture("tr-TR", () =>
        {
            // Proves the culture is really active: Turkish upper-cases i to a dotted capital I.
            Assert.Equal("\u0130", "i".ToUpper(CultureInfo.CurrentCulture));

            Assert.Equal("[\"is in\", FAR OUT, NOSSING]", List(Str("is in"), DudeBool.True, DudeNull.Instance).ToDisplayString());
            Assert.Equal("<function item>", new DudeFunction("item").ToDisplayString());
        });
    }

    // ------------------------------------------------------- host stack backstop

    [Fact]
    public void ToDisplayString_WhenTheHostStackRunsLow_RaisesTheNestingDepthGuard()
    {
        var exception = RunWithAlmostNoStackLeft(() => Assert.Throws<DudeRuntimeException>(() => Nest(100).ToDisplayString()));

        Assert.Equal(NestingDepth128Message, exception.Message);
    }

    [Fact]
    public void ValueEquals_WhenTheHostStackRunsLow_RaisesTheNestingDepthGuard()
    {
        var exception = RunWithAlmostNoStackLeft(
            () => Assert.Throws<DudeRuntimeException>(() => DudeValue.ValueEquals(Nest(100), Nest(100))));

        Assert.Equal(NestingDepth128Message, exception.Message);
    }

    /// <summary>
    /// Runs <paramref name="action"/> on a small-stack thread after recursing until
    /// <see cref="RuntimeHelpers.TryEnsureSufficientExecutionStack"/> says the stack is nearly spent.
    /// </summary>
    private static T RunWithAlmostNoStackLeft<T>(Func<T> action)
    {
        T? result = default;
        Exception? failure = null;

        var thread = new Thread(
            () =>
            {
                try
                {
                    result = ConsumeStackThenRun(action);
                }
                catch (Exception e)
                {
                    failure = e;
                }
            },
            maxStackSize: 1024 * 1024);
        thread.Start();
        thread.Join();

        if (failure is not null)
        {
            throw new InvalidOperationException("The small-stack thread failed.", failure);
        }

        return result!;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static T ConsumeStackThenRun<T>(Func<T> action)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return action();
        }

        Span<byte> padding = stackalloc byte[512];
        padding[0] = 1;
        var value = ConsumeStackThenRun(action);
        GC.KeepAlive(padding.ToArray());
        return value;
    }
}
