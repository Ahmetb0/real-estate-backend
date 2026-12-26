namespace RealEstate.Core.Scheduling;

public sealed record ViewingSlot(
    DateTime StartUtc,
    DateTime EndUtc,
    int PropertyId = 0);

public class OverlapChecker
{
    public bool AreOverlapping(ViewingSlot existing, ViewingSlot candidate)
    {
        if (existing.PropertyId != candidate.PropertyId)
        {
            return false;
        }

        return existing.StartUtc < candidate.EndUtc && candidate.StartUtc < existing.EndUtc;
    }

    public bool HasOverlap(ViewingSlot candidate, IEnumerable<ViewingSlot> existingSlots)
    {
        return existingSlots.Any(existing => AreOverlapping(existing, candidate));
    }
}
