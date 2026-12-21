using Dudelang.Core.Diagnostics;

namespace Dudelang.Tests;

/// <summary>
/// The expected texts below are typed out from plan §3 (Required Error Message Templates), not read
/// from <see cref="Messages"/>, so a drift in either place fails a test.
/// </summary>
public class MessagesTests
{
    [Fact]
    public void Templates_MatchThePlanWordForWord()
    {
        Assert.Equal("Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})", Messages.GeneralSyntaxErrorTemplate);
        Assert.Equal("Missing SHUT THE FUCK UP DONNY for the block opened at line {line}", Messages.UnterminatedBlockDetailTemplate);
        Assert.Equal("Nested deeper than {max} levels", Messages.ParseDepthDetailTemplate);
        Assert.Equal("Unexpected character {character}", Messages.UnexpectedCharacterDetailTemplate);
        Assert.Equal("Missing closing quote for this string", Messages.UnterminatedStringDetail);
        Assert.Equal("Unknown escape '\\{character}'", Messages.UnknownEscapeDetailTemplate);
        Assert.Equal("Missing V.I. LENIN for the comment opened at line {line}", Messages.UnterminatedCommentDetailTemplate);
        Assert.Equal("Missing '{closer}' for the '{opener}' opened at line {line}", Messages.UnclosedBracketDetailTemplate);
        Assert.Equal("Expected '{closer}' to close the '{opener}' opened at line {line}, but found '{found}'", Messages.MismatchedBracketDetailTemplate);
        Assert.Equal("Found '{closer}' with no '{opener}' to close", Messages.UnopenedBracketDetailTemplate);
        Assert.Equal("Number is too large", Messages.NumberTooLargeDetail);
        Assert.Equal("Unexpected '{word}' right after a number", Messages.WordAfterNumberDetailTemplate);
        Assert.Equal("Expected {expected}, but found {found}", Messages.UnexpectedTokenDetailTemplate);
        Assert.Equal("Comparisons can't be chained", Messages.ChainedComparisonDetail);
        Assert.Equal("Only a call can stand alone as a statement", Messages.BareExpressionDetail);
        Assert.Equal("Duplicate parameter '{name}'", Messages.DuplicateParameterDetailTemplate);
        Assert.Equal("'THIS STORY I'M ABOUT TO UNFOLD' must be the first statement", Messages.MisplacedProgramStartDetail);
        Assert.Equal("'WELP, THAT ABOUT DOES HER' must be the last statement", Messages.MisplacedProgramEndDetail);
        Assert.Equal("Found 'SHUT THE FUCK UP DONNY' with no block to close", Messages.UnopenedBlockDetail);
        Assert.Equal("Found '{keyword}' with no '{opener}' waiting for it", Messages.StrayBranchDetailTemplate);
        Assert.Equal("Nested too deeply", Messages.NestedTooDeeplyDetail);
        Assert.Equal("You're not even bowling, Dude. '{keyword}' only works inside a loop.", Messages.BreakContinueOutsideLoopTemplate);
        Assert.Equal("This is a very complicated case, Maude. '{keyword}' only works inside a function.", Messages.ReturnOutsideFunctionTemplate);
        Assert.Equal("Were you listening to the Dude's story, Donny? '{name}' has no frame of reference.", Messages.UndefinedVariableTemplate);
        Assert.Equal("That's just, like, your opinion, man. '{name}' is already declared in this scope.", Messages.RedeclarationTemplate);
        Assert.Equal("Across this line you do not cross, Dude! '{name}' was drawn in the sand.", Messages.ConstantReassignmentTemplate);
        Assert.Equal("Mark it zero! Division by zero\u2014you're entering a world of pain.", Messages.DivisionByZero);
        Assert.Equal("Obviously you're not a golfer. {detail}", Messages.TypeMismatchTemplate);
        Assert.Equal("'{operator}' needs two numbers, but got {left} and {right}.", Messages.ArithmeticDetailTemplate);
        Assert.Equal("'PLUS' needs two numbers or at least one string, but got {left} and {right}.", Messages.AddDetailTemplate);
        Assert.Equal("'{operator}' needs two numbers or two strings, but got {left} and {right}.", Messages.CompareDetailTemplate);
        Assert.Equal("'MINUS' needs a number, but got {value}.", Messages.NegateDetailTemplate);
        Assert.Equal("An index must be a whole number, but got {value}.", Messages.IndexNotWholeDetailTemplate);
        Assert.Equal("Only a list or a string can be indexed, but got {value}.", Messages.NotIndexableDetailTemplate);
        Assert.Equal("Only a list's elements can be changed, but '{name}' is {value}.", Messages.NotChangeableDetailTemplate);
        Assert.Equal("Only a list or a string can be looped over, but got {value}.", Messages.NotIterableDetailTemplate);
        Assert.Equal("Only a list can be appended to, but '{name}' is {value}.", Messages.NotAppendableDetailTemplate);
        Assert.Equal("'STRANDS' needs a list or a string, but got {value}.", Messages.StrandsDetailTemplate);
        Assert.Equal("'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got {value}.", Messages.BonesOrClamsDetailTemplate);
        Assert.Equal("'BONES_OR_CLAMS' can't read {text} as a number.", Messages.NotNumericDetailTemplate);
        Assert.Equal("'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got {value}.", Messages.RandomBoundDetailTemplate);
        Assert.Equal("'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got {min} and {max}.", Messages.RandomOrderDetailTemplate);
        Assert.Equal("'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got {value}.", Messages.SleepDetailTemplate);
        Assert.Equal("Over the line, Smokey! Index {index} is out of bounds.", Messages.IndexOutOfBoundsTemplate);
        Assert.Equal("What in God's holy name are you blathering about? '{name}' expects {expected} arguments, got {actual}.", Messages.WrongArgumentCountTemplate);
        Assert.Equal("Forget it, Donny. You're out of your element\u2014'{name}' is not callable.", Messages.NotCallableTemplate);
        Assert.Equal("Forget it, Donny. You're out of your element\u2014{value} is not callable.", Messages.NotCallableValueTemplate);
        Assert.Equal("Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.", Messages.AssertionFailed);
        Assert.Equal("Nothing is fucked?! Maximum recursion depth ({max}) exceeded.", Messages.StackOverflowGuardTemplate);
        Assert.Equal("Nothing is fucked?! Maximum nesting depth ({max}) exceeded.", Messages.NestingDepthGuardTemplate);
        Assert.Equal("Nothing is fucked?! Maximum string length ({max}) exceeded.", Messages.StringLengthGuardTemplate);
    }

