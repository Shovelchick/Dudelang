using System.Globalization;
using System.Text;

namespace Dudelang.Core.Diagnostics;

/// <summary>
/// Every themed diagnostic template from plan §3, word for word. Each <c>...Template</c> constant holds
/// the text with <c>{placeholders}</c>; the method with the matching name fills it in. Keeping all the
/// text here lets tests and docs refer to a single source.
/// </summary>
public static class Messages
{
    // ---- Syntax errors (reported before anything runs) ----

    public const string GeneralSyntaxErrorTemplate =
        "Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})";

    public const string UnterminatedBlockDetailTemplate =
        "Missing SHUT THE FUCK UP DONNY for the block opened at line {line}";

    public const string ParseDepthDetailTemplate = "Nested deeper than {max} levels";

    public const string BreakContinueOutsideLoopTemplate =
        "You're not even bowling, Dude. '{keyword}' only works inside a loop.";

    public const string ReturnOutsideFunctionTemplate =
        "This is a very complicated case, Maude. '{keyword}' only works inside a function.";

    // ---- Runtime errors (DudeRuntimeException, catchable) ----

    public const string UndefinedVariableTemplate =
        "Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.";

    public const string RedeclarationTemplate =
        "That's just, like, your opinion, man. '{name}' is already declared in this scope.";

    public const string ConstantReassignmentTemplate =
        "Across this line you do not cross, Dude! '{name}' was drawn in the sand.";

    public const string DivisionByZero =
        "Mark it zero! Division by zero—you're entering a world of pain.";

    public const string TypeMismatchTemplate = "Obviously you're not a golfer. {detail}";

    public const string IndexOutOfBoundsTemplate = "Over the line, Smokey! Index {index} is out of bounds.";

    public const string WrongArgumentCountTemplate =
        "What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.";

    public const string NotCallableTemplate =
        "Forget it, Donny. You're out of your element—'{name}' is not callable.";

    public const string AssertionFailed =
        "Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.";

    public const string StackOverflowGuardTemplate =
        "Nothing is fucked?! Maximum recursion depth ({max}) exceeded.";

    public const string NestingDepthGuardTemplate =
        "Nothing is fucked?! Maximum nesting depth ({max}) exceeded.";

    // ---- Formatters ----

    public static string GeneralSyntaxError(string detail) =>
        Fill(GeneralSyntaxErrorTemplate, ("detail", detail));

    /// <summary>The unterminated-block error: the general template with its own detail, located at the opener.</summary>
    public static string UnterminatedBlock(int openerLine) =>
        GeneralSyntaxError(Fill(UnterminatedBlockDetailTemplate, ("line", Number(openerLine))));

    /// <summary>The source-nesting error: the general template with its own detail.</summary>
    public static string ParseDepthExceeded(int max) =>
        GeneralSyntaxError(Fill(ParseDepthDetailTemplate, ("max", Number(max))));

    public static string BreakContinueOutsideLoop(string keyword) =>
        Fill(BreakContinueOutsideLoopTemplate, ("keyword", keyword));

    public static string ReturnOutsideFunction(string keyword) =>
        Fill(ReturnOutsideFunctionTemplate, ("keyword", keyword));

    public static string UndefinedVariable(string name) =>
        Fill(UndefinedVariableTemplate, ("name", name));

    public static string Redeclaration(string name) =>
        Fill(RedeclarationTemplate, ("name", name));

    public static string ConstantReassignment(string name) =>
        Fill(ConstantReassignmentTemplate, ("name", name));

    public static string TypeMismatch(string detail) =>
        Fill(TypeMismatchTemplate, ("detail", detail));

    /// <param name="index">The index as the language would display it (see <c>DudeNumber.Format</c>).</param>
    public static string IndexOutOfBounds(string index) =>
        Fill(IndexOutOfBoundsTemplate, ("index", index));

    public static string WrongArgumentCount(string name, int expected, int actual) =>
        Fill(WrongArgumentCountTemplate, ("name", name), ("expected", Number(expected)), ("actual", Number(actual)));

    public static string NotCallable(string name) =>
        Fill(NotCallableTemplate, ("name", name));

    public static string StackOverflowGuard(int max) =>
        Fill(StackOverflowGuardTemplate, ("max", Number(max)));

    public static string NestingDepthGuard(int max) =>
        Fill(NestingDepthGuardTemplate, ("max", Number(max)));

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    // One pass over the template, so text substituted for one placeholder is never re-scanned for
    // another (a name or detail that happens to contain "{max}" stays as written).
    private static string Fill(string template, params ReadOnlySpan<(string Key, string Value)> values)
    {
        var result = new StringBuilder(template.Length + 16);
        var position = 0;

        while (position < template.Length)
        {
            var open = template.IndexOf('{', position);
            if (open < 0)
            {
                break;
            }

            var close = template.IndexOf('}', open + 1);
            if (close < 0)
            {
                break;
            }

            result.Append(template, position, open - position);

            var key = template.AsSpan(open + 1, close - open - 1);
            var replaced = false;
            foreach (var (candidate, value) in values)
            {
                if (key.SequenceEqual(candidate))
                {
                    result.Append(value);
                    replaced = true;
                    break;
                }
            }

            if (!replaced)
            {
                result.Append(template, open, close - open + 1);
            }

            position = close + 1;
        }

        result.Append(template, position, template.Length - position);
        return result.ToString();
    }
}
