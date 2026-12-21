using System.Text;

namespace Dudelang.Cli;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (!OperatingSystem.IsWindows())
        {
            return CliApp.Run(args, Console.In, Console.Out, Console.Error);
        }

        // Windows reads and writes in the console's code page, which can't hold the em-dash in two messages or
        // most text a program prints, and redirected streams follow it too. So, as on macOS and Linux, files and
        // pipes get UTF-8, and a console window gets UTF-16, which Windows writes and reads as Unicode without
        // changing the console's code page (plan §4 Detail 6). Set before Console.In, Out, or Error is first used.
        if (!Console.IsOutputRedirected || !Console.IsErrorRedirected)
        {
            Console.OutputEncoding = Encoding.Unicode;
        }

        if (!Console.IsInputRedirected)
        {
            Console.InputEncoding = Encoding.Unicode;
        }

        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        var stdin = Console.IsInputRedirected
            ? TextReader.Synchronized(new StreamReader(Console.OpenStandardInput(), utf8))
            : Console.In;
        var stdout = Console.IsOutputRedirected ? Utf8Writer(Console.OpenStandardOutput(), utf8) : Console.Out;
        var stderr = Console.IsErrorRedirected ? Utf8Writer(Console.OpenStandardError(), utf8) : Console.Error;

        return CliApp.Run(args, stdin, stdout, stderr);
    }

    private static TextWriter Utf8Writer(Stream stream, Encoding utf8) =>
        TextWriter.Synchronized(new StreamWriter(stream, utf8) { AutoFlush = true });
}
