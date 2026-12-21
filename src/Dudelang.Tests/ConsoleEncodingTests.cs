namespace Dudelang.Tests;

/// <summary>
/// The real command line reads and writes UTF-8 through redirected streams on every platform (plan §4 Detail 6), so
/// the em-dash in two messages and any text a program prints survive. On Windows the console's code page would
/// otherwise lose them, which only a child process can show.
/// </summary>
public sealed class ConsoleEncodingTests : IDisposable
{
    private const string Print = "I'LL TELL YOU WHAT I'M BLATHERING ABOUT ";
    private const string Text = "The Dude\u2019s rug \u2014 \u00A1\u00FCber! \U0001F3B3";

    private readonly string _directory = Directory.CreateTempSubdirectory("dudelang-encoding-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void Run_ReadsAndWritesUtf8_AndKeepsTheEmDashInMessages()
    {
        var file = Path.Combine(_directory, "encoding.dude");
        File.WriteAllText(file, $"{Print}\"{Text}\"\n{Print}WHERE'S THE FUCKING MONEY LEBOWSKI\n{Print}1 DIVIDED BY 0\n");

        var (code, output, error) = CliProcess.Run("\u00DCn\u00EFc\u00F6d\u00E9 \u2014 \u201Cquoted\u201D\n", "run", file);

        Assert.Equal(1, code);
        Assert.Equal($"{Text}\n\u00DCn\u00EFc\u00F6d\u00E9 \u2014 \u201Cquoted\u201D\n", output);
        Assert.Equal(
            $"{file}:3:{Print.Length + 3}: Mark it zero! Division by zero\u2014you're entering a world of pain.\n",
            error);
    }

    [Fact]
    public void Repl_ReadsAndWritesUtf8_AndKeepsTheEmDashInMessages()
    {
        var (code, output, error) = CliProcess.Run($"{Print}\"{Text}\"\n5(1)\n.exit\n");

        Assert.Equal(0, code);
        Assert.Equal($"> {Text}\n> > ", output);
        Assert.Equal("<repl>:1:1: Forget it, Donny. You're out of your element\u2014a number is not callable.\n", error);
    }
}
