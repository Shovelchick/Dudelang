using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Dudelang.Core.Diagnostics;

namespace Dudelang.Core.Runtime;

/// <summary>
/// A Dudelang runtime value. The hierarchy is closed (every subtype is sealed and lives in this file)
/// and deliberately does not use record equality: use <see cref="ValueEquals"/>, which follows the
/// language rules (no coercion, structural lists, cycle-safe, depth-limited).
/// </summary>
public abstract class DudeValue
{
    private protected DudeValue()
    {
    }

    /// <summary>Falsy: BUMMER, NOSSING, 0 (and -0), "", NaN and an empty list. Everything else is truthy.</summary>
    public abstract bool IsTruthy();

    /// <summary>
    /// The display string, always culture-independent. Strings print raw at top level and quoted inside lists.
    /// Throws the nesting-depth guard for lists nested deeper than <see cref="DudeLimits.MaxValueDepth"/>.
    /// </summary>
    public string ToDisplayString()
    {
        if (this is not DudeList list)
        {
            return DisplayScalar(this, quoteStrings: false);
        }

        var builder = new StringBuilder();
        try
        {
            AppendList(builder, list, 1, new HashSet<DudeList>(ReferenceEqualityComparer.Instance));
        }
        catch (InsufficientExecutionStackException)
        {
            // The host stack ran low before the limit: report it the same way, so the process survives.
            throw NestingDepthExceeded();
        }

        return builder.ToString();
    }

    /// <summary>
    /// The language's <c>IS</c>. Different types are never equal; numbers compare by value (NaN equals
    /// nothing, not even itself); strings compare ordinally; lists compare structurally, so even a list
    /// compared with itself is unequal if it holds NaN; functions and built-ins compare by reference.
    /// A pair of lists already being compared counts as equal, which makes cycles safe.
    /// </summary>
    public static bool ValueEquals(DudeValue a, DudeValue b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        if (a is not DudeList firstList || b is not DudeList secondList)
        {
            return a is not DudeList && b is not DudeList && ScalarEquals(a, b);
        }

        try
        {
            // DudeList does not override Equals, so the tuple comparer sees reference identity.
            return ListEquals(firstList, secondList, 1, []);
        }
        catch (InsufficientExecutionStackException)
        {
            throw NestingDepthExceeded();
        }
    }

    private static DudeRuntimeException NestingDepthExceeded() =>
        new(Messages.NestingDepthGuard(DudeLimits.MaxValueDepth));

    private static bool ScalarEquals(DudeValue a, DudeValue b) => (a, b) switch
    {
        (DudeNumber x, DudeNumber y) => x.Value == y.Value,
        (DudeString x, DudeString y) => string.Equals(x.Value, y.Value, StringComparison.Ordinal),
        (DudeBool x, DudeBool y) => x.Value == y.Value,
        (DudeNull, DudeNull) => true,
        (DudeFunction, DudeFunction) or (DudeBuiltIn, DudeBuiltIn) => ReferenceEquals(a, b),
        _ => false,
    };

    // A pair is added when first reached and never removed. If it was reached before, it is either in
    // progress (a cycle, so equal by assumption) or already proven equal; a mismatch ends the whole
    // comparison at once, so a "false" pair is never revisited. This also keeps shared sub-lists linear.
    private static bool ListEquals(
        DudeList a,
        DudeList b,
        int depth,
        HashSet<(DudeList, DudeList)> seen)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        if (depth > DudeLimits.MaxValueDepth)
        {
            throw NestingDepthExceeded();
        }

        if (!seen.Add((a, b)))
        {
            return true;
        }

        if (a.Items.Count != b.Items.Count)
        {
            return false;
        }

        for (var i = 0; i < a.Items.Count; i++)
        {
            var x = a.Items[i];
            var y = b.Items[i];

            var equal = (x, y) switch
            {
                (DudeList xl, DudeList yl) => ListEquals(xl, yl, depth + 1, seen),
                (DudeList, _) or (_, DudeList) => false,
                _ => ScalarEquals(x, y),
            };

            if (!equal)
            {
                return false;
            }
        }

        return true;
    }

    // ancestors holds the lists currently being printed (the path from the root), so a list that
    // contains itself prints [...] while a list that is merely shared prints in full each time.
    private static void AppendList(StringBuilder builder, DudeList list, int depth, HashSet<DudeList> ancestors)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        if (!ancestors.Add(list))
        {
            builder.Append("[...]");
            return;
        }

        if (depth > DudeLimits.MaxValueDepth)
        {
            throw NestingDepthExceeded();
        }

        builder.Append('[');
        for (var i = 0; i < list.Items.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(", ");
            }

            if (list.Items[i] is DudeList inner)
            {
                AppendList(builder, inner, depth + 1, ancestors);
            }
            else
            {
                builder.Append(DisplayScalar(list.Items[i], quoteStrings: true));
            }
        }

        builder.Append(']');
        ancestors.Remove(list);
    }

    private static string DisplayScalar(DudeValue value, bool quoteStrings) => value switch
    {
        DudeNumber number => DudeNumber.Format(number.Value),
        DudeString text => quoteStrings ? Quote(text.Value) : text.Value,
        DudeBool boolean => boolean.Value ? "FAR OUT" : "BUMMER",
        DudeNull => "NOSSING",
        DudeFunction function => $"<function {function.Name}>",
        DudeBuiltIn builtIn => $"<built-in {builtIn.Name}>",
        _ => throw new InvalidOperationException($"Unhandled value type {value.GetType().Name}."),
    };

    // Strings inside lists are shown with the same escapes the lexer accepts, so the output reads back
    // as a literal. Both curly double quotes are escaped as well because either one can close a string.
    private static string Quote(string text)
    {
        var builder = new StringBuilder(text.Length + 2);
        builder.Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '"': builder.Append("\\\""); break;
                case '\u201C': builder.Append("\\\u201C"); break;
                case '\u201D': builder.Append("\\\u201D"); break;
                case '\\': builder.Append("\\\\"); break;
                case '\n': builder.Append("\\n"); break;
                case '\r': builder.Append("\\r"); break;
                case '\t': builder.Append("\\t"); break;
                default: builder.Append(c); break;
            }
        }

        builder.Append('"');
        return builder.ToString();
    }
}

