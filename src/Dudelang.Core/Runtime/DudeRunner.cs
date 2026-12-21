using System.Runtime.ExceptionServices;
using Dudelang.Core.Diagnostics;
using Dudelang.Core.Parsing;

namespace Dudelang.Core.Runtime;

/// <summary>
/// Parses and runs source on a thread with a stack large enough for the limits in plan §3, whatever thread
/// the caller is on. Sources run one after another share one global scope, like the lines of a REPL session.
/// </summary>
public sealed class DudeRunner
{
    // Reserved, not used up front. Each limit on its own needs under 1.5 MB (measured in Step 10A, StackHeadroomTests);
    // the rest is for limits combined, such as 512 calls that each sit inside deeply nested expressions.
    private const int StackSize = 64 * 1024 * 1024;

    private readonly Interpreter _interpreter;
    private readonly int _maxParseDepth;

    /// <summary>Creates a runner with a new global scope.</summary>
    /// <param name="options">What running programs need from the host.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="options"/> is null.
    /// </exception>
    public DudeRunner(InterpreterOptions options)
    {
        _interpreter = new Interpreter(options);
        _maxParseDepth = options.MaxParseDepth;
    }

    /// <summary>Parses <paramref name="source"/> and, if it has no syntax errors, runs it to the end.</summary>
    /// <param name="source">The program text.</param>
    /// <returns>What parsing produced. Nothing ran unless <see cref="ParseResult.Succeeded"/> is true.</returns>
    /// <exception cref="DudeRuntimeException">
    /// The program failed while running. Any other exception comes from the host, such as from its output, and reaches
    /// the caller unchanged too.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/> is null.
    /// </exception>
    public ParseResult Run(string source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return OnLargeStack(() =>
        {
            var parsed = Parser.Parse(source, _maxParseDepth);
            if (parsed.Succeeded)
            {
                _interpreter.Run(parsed.Program);
            }

            return parsed;
        });
    }

    /// <summary>
    /// Runs <paramref name="action"/> on a thread with the same large stack, for work that only reads source, such as
    /// dumping tokens or the AST. Exceptions reach the caller unchanged.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="action">The work to run.</param>
    /// <returns>What <paramref name="action"/> returned.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="action"/> is null.
    /// </exception>
    public static T OnLargeStack<T>(Func<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        T? result = default;
        ExceptionDispatchInfo? failure = null;

        var thread = new Thread(
            () =>
            {
                // An exception that leaves a thread ends the process, so every one is carried to the caller.
                try
                {
                    result = action();
                }
                catch (Exception e)
                {
                    failure = ExceptionDispatchInfo.Capture(e);
                }
            },
            StackSize)
        {
            Name = "Dudelang",
            IsBackground = true,
        };
        thread.Start();
        thread.Join();

        failure?.Throw();
        return result!;
    }
}
