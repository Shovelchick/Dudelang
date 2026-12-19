using Dudelang.Core;

namespace Dudelang.Tests;

public class SmokeTests
{
    [Fact]
    public void CoreAssembly_IsReferenced()
    {
        Assert.Equal("Dudelang.Core", typeof(AssemblyMarker).Assembly.GetName().Name);
    }
}