/// <summary>A 64-bit floating-point number.</summary>
public sealed class DudeNumber : DudeValue
{
    public DudeNumber(double value)
    {
        Value = value;
    }

    public double Value { get; }

    public override bool IsTruthy() => Value != 0 && !double.IsNaN(Value);

    /// <summary>
    /// The language's number display: shortest round-trip digits with <c>.</c> as the decimal separator,
    /// never an exponent (Dudelang has no exponent syntax), whole numbers without a decimal point, and
    /// negative zero as <c>0</c> (.NET would print <c>-0</c>).
    /// </summary>
    public static string Format(double value)
    {
        if (double.IsNaN(value))
        {
            return "NaN";
        }

        if (double.IsPositiveInfinity(value))
        {
            return "Infinity";
        }

        if (double.IsNegativeInfinity(value))
        {
            return "-Infinity";
        }

        if (value == 0)
        {
            return "0";
        }

        var text = value.ToString("R", CultureInfo.InvariantCulture);
        var exponentAt = text.IndexOf('E', StringComparison.Ordinal);
        return exponentAt < 0 ? text : ExpandExponent(text, exponentAt);
    }

    // Turns "-1.2345E+21" or "1E-07" into plain digits without losing or adding any digit.
    private static string ExpandExponent(string text, int exponentAt)
    {
        var negative = text[0] == '-';
        var mantissa = text.AsSpan(negative ? 1 : 0, exponentAt - (negative ? 1 : 0));
        var exponent = int.Parse(text.AsSpan(exponentAt + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

        var point = mantissa.IndexOf('.');
        var digits = point < 0 ? mantissa.ToString() : string.Concat(mantissa[..point], mantissa[(point + 1)..]);
        var integerLength = (point < 0 ? mantissa.Length : point) + exponent;

        var builder = new StringBuilder();
        if (negative)
        {
            builder.Append('-');
        }

        if (integerLength <= 0)
        {
            builder.Append("0.").Append('0', -integerLength).Append(digits);
        }
        else if (integerLength >= digits.Length)
        {
            builder.Append(digits).Append('0', integerLength - digits.Length);
        }
        else
        {
            builder.Append(digits, 0, integerLength).Append('.').Append(digits, integerLength, digits.Length - integerLength);
        }

        return builder.ToString();
    }
}

/// <summary>A string: a sequence of UTF-16 code units, like a .NET string.</summary>
public sealed class DudeString : DudeValue
{
    public DudeString(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Value = value;
    }

    public string Value { get; }

    public override bool IsTruthy() => Value.Length > 0;
}

/// <summary>FAR OUT or BUMMER. Use <see cref="True"/>, <see cref="False"/> or <see cref="From"/>.</summary>
public sealed class DudeBool : DudeValue
{
    public static readonly DudeBool True = new(true);

    public static readonly DudeBool False = new(false);

    private DudeBool(bool value)
    {
        Value = value;
    }

    public bool Value { get; }

    public static DudeBool From(bool value) => value ? True : False;

    public override bool IsTruthy() => Value;
}

/// <summary>NOSSING. Use <see cref="Instance"/>.</summary>
public sealed class DudeNull : DudeValue
{
    public static readonly DudeNull Instance = new();

    private DudeNull()
    {
    }

    public override bool IsTruthy() => false;
}

/// <summary>
/// A mutable list. Lists are shared by reference, so assigning or passing one aliases it. The items are
/// exposed directly because the interpreter mutates them (index assignment, <c>SLIP</c>).
/// </summary>
public sealed class DudeList : DudeValue
{
    public DudeList()
    {
        Items = [];
    }

    public DudeList(IEnumerable<DudeValue> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        Items = [.. items];
    }

    public List<DudeValue> Items { get; }

    public override bool IsTruthy() => Items.Count > 0;
}

/// <summary>
/// A user-defined function. Only the name exists so far; the declaration and captured scope arrive
/// with the interpreter (Step 5B). Functions compare by reference.
/// </summary>
public sealed class DudeFunction : DudeValue
{
    public DudeFunction(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }

    public string Name { get; }

    public override bool IsTruthy() => true;
}

/// <summary>
/// A standard-library function such as <c>STRANDS</c>. Only the name exists so far; the implementation
/// arrives with the built-ins (Step 5B). Built-ins compare by reference.
/// </summary>
public sealed class DudeBuiltIn : DudeValue
{
    public DudeBuiltIn(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }

    public string Name { get; }

    public override bool IsTruthy() => true;
}
