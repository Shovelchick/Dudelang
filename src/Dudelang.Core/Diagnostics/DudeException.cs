namespace Dudelang.Core.Diagnostics;

/// <summary>Base type for every error Dudelang itself reports, as opposed to a host bug.</summary>
public abstract class DudeException : Exception
{
    private protected DudeException(DudeError error)
        : base(RequireError(error).Message)
    {
        Error = error;
    }

    public DudeError Error { get; }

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
    public DudeSyntaxException(DudeError error)
        : base(error)
    {
    }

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
    public DudeRuntimeException(DudeError error)
        : base(error)
    {
    }

    public DudeRuntimeException(string message, SourceSpan? span = null)
        : this(new DudeError(message, span))
    {
    }
}
