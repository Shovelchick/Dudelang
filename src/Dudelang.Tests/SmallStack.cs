using System.Runtime.CompilerServices;

namespace Dudelang.Tests;

/// <summary>Checks the host-stack backstop by running code when the stack is nearly used up.</summary>
internal static class SmallStack
{
    /// <summary>
    /// Runs <paramref name="action"/> on a small-stack thread after recursing until
    /// <see cref="RuntimeHelpers.TryEnsureSufficientExecutionStack"/> says the stack is nearly spent.
    /// </summary>
    public static T RunWithAlmostNoneLeft<T>(Func<T> action)
    {
        T? result = default;
        Exception? failure = null;

        var thread = new Thread(
            () =>
            {
                try
                {
                    result = ConsumeStackThenRun(action);
                }
                catch (Exception e)
                {
                    failure = e;
                }
            },
            maxStackSize: 1024 * 1024);
        thread.Start();
        thread.Join();

        if (failure is not null)
        {
            throw new InvalidOperationException("The small-stack thread failed.", failure);
        }

        return result!;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static T ConsumeStackThenRun<T>(Func<T> action)
    {
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return action();
        }

        Span<byte> padding = stackalloc byte[512];
        padding[0] = 1;
        var value = ConsumeStackThenRun(action);
        GC.KeepAlive(padding.ToArray());
        return value;
    }
}
