namespace Dudelang.Core.Runtime;

/// <summary>How a statement finished.</summary>
internal enum ExecKind
{
    Normal,
    Break,
    Continue,
    Return,
}

/// <summary>
/// What running a statement tells its parent. Loops consume break and continue, functions consume return,
/// and blocks stop at anything that isn't normal and pass it up. This keeps exceptions out of ordinary
/// control flow.
/// </summary>
/// <param name="Value">The returned value; null unless <paramref name="Kind"/> is <see cref="ExecKind.Return"/>.</param>
internal readonly record struct ExecResult(ExecKind Kind, DudeValue? Value = null)
{
    public static ExecResult Normal => new(ExecKind.Normal);

    public static ExecResult Break => new(ExecKind.Break);

    public static ExecResult Continue => new(ExecKind.Continue);

    public static ExecResult Return(DudeValue value) => new(ExecKind.Return, value);
}
