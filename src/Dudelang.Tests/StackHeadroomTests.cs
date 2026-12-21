using System.Globalization;
using System.Runtime.InteropServices;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

/// <summary>
/// How much stack the limits in plan §3 Limits really need (plan §5 Step 10A). <see cref="DudeRunner"/> reserves
/// 64 MB; each limit on its own must fit in an eighth of that on every platform, so a change that makes the
/// interpreter much hungrier fails here before it reaches the host-stack backstop in real programs.
/// </summary>
/// <remarks>
/// <see cref="MeasureStackUse"/> prints the smallest stack each case needs on the platform it runs on. It is explicit,
/// so it runs only when asked for: <c>dotnet Dudelang.Tests.dll -class Dudelang.Tests.StackHeadroomTests -explicit
/// only -showLiveOutput</c> from the test output folder, as CI does on each platform.
/// </remarks>
public sealed class StackHeadroomTests(ITestOutputHelper output)
{
    private const int Headroom = 8 * 1024 * 1024;
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";

    private static string Repeat(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

    // down(511) makes 512 active calls; `wrap` goes around every call it makes.
    private static string Down(string wrap) =>
        "THIS IS WHAT HAPPENS WHEN YOU down(n)\nAM I WRONG THAT n IS 0\nTHROWING ROCKS TONIGHT 0\nSHUT THE FUCK UP DONNY\n"
            + "THROWING ROCKS TONIGHT " + wrap + "down(n MINUS 1)\nSHUT THE FUCK UP DONNY\n" + Print + "down(511)";

    private static string Deep(string name) =>
        $"THIS WAS A VALUED {name} IT REALLY TIED THE ROOM TOGETHER AS []\n"
            + $"THIS WAS A VALUED {name}i IT REALLY TIED THE ROOM TOGETHER AS 1\n"
            + $"KEEP ROLLING WHILE {name}i < 128\n"
            + $"NEW SHIT HAS COME TO LIGHT FOR {name} IT'S [{name}]\n"
            + $"NEW SHIT HAS COME TO LIGHT FOR {name}i IT'S {name}i PLUS 1\n"
            + "SHUT THE FUCK UP DONNY\n";

    private static readonly Dictionary<string, string> Limits = new(StringComparer.Ordinal)
    {
        ["512 calls"] = Down(""),
        ["256 parentheses"] = Print + Repeat("(", 256) + "1" + Repeat(")", 256),
        ["256 NOT"] = Print + Repeat("NOT ", 256) + "BUMMER",
        ["256 unary minuses"] = Print + Repeat("- ", 256) + "1",
        ["256 lists"] = Print + "STRANDS(" + Repeat("[", 255) + "1" + Repeat("]", 255) + ")",
        ["256 indexes"] = "THIS WAS A VALUED x IT REALLY TIED THE ROOM TOGETHER AS [0]\n" + Print + Repeat("x[", 256) + "0" + Repeat("]", 256),
        ["256 argument lists"] = "THIS IS WHAT HAPPENS WHEN YOU f(a)\nTHROWING ROCKS TONIGHT a\nSHUT THE FUCK UP DONNY\n"
            + Print + Repeat("f(", 256) + "1" + Repeat(")", 256),
        ["256 blocks"] = Repeat("AM I WRONG THAT FAR OUT\n", 256) + Print + "1\n" + Repeat("SHUT THE FUCK UP DONNY\n", 256),
        ["128-deep lists, displayed and compared"] = Deep("a") + Deep("b") + Print + "STRANDS(WHITE_RUSSIAN(a))\n" + Print + "a IS b",
    };

    // Limits combined: more than any one of them needs, and allowed to end in the backstop's error instead.
    private static readonly Dictionary<string, string> Combined = new(StringComparer.Ordinal)
    {
        ["512 calls, each under 100 unary minuses"] = Down(Repeat("- ", 100)),
        ["512 calls, each under 250 unary minuses"] = Down(Repeat("- ", 250)),
    };

    public static TheoryData<string> LimitNames => [.. Limits.Keys];

    [Theory]
    [MemberData(nameof(LimitNames))]
    public void EachLimit_FitsInAnEighthOfTheRunnersStack(string name) =>
        Assert.True(Fits(Limits[name], Headroom), $"'{name}' needs more than {Headroom / (1024 * 1024)} MB of stack.");

    [Fact(Explicit = true)]
    public void MeasureStackUse()
    {
#if DEBUG
        const string configuration = "Debug";
#else
        const string configuration = "Release";
#endif
        output.WriteLine($"{RuntimeInformation.OSDescription}, {RuntimeInformation.ProcessArchitecture}, {RuntimeInformation.FrameworkDescription}, {configuration}");

        foreach (var (name, source) in Limits.Concat(Combined))
        {
            output.WriteLine(Smallest(source) is { } bytes
                ? string.Create(CultureInfo.InvariantCulture, $"{name}: {bytes / (1024.0 * 1024.0):F2} MB")
                : $"{name}: needs more than 64 MB (ends in the nesting-depth error)");
        }
    }

    // Binary search to within 16 KB, between the smallest stack a thread can have and what DudeRunner reserves.
    private static int? Smallest(string source)
    {
        int low = 256 * 1024, high = 64 * 1024 * 1024;
        if (!Fits(source, high))
        {
            return null;
        }

        while (high - low > 16 * 1024)
        {
            var middle = low + ((high - low) / 2);
            if (Fits(source, middle))
            {
                high = middle;
            }
            else
            {
                low = middle;
            }
        }

        return high;
    }

    /// <summary>
    /// Parses, prints and runs <paramref name="source"/> on a thread with <paramref name="stackSize"/> bytes of stack.
    /// False if the host-stack backstop stopped it; the backstop always ends in a themed error, never a crash.
    /// </summary>
    private static bool Fits(string source, int stackSize)
    {
        var fits = false;
        Exception? unexpected = null;
        var thread = new Thread(
            () =>
            {
                try
                {
                    var parsed = Parser.Parse(source);
                    if (parsed.Succeeded)
                    {
                        AstPrinter.Print(parsed.Program);
                        new Interpreter(new InterpreterOptions { Output = TextWriter.Null, Input = TextReader.Null }).Run(parsed.Program);
                        fits = true;
                    }
                }
                catch (DudeException)
                {
                }
                catch (Exception e)
                {
                    unexpected = e;
                }
            },
            stackSize);
        thread.Start();
        thread.Join();

        Assert.Null(unexpected);
        return fits;
    }
}
