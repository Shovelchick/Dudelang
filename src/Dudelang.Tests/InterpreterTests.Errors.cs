namespace Dudelang.Tests;

/// <summary>Try/catch and throw.</summary>
public partial class InterpreterTests
{
    private const string Try = "NOTHING IS FUCKED HERE";
    private const string Catch = "THE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS ";
    private const string Throw = "YOU'RE ENTERING A WORLD OF PAIN ";

    private const string ByZero = "Mark it zero! Division by zero\u2014you're entering a world of pain.";

    // ------------------------------------------------------------ what is caught

    // Conformance sample C2 from plan §3.
    [Fact]
    public void Catch_GetsARedeclaration() =>
        AssertPrints(
            [Try, "    " + Var("x", "1"), "    " + Var("x", "2"), Catch + "err", "    " + Print + "err", End],
            "That's just, like, your opinion, man. 'x' is already declared in this scope.");

    [Fact]
    public void Catch_IsSkippedWhenNothingFails() =>
        AssertPrints([Try, Print + "1", Catch + "e", Print + "\"nope\"", End, Print + "2"], "1", "2");

    [Fact]
    public void Try_StopsAtTheError_AndKeepsWhatHappenedBefore() =>
        AssertPrints(
            [
                Var("x", "[]"),
                Try,
                Slip("1", "x"),
                Print + "\"before\"",
                Slip("1 DIVIDED BY 0", "x"),
                Print + "\"nope\"",
                Catch + "e",
                Print + "x",
                End,
                Print + "\"after\"",
            ],
            "before",
            "[1]",
            "after");

    [Fact]
    public void Catch_GetsErrorsFromInsideCalls() =>
        AssertPrints(
            [
                Function + "f(n)",
                While + "FAR OUT",
                Return + "n DIVIDED BY 0",
                End,
                End,
                Try,
                Print + "f(1)",
                Catch + "e",
                Print + "e",
                End,
            ],
            ByZero);

    // ------------------------------------------------------------ the catch variable

    [Fact]
    public void CatchVariable_IsAStringWithoutTheLocation() =>
        AssertPrints(
            [Try, Throw + "\"abc\"", Catch + "e", Print + "e IS \"abc\"", Print + "STRANDS(e)", Print + "[e]", End],
            "FAR OUT",
            "3",
            "[\"abc\"]");

    [Theory]
    [InlineData("\"The rug\"", "The rug")]
    [InlineData("\"\"", "")]
    [InlineData("1 PLUS 2", "3")]
    [InlineData("-0.0", "0")]
    [InlineData("BUMMER", "BUMMER")]
    [InlineData("NOSSING", "NOSSING")]
    [InlineData("[1, \"two\"]", "[1, \"two\"]")]
    [InlineData("STRANDS", "<built-in STRANDS>")]
    public void Throw_GivesTheDisplayString(string value, string expected)
    {
        AssertPrints([Try, Throw + value, Catch + "e", Print + "e", Print + "e IS WHITE_RUSSIAN(e)", End], expected, "FAR OUT");
        AssertFails(["", "  " + Throw + value], expected, (2, 3));
    }

    [Fact]
    public void Throw_OfAValuePastTheNestingLimit_FailsAtTheValue() =>
        AssertFails([.. Nested(129), Throw + "x"], Nesting, (7, Throw.Length + 1));

    [Fact]
    public void Throw_OfAFailingExpression_GivesThatError() =>
        AssertFails([Throw + "1 DIVIDED BY 0"], ByZero, (1, Throw.Length + 3));

    [Fact]
    public void CatchVariable_CanBeReassigned_AndEndsWithTheCatchBody() =>
        AssertPrints(
            [
                Var("e", "\"outer\""),
                Try,
                Throw + "\"inner\"",
                Catch + "e",
                Print + "e",
                Set("e", "1"),
                Print + "e",
                End,
                Print + "e",
            ],
            "inner",
            "1",
            "outer");

    [Fact]
    public void CatchVariable_CannotBeRedeclaredDirectlyInTheBody()
    {
        AssertFails([Try, Throw + "1", Catch + "e", Var("e", "2"), End], Redeclared("e"), (4, 19));
        AssertPrints([Try, Throw + "1", Catch + "e", If + "FAR OUT", Var("e", "2"), Print + "e", End, End], "2");
    }

