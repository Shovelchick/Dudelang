namespace Dudelang.Core.Diagnostics;

/// <summary>
/// Where a diagnostic points in the source. <see cref="Line"/> and <see cref="Column"/> are 1-based;
/// <see cref="Length"/> counts characters and may be zero (for example, a problem found at end of input).
/// </summary>
public readonly record struct SourceSpan
{
    /// <summary>Creates a span.</summary>
    /// <param name="line">The 1-based line.</param>
    /// <param name="column">The 1-based column.</param>
    /// <param name="length">The number of characters, which may be zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="line"/> or <paramref name="column"/> is less than 1, or <paramref name="length"/> is negative.
    /// </exception>
    public SourceSpan(int line, int column, int length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(line, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(column, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        Line = line;
        Column = column;
        Length = length;
    }

    /// <summary>The 1-based line.</summary>
    public int Line { get; }

    /// <summary>The 1-based column.</summary>
    public int Column { get; }

    /// <summary>The number of characters covered, which may be zero.</summary>
    public int Length { get; }
}
