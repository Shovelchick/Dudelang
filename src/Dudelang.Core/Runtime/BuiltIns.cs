using System.Globalization;
using System.Text.RegularExpressions;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Parsing;

namespace Dudelang.Core.Runtime;

/// <summary>The standard library (plan §3 Built-in Standard Library).</summary>
internal static partial class BuiltIns
{
    // 2^53: every whole number up to here is exact in a double.
    private const double MaxExactInteger = 9_007_199_254_740_992;

    /// <summary>Declares every built-in as a constant in <paramref name="root"/>.</summary>
    public static void DeclareIn(DudeEnvironment root, InterpreterOptions options)
    {
        Declare("WHITE_RUSSIAN", 1, WhiteRussian);
        Declare("BONES_OR_CLAMS", 1, BonesOrClams);
        Declare("STRANDS", 1, Strands);
        Declare("SOMETIMES_YOU_EAT_THE_BAR", 2, (arguments, call) => SometimesYouEatTheBar(arguments, call, options.Random));
        Declare("SHOMER_SHABBAS", 1, (arguments, call) => ShomerShabbas(arguments, call, options.Sleep));

        // The location would only show up in a redeclaration error, and these names are all different.
        void Declare(string name, int parameterCount, BuiltInBody body) =>
            root.Declare(name, new DudeBuiltIn(name, parameterCount, body), isConstant: true, new SourceSpan(1, 1, 0));
    }

    private static DudeString WhiteRussian(IReadOnlyList<DudeValue> arguments, CallExpr call) =>
        new(Interpreter.Display(arguments[0], call.Arguments[0].Span));

    private static DudeNumber BonesOrClams(IReadOnlyList<DudeValue> arguments, CallExpr call)
    {
        var span = call.Arguments[0].Span;
        switch (arguments[0])
        {
            case DudeNumber number:
                return number;
            case DudeBool boolean:
                return new DudeNumber(boolean.Value ? 1 : 0);
            case DudeString text:
                return ParseNumber(text.Value) is { } value
                    ? new DudeNumber(value)
                    : throw Interpreter.TypeMismatch(Messages.NotNumericDetail(DudeString.Quote(text.Value)), span);
            default:
                throw Interpreter.TypeMismatch(Messages.BonesOrClamsDetail(arguments[0].TypeDescription), span);
        }
    }

    private static DudeNumber Strands(IReadOnlyList<DudeValue> arguments, CallExpr call) => arguments[0] switch
    {
        DudeList list => new DudeNumber(list.Items.Count),
        DudeString text => new DudeNumber(text.Value.Length),
        var other => throw Interpreter.TypeMismatch(
            Messages.StrandsDetail(other.TypeDescription),
            call.Arguments[0].Span),
    };

    private static DudeNumber SometimesYouEatTheBar(IReadOnlyList<DudeValue> arguments, CallExpr call, Random random)
    {
        var min = Bound(0);
        var max = Bound(1);
        if (min > max)
        {
            throw Interpreter.TypeMismatch(
                Messages.RandomOrderDetail(DudeNumber.Format(min), DudeNumber.Format(max)),
                call.Span);
        }

        return new DudeNumber(random.NextInt64(min, max + 1));

        long Bound(int position) =>
            (long)(WholeNumber(arguments[position], -MaxExactInteger, MaxExactInteger) ?? throw Interpreter.TypeMismatch(
                Messages.RandomBoundDetail(Describe(arguments[position])),
                call.Arguments[position].Span));
    }

    private static DudeNull ShomerShabbas(IReadOnlyList<DudeValue> arguments, CallExpr call, Action<int> sleep)
    {
        var milliseconds = WholeNumber(arguments[0], 0, int.MaxValue) ?? throw Interpreter.TypeMismatch(
            Messages.SleepDetail(Describe(arguments[0])),
            call.Arguments[0].Span);

        sleep((int)milliseconds);
        return DudeNull.Instance;
    }

    // ---- Helpers ----

    // Null for anything but a whole number in the range; NaN and the infinities aren't whole.
    private static double? WholeNumber(DudeValue value, double min, double max) =>
        value is DudeNumber { Value: var number } && double.IsInteger(number) && number >= min && number <= max
            ? number
            : null;

    private static string Describe(DudeValue value) =>
        value is DudeNumber number ? DudeNumber.Format(number.Value) : value.TypeDescription;

    // Null if the text isn't a number, or is too large for a finite one.
    private static double? ParseNumber(string text)
    {
        var match = NumericString.Match(text);
        if (!match.Success)
        {
            return null;
        }

        var value = double.Parse(
            match.Groups[1].ValueSpan,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture);
        return double.IsFinite(value) ? value : null;
    }

    // A number literal with an optional sign. Only the whitespace that source code allows may surround it.
    [GeneratedRegex(@"\A[ \t\r\n]*([+-]?[0-9]+(?:\.[0-9]+)?)[ \t\r\n]*\z", RegexOptions.CultureInvariant)]
    private static partial Regex NumericString { get; }
}
