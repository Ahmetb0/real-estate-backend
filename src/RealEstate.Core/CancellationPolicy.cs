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
        // Not implemented yet — intentionally returns true to trigger RED phase
        return true;
    }
}