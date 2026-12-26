namespace RealEstate.Core.Scheduling;

public sealed record ViewingSlot(
    DateTime StartUtc,
    DateTime EndUtc,
    int PropertyId = 0);

public class OverlapChecker
{
    public bool AreOverlapping(ViewingSlot existing, ViewingSlot candidate)
    {
        // RED-phase stub: overlap detection not implemented yet.
        return false;
    }

    public bool HasOverlap(ViewingSlot candidate, IEnumerable<ViewingSlot> existingSlots)
    {
        // RED-phase stub: overlap detection not implemented yet.
        return false;
    }
}
