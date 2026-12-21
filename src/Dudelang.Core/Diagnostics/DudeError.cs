namespace Dudelang.Core.Diagnostics;

/// <summary>
/// One themed diagnostic: the message plus, when known, where it happened. Errors raised deep inside
/// value code (display, equality) have no location; the interpreter adds one when it reports them.
/// </summary>
public sealed class DudeError
{
    /// <summary>Creates a diagnostic.</summary>
    /// <param name="message">The themed message, without a location.</param>
    /// <param name="span">Where it happened, or null when that is not known.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="message"/> is null.
    /// </exception>
    public DudeError(string message, SourceSpan? span = null)
    {
        ArgumentNullException.ThrowIfNull(message);

        Message = message;
        Span = span;
    }

    /// <summary>The themed message, without a location.</summary>
    public string Message { get; }

    /// <summary>Where the problem is in the source, or null when that is not known.</summary>
    public SourceSpan? Span { get; }
}
