namespace Dudelang.Core.Runtime;

/// <summary>What a running program needs from its host.</summary>
public sealed class InterpreterOptions
{
    /// <summary>Where printing goes. Its <see cref="TextWriter.NewLine"/> ends each printed line.</summary>
    public required TextWriter Output { get; init; }

    /// <summary>Where input is read from.</summary>
    public required TextReader Input { get; init; }
}
