namespace RealEstate.Core.Scheduling;

public sealed record ViewingSlot(
    DateTime StartUtc,
    DateTime EndUtc,
    int PropertyId = 0);

public interface IOverlapChecker
{
    bool AreOverlapping(ViewingSlot existing, ViewingSlot candidate);
    bool HasOverlap(ViewingSlot candidate, IEnumerable<ViewingSlot> existingSlots);
}

public sealed class OverlapChecker : IOverlapChecker
{
    /// <summary>
    /// Returns true when two viewing slots target the same property and their time intervals overlap.
    /// Uses strict inequality so adjacent (back-to-back) slots such as 10:00-11:00 and 11:00-12:00 do not overlap.
    /// </summary>
    public bool AreOverlapping(ViewingSlot existing, ViewingSlot candidate)
    {
        ArgumentNullException.ThrowIfNull(existing);
        ArgumentNullException.ThrowIfNull(candidate);

        ValidateSlot(existing, nameof(existing));
        ValidateSlot(candidate, nameof(candidate));

        if (existing.PropertyId != candidate.PropertyId)
        {
            return false;
        }

        return existing.StartUtc < candidate.EndUtc && candidate.StartUtc < existing.EndUtc;
    }

    /// <summary>
    /// Returns true if the candidate slot overlaps with any slot in <paramref name="existingSlots"/>.
    /// </summary>
    public bool HasOverlap(ViewingSlot candidate, IEnumerable<ViewingSlot> existingSlots)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(existingSlots);

        ValidateSlot(candidate, nameof(candidate));

        foreach (var existing in existingSlots)
        {
            if (AreOverlapping(existing, candidate))
            {
                return true;
            }
        }

        return false;
    }

    private static void ValidateSlot(ViewingSlot slot, string paramName)
    {
        if (slot.EndUtc <= slot.StartUtc)
        {
            throw new ArgumentException("EndUtc must be strictly after StartUtc.", paramName);
        }
    }
}
