using RealEstate.Core;
using Xunit;

namespace RealEstate.Tests;

public class CancellationDeadlineTests
{
    private sealed class FakeClock : IClock
    {
        public DateTime UtcNow { get; set; }
    }

    [Fact]
    public void CanCancel_WhenMoreThan24HoursBeforeViewing_ReturnsTrue()
    {
        var clock = new FakeClock { UtcNow = new DateTime(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc) };
        var policy = new CancellationPolicy(clock);
        var viewingStart = new DateTime(2026, 12, 25, 11, 0, 0, DateTimeKind.Utc); // 25h remaining

        Assert.True(policy.CanCancel(viewingStart));
    }

    [Fact]
    public void CanCancel_WhenExactly24HoursBeforeViewing_ReturnsTrue()
    {
        var clock = new FakeClock { UtcNow = new DateTime(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc) };
        var policy = new CancellationPolicy(clock);
        var viewingStart = new DateTime(2026, 12, 25, 10, 0, 0, DateTimeKind.Utc); // Exact boundary

        Assert.True(policy.CanCancel(viewingStart));
    }

    [Fact]
    public void CanCancel_WhenLessThan24HoursBeforeViewing_ReturnsFalse()
    {
        var clock = new FakeClock { UtcNow = new DateTime(2026, 12, 24, 10, 1, 0, DateTimeKind.Utc) };
        var policy = new CancellationPolicy(clock);
        var viewingStart = new DateTime(2026, 12, 25, 10, 0, 0, DateTimeKind.Utc); // 23h 59m remaining

        Assert.False(policy.CanCancel(viewingStart));
    }

    [Fact]
    public void CanCancel_WhenViewingAlreadyStarted_ReturnsFalse()
    {
        var clock = new FakeClock { UtcNow = new DateTime(2026, 12, 25, 10, 5, 0, DateTimeKind.Utc) };
        var policy = new CancellationPolicy(clock);
        var viewingStart = new DateTime(2026, 12, 25, 10, 0, 0, DateTimeKind.Utc); // Past

        Assert.False(policy.CanCancel(viewingStart));
    }
}