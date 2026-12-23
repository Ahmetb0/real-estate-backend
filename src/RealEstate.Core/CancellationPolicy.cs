namespace RealEstate.Core;

public class CancellationPolicy
{
    public static readonly TimeSpan DefaultMinimumNotice = TimeSpan.FromHours(24);

    private readonly IClock _clock;
    private readonly TimeSpan _minimumNotice;

    public CancellationPolicy(IClock clock, TimeSpan? minimumNotice = null)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _minimumNotice = minimumNotice ?? DefaultMinimumNotice;

        if (_minimumNotice < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumNotice), "Minimum notice cannot be negative.");
        }
    }

    public bool CanCancel(DateTime viewingStartUtc)
    {
        var timeUntilViewing = viewingStartUtc - _clock.UtcNow;
        return timeUntilViewing >= _minimumNotice;
    }
}