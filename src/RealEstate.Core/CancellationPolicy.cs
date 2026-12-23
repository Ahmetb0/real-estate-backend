namespace RealEstate.Core;

public class CancellationPolicy
{
    private readonly IClock _clock;

    public CancellationPolicy(IClock clock)
    {
        _clock = clock;
    }

    public bool CanCancel(DateTime viewingStartUtc)
    {
        var remaining = viewingStartUtc - _clock.UtcNow;
        return remaining >= TimeSpan.FromHours(24);
    }
}