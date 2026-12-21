using Dudelang.Core.Diagnostics;
using Dudelang.Core.Lexing;
using Dudelang.Core.Runtime;

namespace Dudelang.Cli;

/// <summary>
/// The interactive session (plan §4 Detail 6). After each line the whole pending buffer goes to
/// <see cref="DudeRunner"/>: valid input runs, input that only needs more lines waits, and anything else is
/// reported and dropped. One runner serves the whole session, so names and side effects carry over.
/// </summary>
public sealed class Repl
{
    internal const string FileName = "<repl>";
    internal const string Prompt = "> ";
    internal const string ContinuationPrompt = "... > ";
    internal const string ExitCommand = ".exit";
    internal const string CancelCommand = ".cancel";

    private readonly TextReader _stdin;
    private readonly TextWriter _stdout;
    private readonly TextWriter _stderr;

    /// <summary>Creates a session over the given streams.</summary>
    /// <param name="stdin">Where input is read from.</param>
    /// <param name="stdout">Where output goes.</param>
    /// <param name="stderr">Where diagnostics go.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="stdin"/> or <paramref name="stdout"/> or <paramref name="stderr"/> is null.
    /// </exception>
    public Repl(TextReader stdin, TextWriter stdout, TextWriter stderr)
    {
        ArgumentNullException.ThrowIfNull(stdin);
        ArgumentNullException.ThrowIfNull(stdout);
        ArgumentNullException.ThrowIfNull(stderr);

        _stdin = stdin;
        _stdout = stdout;
        _stderr = stderr;
    }

    /// <summary>Reads lines until a quit command or the end of input.</summary>
    /// <returns>Always <see cref="CliApp.Success"/>.</returns>
    public int Run()
    {
        var runner = new DudeRunner(new InterpreterOptions { Output = _stdout, Input = _stdin });
        var pending = new System.Text.StringBuilder();

        while (true)
        {
            _stdout.Write(pending.Length == 0 ? Prompt : ContinuationPrompt);
            _stdout.Flush();

            var line = _stdin.ReadLine();
            if (line is null)
            {
                _stdout.WriteLine();
                if (pending.Length > 0)
                {
                    ReportEndOfInput(runner, pending.ToString());
                }

                return CliApp.Success;
            }

            var command = line.Trim();
            if (command == ExitCommand || IsQuitPhrase(line))
            {
                return CliApp.Success;
            }

            if (command == CancelCommand)
            {
                pending.Clear();
                continue;
            }

            if (pending.Length == 0 && command.Length == 0)
            {
                continue;
            }

            pending.Append(line).Append('\n');
            if (!Submit(runner, pending.ToString()))
            {
                continue;
            }

            pending.Clear();
        }
    }

    // True when the line is only WELP, THAT ABOUT DOES HER, in any spelling the lexer accepts for it
    // (case, comma, spacing) and with any comments around it.
    private static bool IsQuitPhrase(string line)
    {
        var lexed = Lexer.Tokenize(line);
        return lexed.Errors.Count == 0
            && lexed.Tokens.Count > 0
            && lexed.Tokens[0].Type == TokenType.ProgramEnd
            && lexed.Tokens.Skip(1).All(token => token.Type is TokenType.Newline or TokenType.EndOfInput);
    }

    // True when the buffer is finished with, whether it ran or was rejected; false when it needs more lines.
    private bool Submit(DudeRunner runner, string source)
    {
        try
        {
            var parsed = runner.Run(source);
            if (parsed.Succeeded)
            {
                return true;
            }

            if (parsed.IsIncomplete)
            {
                return false;
            }

            CliApp.ReportAll(FileName, WithoutUnfinished(parsed.Errors), _stderr);
        }
        catch (DudeRuntimeException e)
        {
            _stderr.WriteLine(CliApp.Format(FileName, e.Error));
        }

        return true;
    }

    // An entry rejected while a block, bracket, or comment is still open wasn't finished yet, so saying that
    // its terminator is missing would be a false error (plan §4 Detail 6). The end of input still reports it.
    private static IEnumerable<DudeError> WithoutUnfinished(IReadOnlyList<DudeError> errors)
    {
        var real = errors.Where(error => !IsUnfinished(error)).ToList();
        return real.Count > 0 ? real : errors;
    }

    private static bool IsUnfinished(DudeError error) =>
        error.Span is { Line: var line }
        && (error.Message == Messages.UnterminatedBlock(line)
            || error.Message == Messages.UnterminatedComment(line)
            || error.Message == Messages.UnclosedBracket("(", ")", line)
            || error.Message == Messages.UnclosedBracket("[", "]", line));

    // The input ended while a submission was open, so it is an error as at the end of a file.
    private void ReportEndOfInput(DudeRunner runner, string source)
    {
        try
        {
            var parsed = runner.Run(source);
            if (!parsed.Succeeded)
            {
                CliApp.ReportAll(FileName, parsed.Errors, _stderr);
            }
        }
        catch (DudeRuntimeException e)
        {
            _stderr.WriteLine(CliApp.Format(FileName, e.Error));
        }
    }
}
