using FlowPulse.Domain.ValueObjects;
using FluentAssertions;

namespace FlowPulse.Domain.Tests.Entities;

public class DelayDurationTests
{
    [Fact]
    public void None_ReturnsZeroTimeSpan()
    {
        var delay = DelayDuration.None();
        delay.Value.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void FromMinutes_CorrectValue()
    {
        var delay = DelayDuration.FromMinutes(30);
        delay.Value.Should().Be(TimeSpan.FromMinutes(30));
    }

    [Fact]
    public void FromHours_CorrectValue()
    {
        var delay = DelayDuration.FromHours(2);
        delay.Value.Should().Be(TimeSpan.FromHours(2));
    }

    [Fact]
    public void FromMinutes_NegativeValue_Throws()
    {
        var act = () => DelayDuration.FromMinutes(-1);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void FromHours_NegativeValue_Throws()
    {
        var act = () => DelayDuration.FromHours(-1);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = DelayDuration.FromMinutes(10);
        var b = DelayDuration.FromMinutes(10);
        a.Should().Be(b);
    }

    [Fact]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = DelayDuration.FromMinutes(10);
        var b = DelayDuration.FromMinutes(20);
        a.Should().NotBe(b);
    }
}
