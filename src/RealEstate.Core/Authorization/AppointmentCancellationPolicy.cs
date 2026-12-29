namespace RealEstate.Core.Authorization;

public enum CancellationDecision
{
    Forbidden,
    Unauthenticated,
    AlreadyStarted,
    PendingLateCancel,
    Cancelled
}

public sealed class AppointmentCancellationPolicy
{
    public static readonly TimeSpan DefaultLateCancellationThreshold = TimeSpan.FromHours(2);

    private readonly TimeProvider _clock;
    private readonly TimeSpan _lateCancellationThreshold;

    public AppointmentCancellationPolicy(TimeProvider clock, TimeSpan? lateCancellationThreshold = null)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _clock = clock;
        _lateCancellationThreshold = lateCancellationThreshold ?? DefaultLateCancellationThreshold;
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(_lateCancellationThreshold, TimeSpan.Zero);
    }

    public CancellationDecision Decide(
        int requesterUserId,
        CancellationRequesterRole requesterRole,
        int bookingClientUserId,
        int assignedAgentUserId,
        DateTimeOffset startTime)
    {
        if (requesterUserId <= 0 || !CancellationAuthority.CanCancel(
                requesterUserId, requesterRole, bookingClientUserId, assignedAgentUserId))
        {
            return CancellationDecision.Forbidden;
        }

        var remaining = startTime - _clock.GetUtcNow();
        if (remaining <= TimeSpan.Zero)
        {
            return CancellationDecision.AlreadyStarted;
        }

        return remaining < _lateCancellationThreshold
            ? CancellationDecision.PendingLateCancel
            : CancellationDecision.Cancelled;
    }
}
