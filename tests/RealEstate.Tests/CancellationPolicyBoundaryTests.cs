using RealEstate.Core;
using Xunit;

namespace RealEstate.Tests;

public class CancellationPolicyBoundaryTests
{
    private sealed class FixedClock(DateTime utcNow) : IClock
    {
        public DateTime UtcNow { get; } = utcNow;
    }

    [Fact]
    public void Constructor_ThrowsArgumentNullException_WhenClockIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new CancellationPolicy(null!));
    }

    [Fact]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenMinimumNoticeIsNegative()
    {
        var clock = new FixedClock(new DateTime(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CancellationPolicy(clock, TimeSpan.FromMinutes(-1)));
    }

    [Fact]
    public void CanCancel_HandlesExactBoundaryAndOneSecondBelow_WithDefaultNotice()
    {
        var now = new DateTime(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc);
        var policy = new CancellationPolicy(new FixedClock(now));

        Assert.True(policy.CanCancel(now.AddHours(24)));
        Assert.False(policy.CanCancel(now.AddHours(24).AddSeconds(-1)));
    }

    [Fact]
    public void CanCancel_AllowsImmediateCancellation_WhenMinimumNoticeIsZero()
    {
        var now = new DateTime(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc);
        var policy = new CancellationPolicy(new FixedClock(now), TimeSpan.Zero);

        Assert.True(policy.CanCancel(now));
        Assert.False(policy.CanCancel(now.AddSeconds(-1)));
    }
}
