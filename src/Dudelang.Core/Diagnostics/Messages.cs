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

    public const string UnexpectedCharacterDetailTemplate = "Unexpected character {character}";

    public const string UnterminatedStringDetail = "Missing closing quote for this string";

    public const string UnknownEscapeDetailTemplate = @"Unknown escape '\{character}'";

    public const string UnterminatedCommentDetailTemplate =
        "Missing V.I. LENIN for the comment opened at line {line}";

    public const string UnclosedBracketDetailTemplate =
        "Missing '{closer}' for the '{opener}' opened at line {line}";

    public const string MismatchedBracketDetailTemplate =
        "Expected '{closer}' to close the '{opener}' opened at line {line}, but found '{found}'";

    public const string UnopenedBracketDetailTemplate = "Found '{closer}' with no '{opener}' to close";

    public const string NumberTooLargeDetail = "Number is too large";

    public const string WordAfterNumberDetailTemplate = "Unexpected '{word}' right after a number";

    public const string UnexpectedTokenDetailTemplate = "Expected {expected}, but found {found}";

    public const string ChainedComparisonDetail = "Comparisons can't be chained";

    public const string BareExpressionDetail = "Only a call can stand alone as a statement";

    public const string DuplicateParameterDetailTemplate = "Duplicate parameter '{name}'";

    public const string MisplacedProgramStartDetail =
        "'THIS STORY I'M ABOUT TO UNFOLD' must be the first statement";

    public const string MisplacedProgramEndDetail =
        "'WELP, THAT ABOUT DOES HER' must be the last statement";

    public const string UnopenedBlockDetail = "Found 'SHUT THE FUCK UP DONNY' with no block to close";

    public const string StrayBranchDetailTemplate = "Found '{keyword}' with no '{opener}' waiting for it";

    public const string NestedTooDeeplyDetail = "Nested too deeply";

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

    public const string ArithmeticDetailTemplate = "'{operator}' needs two numbers, but got {left} and {right}.";

    public const string AddDetailTemplate =
        "'PLUS' needs two numbers or at least one string, but got {left} and {right}.";

    public const string CompareDetailTemplate =
        "'{operator}' needs two numbers or two strings, but got {left} and {right}.";

    public const string NegateDetailTemplate = "'MINUS' needs a number, but got {value}.";

    public const string IndexNotWholeDetailTemplate = "An index must be a whole number, but got {value}.";

    public const string NotIndexableDetailTemplate = "Only a list or a string can be indexed, but got {value}.";

    public const string NotChangeableDetailTemplate =
        "Only a list's elements can be changed, but '{name}' is {value}.";

    public const string NotIterableDetailTemplate = "Only a list or a string can be looped over, but got {value}.";

    public const string NotAppendableDetailTemplate = "Only a list can be appended to, but '{name}' is {value}.";

    public const string StrandsDetailTemplate = "'STRANDS' needs a list or a string, but got {value}.";

    public const string BonesOrClamsDetailTemplate =
        "'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got {value}.";

    public const string NotNumericDetailTemplate = "'BONES_OR_CLAMS' can't read {text} as a number.";

    public const string RandomBoundDetailTemplate =
        "'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got {value}.";

    public const string RandomOrderDetailTemplate =
        "'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got {min} and {max}.";

    public const string SleepDetailTemplate =
        "'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got {value}.";

    public const string IndexOutOfBoundsTemplate = "Over the line, Smokey! Index {index} is out of bounds.";

    public const string WrongArgumentCountTemplate =
        "What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.";

    public const string NotCallableTemplate =
        "Forget it, Donny. You're out of your element—'{name}' is not callable.";

    public const string NotCallableValueTemplate =
        "Forget it, Donny. You're out of your element—{value} is not callable.";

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

    /// <param name="character">The character in single quotes, or its code point (<c>U+00A0</c>) when it is invisible.</param>
    public static string UnexpectedCharacter(string character) =>
        GeneralSyntaxError(Fill(UnexpectedCharacterDetailTemplate, ("character", character)));

    public static string UnterminatedString() => GeneralSyntaxError(UnterminatedStringDetail);

    /// <param name="character">What follows the backslash, or its code point when it is invisible.</param>
    public static string UnknownEscape(string character) =>
        GeneralSyntaxError(Fill(UnknownEscapeDetailTemplate, ("character", character)));

    /// <summary>The unterminated-block-comment error, located at the opener.</summary>
    public static string UnterminatedComment(int openerLine) =>
        GeneralSyntaxError(Fill(UnterminatedCommentDetailTemplate, ("line", Number(openerLine))));

    /// <summary>The error for a bracket still open at the end of input, located at the opener.</summary>
    public static string UnclosedBracket(string opener, string closer, int openerLine) =>
        GeneralSyntaxError(Fill(UnclosedBracketDetailTemplate, ("closer", closer), ("opener", opener), ("line", Number(openerLine))));

    /// <summary>The error for a closer that doesn't fit the innermost open bracket, located at the closer.</summary>
    public static string MismatchedBracket(string opener, string closer, int openerLine, string found) =>
        GeneralSyntaxError(Fill(
            MismatchedBracketDetailTemplate,
            ("closer", closer),
            ("opener", opener),
            ("line", Number(openerLine)),
            ("found", found)));

    /// <summary>The error for a closer with nothing open, located at the closer.</summary>
    public static string UnopenedBracket(string closer, string opener) =>
        GeneralSyntaxError(Fill(UnopenedBracketDetailTemplate, ("closer", closer), ("opener", opener)));

    public static string NumberTooLarge() => GeneralSyntaxError(NumberTooLargeDetail);

    public static string WordAfterNumber(string word) =>
        GeneralSyntaxError(Fill(WordAfterNumberDetailTemplate, ("word", word)));

    /// <param name="expected">What would have been valid: <c>a value</c>, or a phrase in single quotes.</param>
    /// <param name="found">What was there instead, in the same form.</param>
    public static string UnexpectedToken(string expected, string found) =>
        GeneralSyntaxError(Fill(UnexpectedTokenDetailTemplate, ("expected", expected), ("found", found)));

    public static string ChainedComparison() => GeneralSyntaxError(ChainedComparisonDetail);

    public static string BareExpression() => GeneralSyntaxError(BareExpressionDetail);

    public static string DuplicateParameter(string name) =>
        GeneralSyntaxError(Fill(DuplicateParameterDetailTemplate, ("name", name)));

    public static string MisplacedProgramStart() => GeneralSyntaxError(MisplacedProgramStartDetail);

    public static string MisplacedProgramEnd() => GeneralSyntaxError(MisplacedProgramEndDetail);

    /// <summary>The error for a block terminator with nothing open.</summary>
    public static string UnopenedBlock() => GeneralSyntaxError(UnopenedBlockDetail);

    /// <summary>The error for an else, else-if, or catch that no open block can take.</summary>
    public static string StrayBranch(string keyword, string opener) =>
        GeneralSyntaxError(Fill(StrayBranchDetailTemplate, ("keyword", keyword), ("opener", opener)));

    /// <summary>The error when the host stack runs low before the source-nesting limit is reached.</summary>
    public static string NestedTooDeeply() => GeneralSyntaxError(NestedTooDeeplyDetail);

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

    // The operands and values below are type descriptions (DudeValue.TypeDescription), such as "a number".

    public static string ArithmeticDetail(string operatorPhrase, string left, string right) =>
        Fill(ArithmeticDetailTemplate, ("operator", operatorPhrase), ("left", left), ("right", right));

    public static string AddDetail(string left, string right) =>
        Fill(AddDetailTemplate, ("left", left), ("right", right));

    public static string CompareDetail(string operatorPhrase, string left, string right) =>
        Fill(CompareDetailTemplate, ("operator", operatorPhrase), ("left", left), ("right", right));

    public static string NegateDetail(string value) => Fill(NegateDetailTemplate, ("value", value));

    /// <param name="value">A type description, or the number itself when it is one.</param>
    public static string IndexNotWholeDetail(string value) => Fill(IndexNotWholeDetailTemplate, ("value", value));

    public static string NotIndexableDetail(string value) => Fill(NotIndexableDetailTemplate, ("value", value));

    public static string NotChangeableDetail(string name, string value) =>
        Fill(NotChangeableDetailTemplate, ("name", name), ("value", value));

    public static string NotIterableDetail(string value) => Fill(NotIterableDetailTemplate, ("value", value));

    public static string NotAppendableDetail(string name, string value) =>
        Fill(NotAppendableDetailTemplate, ("name", name), ("value", value));

    public static string StrandsDetail(string value) => Fill(StrandsDetailTemplate, ("value", value));

    public static string BonesOrClamsDetail(string value) => Fill(BonesOrClamsDetailTemplate, ("value", value));

    /// <param name="text">The string that isn't a number, as a literal with quotes and escapes.</param>
    public static string NotNumericDetail(string text) => Fill(NotNumericDetailTemplate, ("text", text));

    /// <param name="value">A type description, or the number itself when it is one.</param>
    public static string RandomBoundDetail(string value) => Fill(RandomBoundDetailTemplate, ("value", value));

    public static string RandomOrderDetail(string min, string max) =>
        Fill(RandomOrderDetailTemplate, ("min", min), ("max", max));

    /// <param name="value">A type description, or the number itself when it is one.</param>
    public static string SleepDetail(string value) => Fill(SleepDetailTemplate, ("value", value));

    /// <param name="index">The index as the language would display it (see <c>DudeNumber.Format</c>).</param>
    public static string IndexOutOfBounds(string index) =>
        Fill(IndexOutOfBoundsTemplate, ("index", index));

    public static string WrongArgumentCount(string name, int expected, int actual) =>
        Fill(WrongArgumentCountTemplate, ("name", name), ("expected", Number(expected)), ("actual", Number(actual)));

    public static string NotCallable(string name) =>
        Fill(NotCallableTemplate, ("name", name));

    /// <summary>The not-callable error for a callee that isn't a plain name.</summary>
    public static string NotCallableValue(string value) =>
        Fill(NotCallableValueTemplate, ("value", value));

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
