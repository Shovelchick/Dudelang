namespace Dudelang.Core.Runtime;

/// <summary>
/// Default limits (plan §3 Limits). Every recursive part of the implementation has a depth limit, so
/// hostile or accidental input produces a themed error instead of crashing the process. The display
/// limit is different: it shortens the text instead of raising an error.
/// </summary>
public static class DudeLimits
{
    /// <summary>Active Dudelang function calls (user functions and built-ins).</summary>
    public const int MaxCallDepth = 512;

    /// <summary>Nesting in source: groups, lists, argument lists, indexes, prefix operators and blocks.</summary>
    public const int MaxParseDepth = 256;

    /// <summary>List nesting while displaying or comparing values.</summary>
    public const int MaxValueDepth = 128;

    /// <summary>List elements shown in one display string, counted across all nested lists.</summary>
    public const int MaxDisplayElements = 10_000;
}
