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

    /// <summary>The general syntax error, with a <c>{detail}</c> placeholder.</summary>
    public const string GeneralSyntaxErrorTemplate =
        "Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})";

    /// <summary>The syntax error detail for a block with no terminator.</summary>
    public const string UnterminatedBlockDetailTemplate =
        "Missing SHUT THE FUCK UP DONNY for the block opened at line {line}";

    /// <summary>The syntax error detail for source nested past the limit.</summary>
    public const string ParseDepthDetailTemplate = "Nested deeper than {max} levels";

    /// <summary>The syntax error detail for a character that starts no token.</summary>
    public const string UnexpectedCharacterDetailTemplate = "Unexpected character {character}";

    /// <summary>The syntax error detail for a string with no closing quote.</summary>
    public const string UnterminatedStringDetail = "Missing closing quote for this string";

    /// <summary>The syntax error detail for an unknown escape in a string.</summary>
    public const string UnknownEscapeDetailTemplate = @"Unknown escape '\{character}'";

    /// <summary>The syntax error detail for a block comment that never ends.</summary>
    public const string UnterminatedCommentDetailTemplate =
        "Missing V.I. LENIN for the comment opened at line {line}";

    /// <summary>The syntax error detail for a bracket still open at the end of input.</summary>
    public const string UnclosedBracketDetailTemplate =
        "Missing '{closer}' for the '{opener}' opened at line {line}";

    /// <summary>The syntax error detail for a closer that does not fit the open bracket.</summary>
    public const string MismatchedBracketDetailTemplate =
        "Expected '{closer}' to close the '{opener}' opened at line {line}, but found '{found}'";

    /// <summary>The syntax error detail for a closer with nothing open.</summary>
    public const string UnopenedBracketDetailTemplate = "Found '{closer}' with no '{opener}' to close";

    /// <summary>The syntax error detail for a number literal too large to hold.</summary>
    public const string NumberTooLargeDetail = "Number is too large";

    /// <summary>The syntax error detail for a word written against a number.</summary>
    public const string WordAfterNumberDetailTemplate = "Unexpected '{word}' right after a number";

    /// <summary>The syntax error detail for one thing found where another was expected.</summary>
    public const string UnexpectedTokenDetailTemplate = "Expected {expected}, but found {found}";

    /// <summary>The syntax error detail for chained comparisons.</summary>
    public const string ChainedComparisonDetail = "Comparisons can't be chained";

    /// <summary>The syntax error detail for an expression other than a call used as a statement.</summary>
    public const string BareExpressionDetail = "Only a call can stand alone as a statement";

    /// <summary>The syntax error detail for a repeated parameter name.</summary>
    public const string DuplicateParameterDetailTemplate = "Duplicate parameter '{name}'";

    /// <summary>The syntax error detail for an opening bookend that is not first.</summary>
    public const string MisplacedProgramStartDetail =
        "'THIS STORY I'M ABOUT TO UNFOLD' must be the first statement";

    /// <summary>The syntax error detail for a closing bookend that is not last.</summary>
    public const string MisplacedProgramEndDetail =
        "'WELP, THAT ABOUT DOES HER' must be the last statement";

    /// <summary>The syntax error detail for a block terminator with no block.</summary>
    public const string UnopenedBlockDetail = "Found 'SHUT THE FUCK UP DONNY' with no block to close";

    /// <summary>The syntax error detail for an else, else-if, or catch with no block to take it.</summary>
    public const string StrayBranchDetailTemplate = "Found '{keyword}' with no '{opener}' waiting for it";

    /// <summary>The syntax error detail for source too deeply nested for the host stack.</summary>
    public const string NestedTooDeeplyDetail = "Nested too deeply";

    /// <summary>The error for a loop control phrase outside a loop.</summary>
    public const string BreakContinueOutsideLoopTemplate =
        "You're not even bowling, Dude. '{keyword}' only works inside a loop.";

    /// <summary>The error for a return outside a function.</summary>
    public const string ReturnOutsideFunctionTemplate =
        "This is a very complicated case, Maude. '{keyword}' only works inside a function.";

    // ---- Runtime errors (DudeRuntimeException, catchable) ----

    /// <summary>The error for a name that was never declared.</summary>
    public const string UndefinedVariableTemplate =
        "Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.";

    /// <summary>The error for declaring a name twice in one scope.</summary>
    public const string RedeclarationTemplate =
        "That's just, like, your opinion, man. '{name}' is already declared in this scope.";

    /// <summary>The error for changing a constant.</summary>
    public const string ConstantReassignmentTemplate =
        "Across this line you do not cross, Dude! '{name}' was drawn in the sand.";

    /// <summary>The error for dividing or taking a remainder by zero.</summary>
    public const string DivisionByZero =
        "Mark it zero! Division by zero—you're entering a world of pain.";

    /// <summary>The general type error, with a <c>{detail}</c> placeholder.</summary>
    public const string TypeMismatchTemplate = "Obviously you're not a golfer. {detail}";

    /// <summary>The type error detail for arithmetic on something other than two numbers.</summary>
    public const string ArithmeticDetailTemplate = "'{operator}' needs two numbers, but got {left} and {right}.";

    /// <summary>The type error detail for adding values that are neither two numbers nor include a string.</summary>
    public const string AddDetailTemplate =
        "'PLUS' needs two numbers or at least one string, but got {left} and {right}.";

    /// <summary>The type error detail for ordering values that are neither two numbers nor two strings.</summary>
    public const string CompareDetailTemplate =
        "'{operator}' needs two numbers or two strings, but got {left} and {right}.";

    /// <summary>The type error detail for negating something other than a number.</summary>
    public const string NegateDetailTemplate = "'MINUS' needs a number, but got {value}.";

    /// <summary>The type error detail for an index that is not a whole number.</summary>
    public const string IndexNotWholeDetailTemplate = "An index must be a whole number, but got {value}.";

    /// <summary>The type error detail for indexing something other than a list or a string.</summary>
    public const string NotIndexableDetailTemplate = "Only a list or a string can be indexed, but got {value}.";

    /// <summary>The type error detail for changing an element of something other than a list.</summary>
    public const string NotChangeableDetailTemplate =
        "Only a list's elements can be changed, but '{name}' is {value}.";

    /// <summary>The type error detail for looping over something other than a list or a string.</summary>
    public const string NotIterableDetailTemplate = "Only a list or a string can be looped over, but got {value}.";

    /// <summary>The type error detail for appending to something other than a list.</summary>
    public const string NotAppendableDetailTemplate = "Only a list can be appended to, but '{name}' is {value}.";

    /// <summary>The type error detail for a wrong <c>STRANDS</c> argument.</summary>
    public const string StrandsDetailTemplate = "'STRANDS' needs a list or a string, but got {value}.";

    /// <summary>The type error detail for a <c>BONES_OR_CLAMS</c> argument of the wrong type.</summary>
    public const string BonesOrClamsDetailTemplate =
        "'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got {value}.";

    /// <summary>The type error detail for a string <c>BONES_OR_CLAMS</c> cannot read as a number.</summary>
    public const string NotNumericDetailTemplate = "'BONES_OR_CLAMS' can't read {text} as a number.";

    /// <summary>The type error detail for a bad <c>SOMETIMES_YOU_EAT_THE_BAR</c> bound.</summary>
    public const string RandomBoundDetailTemplate =
        "'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got {value}.";

    /// <summary>The type error detail for <c>SOMETIMES_YOU_EAT_THE_BAR</c> bounds in the wrong order.</summary>
    public const string RandomOrderDetailTemplate =
        "'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got {min} and {max}.";

    /// <summary>The type error detail for a bad <c>SHOMER_SHABBAS</c> duration.</summary>
    public const string SleepDetailTemplate =
        "'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got {value}.";

    /// <summary>The error for an index outside a list or string.</summary>
    public const string IndexOutOfBoundsTemplate = "Over the line, Smokey! Index {index} is out of bounds.";

    /// <summary>The error for calling with the wrong number of arguments.</summary>
    public const string WrongArgumentCountTemplate =
        "What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.";

    /// <summary>The error for calling a name that does not hold a function.</summary>
    public const string NotCallableTemplate =
        "Forget it, Donny. You're out of your element—'{name}' is not callable.";

    /// <summary>The error for calling a value that has no name.</summary>
    public const string NotCallableValueTemplate =
        "Forget it, Donny. You're out of your element—{value} is not callable.";

    /// <summary>The error for a failed assertion.</summary>
    public const string AssertionFailed =
        "Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.";

    /// <summary>The error for too many active calls.</summary>
    public const string StackOverflowGuardTemplate =
        "Nothing is fucked?! Maximum recursion depth ({max}) exceeded.";

    /// <summary>The error for values or evaluation nested too deeply.</summary>
    public const string NestingDepthGuardTemplate =
        "Nothing is fucked?! Maximum nesting depth ({max}) exceeded.";

    /// <summary>The error for a string that would grow past the maximum length.</summary>
    public const string StringLengthGuardTemplate =
        "Nothing is fucked?! Maximum string length ({max}) exceeded.";

    // ---- Formatters ----

    /// <summary>The general syntax error around a detail.</summary>
    /// <param name="detail">What went wrong.</param>
    /// <returns>The message text.</returns>
    public static string GeneralSyntaxError(string detail) =>
        Fill(GeneralSyntaxErrorTemplate, ("detail", detail));

    /// <summary>
    /// The unterminated-block error: the general template with its own detail, located at the opener.
    /// </summary>
    /// <param name="openerLine">The line the opener is on.</param>
    /// <returns>The message text.</returns>
    public static string UnterminatedBlock(int openerLine) =>
        GeneralSyntaxError(Fill(UnterminatedBlockDetailTemplate, ("line", Number(openerLine))));

    /// <summary>The source-nesting error: the general template with its own detail.</summary>
    /// <param name="max">The limit.</param>
    /// <returns>The message text.</returns>
    public static string ParseDepthExceeded(int max) =>
        GeneralSyntaxError(Fill(ParseDepthDetailTemplate, ("max", Number(max))));

    /// <summary>The error for a character that starts no token.</summary>
    /// <param name="character">
    /// The character in single quotes, or its code point (<c>U+00A0</c>) when it is invisible.
    /// </param>
    /// <returns>The message text.</returns>
    public static string UnexpectedCharacter(string character) =>
        GeneralSyntaxError(Fill(UnexpectedCharacterDetailTemplate, ("character", character)));

    /// <summary>The error for a string with no closing quote.</summary>
    /// <returns>The message text.</returns>
    public static string UnterminatedString() => GeneralSyntaxError(UnterminatedStringDetail);

    /// <summary>The error for an unknown escape in a string.</summary>
    /// <param name="character">What follows the backslash, or its code point when it is invisible.</param>
    /// <returns>The message text.</returns>
    public static string UnknownEscape(string character) =>
        GeneralSyntaxError(Fill(UnknownEscapeDetailTemplate, ("character", character)));

    /// <summary>The unterminated-block-comment error, located at the opener.</summary>
    /// <param name="openerLine">The line the opener is on.</param>
    /// <returns>The message text.</returns>
    public static string UnterminatedComment(int openerLine) =>
        GeneralSyntaxError(Fill(UnterminatedCommentDetailTemplate, ("line", Number(openerLine))));

    /// <summary>The error for a bracket still open at the end of input, located at the opener.</summary>
    /// <param name="opener">The opening bracket.</param>
    /// <param name="closer">The bracket that would close it.</param>
    /// <param name="openerLine">The line the opener is on.</param>
    /// <returns>The message text.</returns>
    public static string UnclosedBracket(string opener, string closer, int openerLine) =>
        GeneralSyntaxError(Fill(UnclosedBracketDetailTemplate, ("closer", closer), ("opener", opener), ("line", Number(openerLine))));

    /// <summary>The error for a closer that doesn't fit the innermost open bracket, located at the closer.</summary>
    /// <param name="opener">The opening bracket.</param>
    /// <param name="closer">The bracket that would close it.</param>
    /// <param name="openerLine">The line the opener is on.</param>
    /// <param name="found">The closer that was there instead.</param>
    /// <returns>The message text.</returns>
    public static string MismatchedBracket(string opener, string closer, int openerLine, string found) =>
        GeneralSyntaxError(Fill(
            MismatchedBracketDetailTemplate,
            ("closer", closer),
            ("opener", opener),
            ("line", Number(openerLine)),
            ("found", found)));

    /// <summary>The error for a closer with nothing open, located at the closer.</summary>
    /// <param name="closer">The closing bracket found.</param>
    /// <param name="opener">The bracket it would close.</param>
    /// <returns>The message text.</returns>
    public static string UnopenedBracket(string closer, string opener) =>
        GeneralSyntaxError(Fill(UnopenedBracketDetailTemplate, ("closer", closer), ("opener", opener)));

    /// <summary>The error for a number literal too large to hold.</summary>
    /// <returns>The message text.</returns>
    public static string NumberTooLarge() => GeneralSyntaxError(NumberTooLargeDetail);

    /// <summary>The error for a word written against a number.</summary>
    /// <param name="word">The word written against the number.</param>
    /// <returns>The message text.</returns>
    public static string WordAfterNumber(string word) =>
        GeneralSyntaxError(Fill(WordAfterNumberDetailTemplate, ("word", word)));

    /// <summary>The error for one thing found where another was expected.</summary>
    /// <param name="expected">What would have been valid: <c>a value</c>, or a phrase in single quotes.</param>
    /// <param name="found">What was there instead, in the same form.</param>
    /// <returns>The message text.</returns>
    public static string UnexpectedToken(string expected, string found) =>
        GeneralSyntaxError(Fill(UnexpectedTokenDetailTemplate, ("expected", expected), ("found", found)));

    /// <summary>The error for chained comparisons.</summary>
    /// <returns>The message text.</returns>
    public static string ChainedComparison() => GeneralSyntaxError(ChainedComparisonDetail);

    /// <summary>The error for an expression other than a call used as a statement.</summary>
    /// <returns>The message text.</returns>
    public static string BareExpression() => GeneralSyntaxError(BareExpressionDetail);

    /// <summary>The error for a repeated parameter name.</summary>
    /// <param name="name">The repeated name.</param>
    /// <returns>The message text.</returns>
    public static string DuplicateParameter(string name) =>
        GeneralSyntaxError(Fill(DuplicateParameterDetailTemplate, ("name", name)));

    /// <summary>The error for an opening bookend that is not first.</summary>
    /// <returns>The message text.</returns>
    public static string MisplacedProgramStart() => GeneralSyntaxError(MisplacedProgramStartDetail);

    /// <summary>The error for a closing bookend that is not last.</summary>
    /// <returns>The message text.</returns>
    public static string MisplacedProgramEnd() => GeneralSyntaxError(MisplacedProgramEndDetail);

    /// <summary>The error for a block terminator with nothing open.</summary>
    /// <returns>The message text.</returns>
    public static string UnopenedBlock() => GeneralSyntaxError(UnopenedBlockDetail);

    /// <summary>The error for an else, else-if, or catch that no open block can take.</summary>
    /// <param name="keyword">The canonical spelling of the branch found.</param>
    /// <param name="opener">The canonical spelling of the phrase that opens its block.</param>
    /// <returns>The message text.</returns>
    public static string StrayBranch(string keyword, string opener) =>
        GeneralSyntaxError(Fill(StrayBranchDetailTemplate, ("keyword", keyword), ("opener", opener)));

    /// <summary>The error when the host stack runs low before the source-nesting limit is reached.</summary>
    /// <returns>The message text.</returns>
    public static string NestedTooDeeply() => GeneralSyntaxError(NestedTooDeeplyDetail);

    /// <summary>The error for a loop control phrase outside a loop.</summary>
    /// <param name="keyword">The canonical spelling of the phrase.</param>
    /// <returns>The message text.</returns>
    public static string BreakContinueOutsideLoop(string keyword) =>
        Fill(BreakContinueOutsideLoopTemplate, ("keyword", keyword));

    /// <summary>The error for a return outside a function.</summary>
    /// <param name="keyword">The canonical spelling of the phrase.</param>
    /// <returns>The message text.</returns>
    public static string ReturnOutsideFunction(string keyword) =>
        Fill(ReturnOutsideFunctionTemplate, ("keyword", keyword));

    /// <summary>The error for a name that was never declared.</summary>
    /// <param name="name">The name involved.</param>
    /// <returns>The message text.</returns>
    public static string UndefinedVariable(string name) =>
        Fill(UndefinedVariableTemplate, ("name", name));

    /// <summary>The error for declaring a name twice in one scope.</summary>
    /// <param name="name">The name involved.</param>
    /// <returns>The message text.</returns>
    public static string Redeclaration(string name) =>
        Fill(RedeclarationTemplate, ("name", name));

    /// <summary>The error for changing a constant.</summary>
    /// <param name="name">The name involved.</param>
    /// <returns>The message text.</returns>
    public static string ConstantReassignment(string name) =>
        Fill(ConstantReassignmentTemplate, ("name", name));

    /// <summary>The general type error around a detail.</summary>
    /// <param name="detail">What had the wrong type.</param>
    /// <returns>The message text.</returns>
    public static string TypeMismatch(string detail) =>
        Fill(TypeMismatchTemplate, ("detail", detail));

    // The operands and values below are type descriptions (DudeValue.TypeDescription), such as "a number".

    /// <summary>The detail for arithmetic on something other than two numbers.</summary>
    /// <param name="operatorPhrase">The canonical spelling of the operator.</param>
    /// <param name="left">A description of the left operand.</param>
    /// <param name="right">A description of the right operand.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string ArithmeticDetail(string operatorPhrase, string left, string right) =>
        Fill(ArithmeticDetailTemplate, ("operator", operatorPhrase), ("left", left), ("right", right));

    /// <summary>The detail for adding values that are neither two numbers nor include a string.</summary>
    /// <param name="left">A description of the left operand.</param>
    /// <param name="right">A description of the right operand.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string AddDetail(string left, string right) =>
        Fill(AddDetailTemplate, ("left", left), ("right", right));

    /// <summary>The detail for ordering values that are neither two numbers nor two strings.</summary>
    /// <param name="operatorPhrase">The canonical spelling of the operator.</param>
    /// <param name="left">A description of the left operand.</param>
    /// <param name="right">A description of the right operand.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string CompareDetail(string operatorPhrase, string left, string right) =>
        Fill(CompareDetailTemplate, ("operator", operatorPhrase), ("left", left), ("right", right));

    /// <summary>The detail for negating something other than a number.</summary>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string NegateDetail(string value) => Fill(NegateDetailTemplate, ("value", value));

    /// <summary>The detail for an index that is not a whole number.</summary>
    /// <param name="value">A type description, or the number itself when it is one.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string IndexNotWholeDetail(string value) => Fill(IndexNotWholeDetailTemplate, ("value", value));

    /// <summary>The detail for indexing something other than a list or a string.</summary>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string NotIndexableDetail(string value) => Fill(NotIndexableDetailTemplate, ("value", value));

    /// <summary>The detail for changing an element of something other than a list.</summary>
    /// <param name="name">The name involved.</param>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string NotChangeableDetail(string name, string value) =>
        Fill(NotChangeableDetailTemplate, ("name", name), ("value", value));

    /// <summary>The detail for looping over something other than a list or a string.</summary>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string NotIterableDetail(string value) => Fill(NotIterableDetailTemplate, ("value", value));

    /// <summary>The detail for appending to something other than a list.</summary>
    /// <param name="name">The name involved.</param>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string NotAppendableDetail(string name, string value) =>
        Fill(NotAppendableDetailTemplate, ("name", name), ("value", value));

    /// <summary>The detail for a wrong <c>STRANDS</c> argument.</summary>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string StrandsDetail(string value) => Fill(StrandsDetailTemplate, ("value", value));

    /// <summary>The detail for a <c>BONES_OR_CLAMS</c> argument of the wrong type.</summary>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string BonesOrClamsDetail(string value) => Fill(BonesOrClamsDetailTemplate, ("value", value));

    /// <summary>The detail for a string <c>BONES_OR_CLAMS</c> cannot read as a number.</summary>
    /// <param name="text">The string that is not a number, as a literal with quotes and escapes.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string NotNumericDetail(string text) => Fill(NotNumericDetailTemplate, ("text", text));

    /// <summary>The detail for a bad <c>SOMETIMES_YOU_EAT_THE_BAR</c> bound.</summary>
    /// <param name="value">A type description, or the number itself when it is one.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string RandomBoundDetail(string value) => Fill(RandomBoundDetailTemplate, ("value", value));

    /// <summary>The detail for <c>SOMETIMES_YOU_EAT_THE_BAR</c> bounds in the wrong order.</summary>
    /// <param name="min">The first bound, as displayed.</param>
    /// <param name="max">The second bound, as displayed.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string RandomOrderDetail(string min, string max) =>
        Fill(RandomOrderDetailTemplate, ("min", min), ("max", max));

    /// <summary>The detail for a bad <c>SHOMER_SHABBAS</c> duration.</summary>
    /// <param name="value">A type description, or the number itself when it is one.</param>
    /// <returns>The detail text of a type mismatch.</returns>
    public static string SleepDetail(string value) => Fill(SleepDetailTemplate, ("value", value));

    /// <summary>The error for an index outside a list or string.</summary>
    /// <param name="index">The index as the language would display it.</param>
    /// <returns>The message text.</returns>
    public static string IndexOutOfBounds(string index) =>
        Fill(IndexOutOfBoundsTemplate, ("index", index));

    /// <summary>The error for calling with the wrong number of arguments.</summary>
    /// <param name="name">The declared name of the function.</param>
    /// <param name="expected">How many arguments it takes.</param>
    /// <param name="actual">How many were given.</param>
    /// <returns>The message text.</returns>
    public static string WrongArgumentCount(string name, int expected, int actual) =>
        Fill(WrongArgumentCountTemplate, ("name", name), ("expected", Number(expected)), ("actual", Number(actual)));

    /// <summary>The error for calling a name that does not hold a function.</summary>
    /// <param name="name">The name involved.</param>
    /// <returns>The message text.</returns>
    public static string NotCallable(string name) =>
        Fill(NotCallableTemplate, ("name", name));

    /// <summary>The not-callable error for a callee that isn't a plain name.</summary>
    /// <param name="value">A description of the value, such as <c>a number</c>.</param>
    /// <returns>The message text.</returns>
    public static string NotCallableValue(string value) =>
        Fill(NotCallableValueTemplate, ("value", value));

    /// <summary>The error for too many active calls.</summary>
    /// <param name="max">The limit.</param>
    /// <returns>The message text.</returns>
    public static string StackOverflowGuard(int max) =>
        Fill(StackOverflowGuardTemplate, ("max", Number(max)));

    /// <summary>The error for values or evaluation nested too deeply.</summary>
    /// <param name="max">The limit.</param>
    /// <returns>The message text.</returns>
    public static string NestingDepthGuard(int max) =>
        Fill(NestingDepthGuardTemplate, ("max", Number(max)));

    /// <summary>The error for a string that would grow past the maximum length.</summary>
    /// <param name="max">The limit.</param>
    /// <returns>The message text.</returns>
    public static string StringLengthGuard(int max) =>
        Fill(StringLengthGuardTemplate, ("max", Number(max)));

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
