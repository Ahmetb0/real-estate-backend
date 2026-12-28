namespace RealEstate.Core.Scheduling;

public static class SlotReleasePolicy
{
    public static bool IsReleased(string? status) =>
        string.Equals(status, "CANCELLED", StringComparison.OrdinalIgnoreCase);
}
