using Dudelang.Core.Diagnostics;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

/// <summary>
/// Every runtime error in plan §3, raised by a real program: the exact message, where it points, and that a
/// catch gets the same message without the location. The expected text is typed out from the plan.
/// </summary>
public class ErrorMessageTests
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string End = "SHUT THE FUCK UP DONNY";

    private static string Var(string name, string value) => $"THIS WAS A VALUED {name} IT REALLY TIED THE ROOM TOGETHER AS {value}\n";

    /// <summary>The program, its message, and the line and column of the error.</summary>
    public static TheoryData<string, string, int, int> RuntimeErrors => new()
    {
        // Names
        { Print + "rug", "Were you listening to the Dude's story, Donny? 'rug' has no frame of reference.", 1, 41 },
        { Var("x", "1") + Var("x", "2"), "That's just, like, your opinion, man. 'x' is already declared in this scope.", 2, 19 },
        {
            "DRAWING A LINE IN THE SAND FOR x AS 1\nNEW SHIT HAS COME TO LIGHT FOR x IT'S 2",
            "Across this line you do not cross, Dude! 'x' was drawn in the sand.",
            2,
            32
        },

        // Operators
        { Print + "1 DIVIDED BY 0", "Mark it zero! Division by zero\u2014you're entering a world of pain.", 1, 43 },
        { Print + "1 MODULO 0", "Mark it zero! Division by zero\u2014you're entering a world of pain.", 1, 43 },
        { Print + "1 - \"a\"", "Obviously you're not a golfer. 'MINUS' needs two numbers, but got a number and a string.", 1, 43 },
        { Print + "NOSSING * 1", "Obviously you're not a golfer. 'TIMES' needs two numbers, but got NOSSING and a number.", 1, 49 },
        { Print + "[] / 1", "Obviously you're not a golfer. 'DIVIDED BY' needs two numbers, but got a list and a number.", 1, 44 },
        { Print + "1 % FAR OUT", "Obviously you're not a golfer. 'MODULO' needs two numbers, but got a number and a Boolean.", 1, 43 },
        { Print + "1 PLUS []", "Obviously you're not a golfer. 'PLUS' needs two numbers or at least one string, but got a number and a list.", 1, 43 },
        {
            Print + "1 DRAWS MORE WATER THAN STRANDS",
            "Obviously you're not a golfer. 'DRAWS MORE WATER THAN' needs two numbers or two strings, but got a number and a built-in.",
            1,
            43
        },
        { Print + "-\"a\"", "Obviously you're not a golfer. 'MINUS' needs a number, but got a string.", 1, 41 },

        // Lists and strings
        { Print + "[1][\"a\"]", "Obviously you're not a golfer. An index must be a whole number, but got a string.", 1, 45 },
        { Print + "[1][1.5]", "Obviously you're not a golfer. An index must be a whole number, but got 1.5.", 1, 45 },
        { Print + "[1][-1]", "Over the line, Smokey! Index -1 is out of bounds.", 1, 45 },
        { Print + "1[0]", "Obviously you're not a golfer. Only a list or a string can be indexed, but got a number.", 1, 41 },
        {
            Var("x", "\"abc\"") + "NEW SHIT HAS COME TO LIGHT FOR x[0] IT'S 1",
            "Obviously you're not a golfer. Only a list's elements can be changed, but 'x' is a string.",
            2,
            32
        },
        {
            "FOR EVERY LITTLE LEBOWSKI URBAN ACHIEVER x IN 5\n" + End,
            "Obviously you're not a golfer. Only a list or a string can be looped over, but got a number.",
            1,
            47
        },
        {
            Var("x", "1") + "SLIP 2 UNDER MY DOOR x",
            "Obviously you're not a golfer. Only a list can be appended to, but 'x' is a number.",
            2,
            22
        },

        // Built-ins
        { "STRANDS(1)", "Obviously you're not a golfer. 'STRANDS' needs a list or a string, but got a number.", 1, 9 },
        {
            "BONES_OR_CLAMS([])",
            "Obviously you're not a golfer. 'BONES_OR_CLAMS' needs a number, a string, or a Boolean, but got a list.",
            1,
            16
        },
        { "BONES_OR_CLAMS(\"1e3\")", "Obviously you're not a golfer. 'BONES_OR_CLAMS' can't read \"1e3\" as a number.", 1, 16 },
        {
            "SOMETIMES_YOU_EAT_THE_BAR(1, 2.5)",
            "Obviously you're not a golfer. 'SOMETIMES_YOU_EAT_THE_BAR' needs whole numbers from -9007199254740992 to 9007199254740992, but got 2.5.",
            1,
            30
        },
        {
            "SOMETIMES_YOU_EAT_THE_BAR(2, 1)",
            "Obviously you're not a golfer. 'SOMETIMES_YOU_EAT_THE_BAR' needs the lower number first, but got 2 and 1.",
            1,
            1
        },
        { "SHOMER_SHABBAS(0.5)", "Obviously you're not a golfer. 'SHOMER_SHABBAS' needs a whole number from 0 to 2147483647, but got 0.5.", 1, 16 },

        // Calls
        {
            "THIS IS WHAT HAPPENS WHEN YOU f(a, b)\n" + End + "\nf(1)",
            "What in God's holy name are you blathering about? 'f' expects 2 arguments, got 1.",
            3,
            1
        },
        { Var("x", "5") + "x(1)", "Forget it, Donny. You're out of your element\u2014'x' is not callable.", 2, 1 },
        { "5(1)", "Forget it, Donny. You're out of your element\u2014a number is not callable.", 1, 1 },

        // Asserts, throws, and limits
        {
            "THIS IS NOT NAM, THIS IS BOWLING, THERE ARE RULES BUMMER",
            "Has the whole world gone crazy? Am I the only one around here who gives a shit about the rules? Assertion failed.",
            1,
            1
        },
        { "YOU'RE ENTERING A WORLD OF PAIN \"He peed on my rug\"", "He peed on my rug", 1, 1 },
        {
            "THIS IS WHAT HAPPENS WHEN YOU f()\nf()\n" + End + "\nf()",
            "Nothing is fucked?! Maximum recursion depth (512) exceeded.",
            2,
            1
        },
        {
            Var("x", "[]") + Var("n", "1") + "KEEP ROLLING WHILE n < 129\nNEW SHIT HAS COME TO LIGHT FOR x IT'S [x]\n"
                + "NEW SHIT HAS COME TO LIGHT FOR n IT'S n PLUS 1\n" + End + "\n" + Print + "x",
            "Nothing is fucked?! Maximum nesting depth (128) exceeded.",
            7,
            41
        },
    };

    [Theory]
    [MemberData(nameof(RuntimeErrors))]
    public void RuntimeError_HasItsExactMessageAndLocation(string program, string message, int line, int column)
    {
        var error = Assert.Throws<DudeRuntimeException>(() => Run(program));

        Assert.Equal(message, error.Message);
        Assert.Equal((line, column), (error.Span!.Value.Line, error.Span.Value.Column));
    }

    [Theory]
    [MemberData(nameof(RuntimeErrors))]
    public void RuntimeError_IsCaughtWithoutItsLocation(string program, string message, int line, int column)
    {
        _ = (line, column);

        Assert.Equal(
            message + "\n",
            Run($"NOTHING IS FUCKED HERE\n{program}\nTHE GODDAMN PLANE HAS CRASHED INTO THE MOUNTAIN AS err\n{Print}err\n{End}"));
    }

    /// <summary>Runs a program and gives what it printed.</summary>
    private static string Run(string program)
    {
        var output = new StringWriter { NewLine = "\n" };
        var runner = new DudeRunner(new InterpreterOptions { Output = output, Input = TextReader.Null, Sleep = _ => { } });
        Assert.Empty(runner.Run(program).Errors);
        return output.ToString();
    }
}
