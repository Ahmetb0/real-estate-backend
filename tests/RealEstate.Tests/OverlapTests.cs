using RealEstate.Core.Scheduling;

namespace RealEstate.Tests;

public class OverlapTests
{
    private readonly OverlapChecker _checker = new();

    private static DateTime Utc(int hour, int minute = 0) =>
        new(2026, 12, 28, hour, minute, 0, DateTimeKind.Utc);

    [Fact]
    public void AreOverlapping_ExactSameTimeSlot_ReturnsTrue()
    {
        var existing = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 1);
        var candidate = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 1);

        Assert.True(_checker.AreOverlapping(existing, candidate));
    }

    [Fact]
    public void AreOverlapping_PartialOverlap_CandidateStartsBeforeExistingEnds_ReturnsTrue()
    {
        var existing = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 1);
        var candidate = new ViewingSlot(Utc(10, 30), Utc(11, 30), PropertyId: 1);

        Assert.True(_checker.AreOverlapping(existing, candidate));
    }

    [Fact]
    public void AreOverlapping_ContainedInterval_ReturnsTrue()
    {
        var existing = new ViewingSlot(Utc(10, 0), Utc(12, 0), PropertyId: 1);
        var candidate = new ViewingSlot(Utc(10, 30), Utc(11, 30), PropertyId: 1);

        Assert.True(_checker.AreOverlapping(existing, candidate));
    }

    [Fact]
    public void AreOverlapping_EnclosingInterval_ReturnsTrue()
    {
        var existing = new ViewingSlot(Utc(10, 30), Utc(11, 30), PropertyId: 1);
        var candidate = new ViewingSlot(Utc(10, 0), Utc(12, 0), PropertyId: 1);

        Assert.True(_checker.AreOverlapping(existing, candidate));
    }

    [Fact]
    public void AreOverlapping_AdjacentSlots_ReturnsFalse()
    {
        var existing = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 1);
        var candidateAfter = new ViewingSlot(Utc(11, 0), Utc(12, 0), PropertyId: 1);
        var candidateBefore = new ViewingSlot(Utc(9, 0), Utc(10, 0), PropertyId: 1);

        Assert.False(_checker.AreOverlapping(existing, candidateAfter));
        Assert.False(_checker.AreOverlapping(existing, candidateBefore));
    }

    [Fact]
    public void AreOverlapping_CompletelySeparateSlots_ReturnsFalse()
    {
        var existing = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 1);
        var candidate = new ViewingSlot(Utc(14, 0), Utc(15, 0), PropertyId: 1);

        Assert.False(_checker.AreOverlapping(existing, candidate));
    }

    [Fact]
    public void AreOverlapping_DifferentPropertyIdAtSameTime_ReturnsFalse()
    {
        var existing = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 1);
        var candidate = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 2);

        Assert.False(_checker.AreOverlapping(existing, candidate));
    }

    [Fact]
    public void HasOverlap_WhenOneExistingSlotOverlaps_ReturnsTrue()
    {
        var existingSlots = new[]
        {
            new ViewingSlot(Utc(9, 0), Utc(10, 0), PropertyId: 1),
            new ViewingSlot(Utc(11, 0), Utc(12, 0), PropertyId: 1),
            new ViewingSlot(Utc(14, 0), Utc(15, 0), PropertyId: 1)
        };
        var candidate = new ViewingSlot(Utc(11, 30), Utc(12, 30), PropertyId: 1);

        Assert.True(_checker.HasOverlap(candidate, existingSlots));
    }

    [Fact]
    public void HasOverlap_WhenNoExistingSlotsOverlap_ReturnsFalse()
    {
        var existingSlots = new[]
        {
            new ViewingSlot(Utc(9, 0), Utc(10, 0), PropertyId: 1),
            new ViewingSlot(Utc(11, 0), Utc(12, 0), PropertyId: 1),
            new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 2)
        };
        var candidate = new ViewingSlot(Utc(10, 0), Utc(11, 0), PropertyId: 1);

        Assert.False(_checker.HasOverlap(candidate, existingSlots));
    }
}
