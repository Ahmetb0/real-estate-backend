using RealEstate.Core.Authorization;

namespace RealEstate.Tests;

public class LateCancelTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(119, CancellationDecision.PendingLateCancel)]
    [InlineData(120, CancellationDecision.Cancelled)]
    [InlineData(121, CancellationDecision.Cancelled)]
    [InlineData(0, CancellationDecision.AlreadyStarted)]
    [InlineData(-1, CancellationDecision.AlreadyStarted)]
    public void Decide_ForBookingClient_RespectsTimeBoundary(int minutesRemaining, CancellationDecision expected)
    {
        var policy = new AppointmentCancellationPolicy(new FixedTimeProvider());

        Assert.Equal(expected, policy.Decide(11, CancellationRequesterRole.Client, 11, 22, Now.AddMinutes(minutesRemaining)));
    }

    [Theory]
    [InlineData(22, CancellationRequesterRole.Agent, CancellationDecision.PendingLateCancel)]
    [InlineData(11, CancellationRequesterRole.Agent, CancellationDecision.Forbidden)]
    [InlineData(22, CancellationRequesterRole.Client, CancellationDecision.Forbidden)]
    [InlineData(33, CancellationRequesterRole.Client, CancellationDecision.Forbidden)]
    [InlineData(11, CancellationRequesterRole.Other, CancellationDecision.Forbidden)]
    public void Decide_ChecksRoleAndOwnershipBeforeLateCancellation(int requesterId, CancellationRequesterRole role, CancellationDecision expected)
    {
        var policy = new AppointmentCancellationPolicy(new FixedTimeProvider());

        Assert.Equal(expected, policy.Decide(requesterId, role, 11, 22, Now.AddMinutes(30)));
    }

    [Fact]
    public void Decide_UsesConfiguredThreshold()
    {
        var policy = new AppointmentCancellationPolicy(new FixedTimeProvider(), TimeSpan.FromMinutes(30));

        Assert.Equal(CancellationDecision.PendingLateCancel, policy.Decide(11, CancellationRequesterRole.Client, 11, 22, Now.AddMinutes(29)));
        Assert.Equal(CancellationDecision.Cancelled, policy.Decide(11, CancellationRequesterRole.Client, 11, 22, Now.AddMinutes(30)));
    }

    [Fact]
    public void Decide_RejectsAnUnsetRequesterIdEvenWhenItMatches()
    {
        var policy = new AppointmentCancellationPolicy(new FixedTimeProvider());

        Assert.Equal(CancellationDecision.Forbidden,
            policy.Decide(0, CancellationRequesterRole.Client, 0, 22, Now.AddMinutes(30)));
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