    [Fact]
    public void CatchVariable_IsFreshEachTime() =>
        AssertPrints(
            [
                Var("readers", "[]"),
                ForEach + "x IN [1, 2]",
                Try,
                Throw + "x",
                Catch + "e",
                Function + "read()",
                Return + "e",
                End,
                Slip("read", "readers"),
                End,
                End,
                Print + "readers[0]() PLUS readers[1]()",
            ],
            "12");

    [Fact]
    public void TryBody_HidesItsNamesFromTheCatchBodyAndTheOutside()
    {
        AssertFails([Try, Var("x", "1"), Throw + "1", Catch + "e", Print + "x", End], Undefined("x"), (5, Print.Length + 1));
        AssertFails([Try, Var("x", "1"), Catch + "e", End, Print + "x"], Undefined("x"), (5, Print.Length + 1));
        AssertFails([Try, Throw + "1", Catch + "e", End, Print + "e"], Undefined("e"), (5, Print.Length + 1));
    }

    // ------------------------------------------------------------ nesting and control flow

    [Fact]
    public void ErrorsInACatchBody_GoToTheNextTryOut()
    {
        AssertPrints(
            [
                Try,
                Try,
                Throw + "\"first\"",
                Catch + "e",
                Throw + "e PLUS \" second\"",
                End,
                Print + "\"nope\"",
                Catch + "e",
                Print + "e",
                End,
            ],
            "first second");
        AssertFails([Try, Throw + "1", Catch + "e", Print + "1 DIVIDED BY 0", End], ByZero, (4, Print.Length + 3));
    }

    [Fact]
    public void InnerCatch_KeepsTheErrorFromTheOuterOne() =>
        AssertPrints(
            [Try, Try, Throw + "1", Catch + "e", Print + "\"inner\"", End, Print + "\"on\"", Catch + "e", Print + "\"outer\"", End],
            "inner",
            "on");

    [Theory]
    [InlineData(Return + "x", "", "1")]
    [InlineData(Throw + "x", Return + "e PLUS 1", "11")]
    public void Return_LeavesATryOrCatchBody(string body, string handler, string expected) =>
        AssertPrints(
            [Function + "f(x)", Try, body, Catch + "e", handler, End, Return + "\"nope\"", End, Print + "f(1)"],
            expected);

    [Fact]
    public void BreakAndContinue_LeaveTryAndCatchBodies() =>
        AssertPrints(
            [
                ForEach + "x IN [1, 2, 3, 4, 5]",
                Try,
                If + "x IS 1",
                Continue,
                ElseIf + "x IS 2",
                Throw + "x",
                ElseIf + "x IS 4",
                Throw + "x",
                End,
                Print + "x",
                Catch + "e",
                If + "e IS \"2\"",
                Continue,
                End,
                Break,
                End,
                Print + "\"end of \" PLUS x",
                End,
            ],
            "3",
            "end of 3");

    // ------------------------------------------------------------ limits

    [Fact]
    public void CallDepthError_CanBeCaught_AndLeavesRoomForCallsAgain() =>
        AssertPrints(
            [
                .. Down,
                Try,
                "down(513)",
                Catch + "e",
                Print + "e",
                "down(512)",
                Print + "\"recovered\"",
                End,
                "down(512)",
                Print + "\"still fine\"",
            ],
            TooDeep(512),
            "recovered",
            "still fine");

    // Every active call catches the error of the next one and fails again, up to the first.
    [Fact]
    public void EveryActiveCall_CanCatchAndThrowAgain() =>
        AssertPrints(
            [
                Function + "f(n)",
                Try,
                "f(n PLUS 1)",
                Catch + "e",
                Throw + "n",
                End,
                End,
                Try,
                "f(1)",
                Catch + "e",
                Print + "e",
                End,
            ],
            "1");

    [Fact]
    public void NestingDepthError_CanBeCaught() =>
        AssertPrints(
            [.. Nested(129), Try, Print + "x", Catch + "e", Print + "e", End, Print + "x[0] IS x[0]"],
            Nesting,
            "FAR OUT");
}
