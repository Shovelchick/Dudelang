namespace Dudelang.Core.Runtime;

/// <summary>What a running program needs from its host.</summary>
public sealed class InterpreterOptions
{
    /// <summary>Where printing goes. Its <see cref="TextWriter.NewLine"/> ends each printed line.</summary>
    public required TextWriter Output { get; init; }

    /// <summary>Where input is read from.</summary>
    public required TextReader Input { get; init; }

    /// <summary>Where <c>SOMETIMES_YOU_EAT_THE_BAR</c> gets its numbers. Pass a seeded one for repeatable runs.</summary>
    public Random Random { get; init; } = Random.Shared;

    /// <summary>How <c>SHOMER_SHABBAS</c> waits, given a number of milliseconds that is never negative.</summary>
    public Action<int> Sleep { get; init; } = Thread.Sleep;

    /// <summary>How many function calls may be active at once (plan §3 Limits).</summary>
    public int MaxCallDepth { get; init; } = DudeLimits.MaxCallDepth;

    /// <summary>
    /// How deeply source may nest (plan §3 Limits). <see cref="DudeRunner"/> passes it to the parser; the
    /// interpreter itself never sees source.
    /// </summary>
    public int MaxParseDepth { get; init; } = DudeLimits.MaxParseDepth;
}