    [Fact]
    public void Formatters_FillEveryPlaceholder()
    {
        Assert.Equal("Smokey, this is not 'Nam. This is Dudelang. There are rules. (Unexpected token)", Messages.GeneralSyntaxError("Unexpected token"));
        Assert.Equal("Smokey, this is not 'Nam. This is Dudelang. There are rules. (Missing SHUT THE FUCK UP DONNY for the block opened at line 12)", Messages.UnterminatedBlock(12));
        Assert.Equal("Smokey, this is not 'Nam. This is Dudelang. There are rules. (Nested deeper than 256 levels)", Messages.ParseDepthExceeded(256));
        Assert.Equal("You're not even bowling, Dude. 'OVER THE LINE' only works inside a loop.", Messages.BreakContinueOutsideLoop("OVER THE LINE"));
        Assert.Equal("This is a very complicated case, Maude. 'THROWING ROCKS TONIGHT' only works inside a function.", Messages.ReturnOutsideFunction("THROWING ROCKS TONIGHT"));
        Assert.Equal("Were you listening to the Dude's story, Donny? 'x' has no frame of reference.", Messages.UndefinedVariable("x"));
        Assert.Equal("That's just, like, your opinion, man. 'x' is already declared in this scope.", Messages.Redeclaration("x"));
        Assert.Equal("Across this line you do not cross, Dude! 'x' was drawn in the sand.", Messages.ConstantReassignment("x"));
        Assert.Equal("Obviously you're not a golfer. Expected a number.", Messages.TypeMismatch("Expected a number."));
        Assert.Equal("Over the line, Smokey! Index -1 is out of bounds.", Messages.IndexOutOfBounds("-1"));
        Assert.Equal("What in God's holy name are you blathering about? 'f' expects 2 arguments, got 3.", Messages.WrongArgumentCount("f", 2, 3));
        Assert.Equal("Forget it, Donny. You're out of your element\u2014'x' is not callable.", Messages.NotCallable("x"));
        Assert.Equal("Nothing is fucked?! Maximum recursion depth (512) exceeded.", Messages.StackOverflowGuard(512));
        Assert.Equal("Nothing is fucked?! Maximum nesting depth (128) exceeded.", Messages.NestingDepthGuard(128));
        Assert.Equal("Nothing is fucked?! Maximum string length (1000000) exceeded.", Messages.StringLengthGuard(1_000_000));
    }

    [Fact]
    public void Formatters_DoNotRescanSubstitutedText()
    {
        Assert.Equal(
            "What in God's holy name are you blathering about? '{expected}' expects 1 arguments, got 2.",
            Messages.WrongArgumentCount("{expected}", 1, 2));
        Assert.Equal(
            "Smokey, this is not 'Nam. This is Dudelang. There are rules. ({detail})",
            Messages.GeneralSyntaxError("{detail}"));
    }

    [Fact]
    public void Formatters_FormatNumbersWithoutCultureSeparators()
    {
        var previous = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("de-DE");

            Assert.Equal("Nothing is fucked?! Maximum recursion depth (1234567) exceeded.", Messages.StackOverflowGuard(1234567));
            Assert.Equal("Nothing is fucked?! Maximum recursion depth (-5) exceeded.", Messages.StackOverflowGuard(-5));
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = previous;
        }
    }
}
