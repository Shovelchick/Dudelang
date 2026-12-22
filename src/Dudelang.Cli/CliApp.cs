using System.Text;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using Dudelang.Core.Parsing;
using Dudelang.Core.Runtime;

namespace Dudelang.Cli;

/// <summary>
/// The command line (plan §4 Detail 6): everything <c>Program.Main</c> does, over readers and writers so
/// tests can drive it without a console.
/// </summary>
public static class CliApp
{
    /// <summary>The program ran, or the REPL session ended normally.</summary>
    public const int Success = 0;

    /// <summary>A syntax error or an uncaught runtime error.</summary>
    public const int DudelangError = 1;

    /// <summary>The arguments were wrong or the file could not be read.</summary>
    public const int UsageError = 2;

    internal const string Usage =
        "Usage: dudelang [run] <file.dude> | dudelang --tokens <file.dude> | dudelang --ast <file.dude> | dudelang";

    /// <summary>Runs the command in <paramref name="args"/>.</summary>
    /// <param name="args">The command-line arguments, without the program name.</param>
    /// <param name="stdin">Where input is read from.</param>
    /// <param name="stdout">Where output goes.</param>
    /// <param name="stderr">Where diagnostics go.</param>
    /// <returns>
    /// The process exit code: <see cref="Success"/>, <see cref="DudelangError"/>, or <see cref="UsageError"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="args"/> or <paramref name="stdin"/> or <paramref name="stdout"/> or <paramref name="stderr"/> is
    /// null.
    /// </exception>
    public static int Run(string[] args, TextReader stdin, TextWriter stdout, TextWriter stderr)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(stdin);
        ArgumentNullException.ThrowIfNull(stdout);
        ArgumentNullException.ThrowIfNull(stderr);

        if (args.Length == 0)
        {
            return new Repl(stdin, stdout, stderr).Run();
        }

        return args[0] switch
        {
            "run" => WithFile(args, 1, stderr, file => RunFile(file, stdin, stdout, stderr)),
            "--tokens" => WithFile(args, 1, stderr, file => DumpTokens(file, stdout, stderr)),
            "--ast" => WithFile(args, 1, stderr, file => DumpAst(file, stdout, stderr)),
            _ => WithFile(args, 0, stderr, file => RunFile(file, stdin, stdout, stderr)),
        };
    }

    /// <summary>
    /// Formats a diagnostic as <c>file:line:column: message</c>, or <c>file: message</c> without a location.
    /// </summary>
    /// <param name="file">The name to show for the source.</param>
    /// <param name="error">The diagnostic.</param>
    /// <returns>The formatted line.</returns>
    public static string Format(string file, DudeError error) =>
        error.Span is { } span
            ? $"{file}:{span.Line}:{span.Column}: {error.Message}"
            : $"{file}: {error.Message}";

    internal static void ReportAll(string file, IEnumerable<DudeError> errors, TextWriter stderr)
    {
        foreach (var error in errors)
        {
            stderr.WriteLine(Format(file, error));
        }
    }

    // `skip` is how many leading arguments name the command; exactly one file must follow them.
    private static int WithFile(string[] args, int skip, TextWriter stderr, Func<string, int> action)
    {
        var rest = args.Length - skip;
        if (rest != 1 || args[skip].StartsWith('-'))
        {
            stderr.WriteLine(Usage);
            return UsageError;
        }

        return action(args[skip]);
    }

    private static bool TryRead(string file, TextWriter stderr, out string source)
    {
        source = string.Empty;
        if (!File.Exists(file))
        {
            stderr.WriteLine($"dudelang: can't find file '{file}'");
            return false;
        }

        try
        {
            source = File.ReadAllText(file);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            stderr.WriteLine($"dudelang: can't read file '{file}': {e.Message}");
            return false;
        }
    }

    private static int RunFile(string file, TextReader stdin, TextWriter stdout, TextWriter stderr)
    {
        if (!TryRead(file, stderr, out var source))
        {
            return UsageError;
        }

        var runner = new DudeRunner(new InterpreterOptions { Output = stdout, Input = stdin });
        try
        {
            var parsed = runner.Run(source);
            if (parsed.Succeeded)
            {
                return Success;
            }

            // A file that ends inside a block or bracket has simply reached its end: it is an error here.
            ReportAll(file, parsed.Errors, stderr);
            return DudelangError;
        }
        catch (DudeRuntimeException e)
        {
            stderr.WriteLine(Format(file, e.Error));
            return DudelangError;
        }
    }

    private static int DumpTokens(string file, TextWriter stdout, TextWriter stderr)
    {
        if (!TryRead(file, stderr, out var source))
        {
            return UsageError;
        }

        var lexed = DudeRunner.OnLargeStack(() => Lexer.Tokenize(source));
        foreach (var token in lexed.Tokens)
        {
            stdout.WriteLine(FormatToken(token));
        }

        ReportAll(file, lexed.Errors, stderr);
        return lexed.Errors.Count == 0 ? Success : DudelangError;
    }

    private static string FormatToken(Token token)
    {
        var text = new StringBuilder(token.Text)
            .Replace("\r", "\\r")
            .Replace("\n", "\\n")
            .Replace("\t", "\\t");
        return $"{token.Span.Line}:{token.Span.Column}  {token.Type}  {text}";
    }

    private static int DumpAst(string file, TextWriter stdout, TextWriter stderr)
    {
        if (!TryRead(file, stderr, out var source))
        {
            return UsageError;
        }

        try
        {
            var parsed = DudeRunner.OnLargeStack(() =>
            {
                var result = Parser.Parse(source);
                return (result, Text: result.Succeeded ? AstPrinter.Print(result.Program) : null);
            });
            if (parsed.Text is null)
            {
                ReportAll(file, parsed.result.Errors, stderr);
                return DudelangError;
            }

            stdout.WriteLine(parsed.Text);
            return Success;
        }
        catch (DudeSyntaxException e)
        {
            stderr.WriteLine(Format(file, e.Error));
            return DudelangError;
        }
    }
}
