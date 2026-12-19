namespace Dudelang.Core.Diagnostics;

/// <summary>
/// One themed diagnostic: the message plus, when known, where it happened. Errors raised deep inside
/// value code (display, equality) have no location; the interpreter adds one when it reports them.
/// </summary>
public sealed class DudeError
{
    public DudeError(string message, SourceSpan? span = null)
    {
        ArgumentNullException.ThrowIfNull(message);

        Message = message;
        Span = span;
    }

    public string Message { get; }

    public SourceSpan? Span { get; }
}
