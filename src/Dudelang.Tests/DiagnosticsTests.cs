using Dudelang.Core.Diagnostics;
using Dudelang.Core.Runtime;

namespace Dudelang.Tests;

public class DiagnosticsTests
{
    [Fact]
    public void DudeLimits_HaveTheDocumentedDefaults()
    {
        Assert.Equal(512, DudeLimits.MaxCallDepth);
        Assert.Equal(256, DudeLimits.MaxParseDepth);
        Assert.Equal(128, DudeLimits.MaxValueDepth);
        Assert.Equal(10_000, DudeLimits.MaxDisplayElements);
        Assert.Equal(1_000_000, DudeLimits.MaxStringLength);
    }

    [Fact]
    public void SourceSpan_KeepsLineColumnAndLength()
    {
        var span = new SourceSpan(3, 7, 5);

        Assert.Equal(3, span.Line);
        Assert.Equal(7, span.Column);
        Assert.Equal(5, span.Length);
        Assert.Equal(new SourceSpan(3, 7, 5), span);
    }

    [Fact]
    public void SourceSpan_AllowsAZeroLength()
    {
        Assert.Equal(0, new SourceSpan(1, 1, 0).Length);
    }

    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(-1, 1, 0)]
    [InlineData(1, 0, 0)]
    [InlineData(1, -4, 0)]
    [InlineData(1, 1, -1)]
    public void SourceSpan_RejectsOutOfRangeValues(int line, int column, int length)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SourceSpan(line, column, length));
    }

    [Fact]
    public void DudeError_HoldsMessageAndOptionalSpan()
    {
        var located = new DudeError("boom", new SourceSpan(2, 4, 1));
        var unlocated = new DudeError("boom");

        Assert.Equal("boom", located.Message);
        Assert.Equal(new SourceSpan(2, 4, 1), located.Span);
        Assert.Null(unlocated.Span);
        Assert.Throws<ArgumentNullException>(() => new DudeError(null!));
    }

    [Fact]
    public void DudeSyntaxException_CarriesItsErrorAndSpan()
    {
        var exception = new DudeSyntaxException("bad token", new SourceSpan(1, 2, 3));

        Assert.IsAssignableFrom<DudeException>(exception);
        Assert.Equal("bad token", exception.Message);
        Assert.Equal("bad token", exception.Error.Message);
        Assert.Equal(new SourceSpan(1, 2, 3), exception.Span);
    }

    [Fact]
    public void DudeRuntimeException_CarriesItsErrorAndSpan()
    {
        var error = new DudeError("oops", new SourceSpan(9, 1, 2));
        var exception = new DudeRuntimeException(error);

        Assert.IsAssignableFrom<DudeException>(exception);
        Assert.Same(error, exception.Error);
        Assert.Equal("oops", exception.Message);
        Assert.Equal(new SourceSpan(9, 1, 2), exception.Span);
        Assert.Null(new DudeRuntimeException("no location").Span);
    }

    [Fact]
    public void DudeExceptions_RejectANullError()
    {
        Assert.Throws<ArgumentNullException>(() => new DudeRuntimeException((DudeError)null!));
        Assert.Throws<ArgumentNullException>(() => new DudeSyntaxException((DudeError)null!));
    }

    [Fact]
    public void SyntaxAndRuntimeExceptions_AreDistinctTypes()
    {
        Assert.False(typeof(DudeRuntimeException).IsAssignableFrom(typeof(DudeSyntaxException)));
        Assert.False(typeof(DudeSyntaxException).IsAssignableFrom(typeof(DudeRuntimeException)));
    }
}
