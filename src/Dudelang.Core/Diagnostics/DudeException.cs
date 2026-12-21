namespace Dudelang.Core.Diagnostics;

/// <summary>Base type for every error Dudelang itself reports, as opposed to a host bug.</summary>
public abstract class DudeException : Exception
{
    private protected DudeException(DudeError error)
        : base(RequireError(error).Message)
    {
        Error = error;
    }

    /// <summary>The diagnostic this exception carries.</summary>
    public DudeError Error { get; }

    /// <summary>Where the problem is in the source, or null when that is not known.</summary>
    public SourceSpan? Span => Error.Span;

    private static DudeError RequireError(DudeError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return error;
    }
}

/// <summary>A problem found before anything runs (lexing or parsing).</summary>
public sealed class DudeSyntaxException : DudeException
{
    /// <summary>Creates an exception for an existing diagnostic.</summary>
    /// <param name="error">The diagnostic.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="error"/> is null.
    /// </exception>
    public DudeSyntaxException(DudeError error)
        : base(error)
    {
    }

    /// <summary>Creates an exception from a message and an optional location.</summary>
    /// <param name="message">The themed message, without a location.</param>
    /// <param name="span">Where it happened, or null when that is not known.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="message"/> is null.
    /// </exception>
    public DudeSyntaxException(string message, SourceSpan? span = null)
        : this(new DudeError(message, span))
    {
    }
}

/// <summary>
/// A problem found while running. Only this type is catchable by Dudelang's own try/catch; any other
/// .NET exception is a host bug and must never be swallowed by user code.
/// </summary>
public sealed class DudeRuntimeException : DudeException
{
    /// <summary>Creates an exception for an existing diagnostic.</summary>
    /// <param name="error">The diagnostic.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="error"/> is null.
    /// </exception>
    public DudeRuntimeException(DudeError error)
        : base(error)
    {
    }

    /// <summary>Creates an exception from a message and an optional location.</summary>
    /// <param name="message">The themed message, without a location.</param>
    /// <param name="span">Where it happened, or null when that is not known.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="message"/> is null.
    /// </exception>
    public DudeRuntimeException(string message, SourceSpan? span = null)
        : this(new DudeError(message, span))
    {
    }
}
