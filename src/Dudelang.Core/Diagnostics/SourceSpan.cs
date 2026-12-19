namespace Dudelang.Core.Diagnostics;

/// <summary>
/// Where a diagnostic points in the source. <see cref="Line"/> and <see cref="Column"/> are 1-based;
/// <see cref="Length"/> counts characters and may be zero (for example, a problem found at end of input).
/// </summary>
public readonly record struct SourceSpan
{
    public SourceSpan(int line, int column, int length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(line, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(column, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        Line = line;
        Column = column;
        Length = length;
    }

    public int Line { get; }

    public int Column { get; }

    public int Length { get; }
}
