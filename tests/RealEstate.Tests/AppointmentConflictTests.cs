using System;
using System.Collections.Generic;
using RealEstate.Core.Services;
using Xunit;

namespace RealEstate.Tests;

public class AppointmentConflictTests
{
    [Fact]
    public void HasTimeConflict_AdjacentSlotImmediatelyAfter_ReturnsFalse()
    {
        // Existing: 10:00 - 11:00, Requested: 11:00 - 12:00 (Adjacent -> Allowed)
        var existing = new List<AppointmentSlot>
        {
            new(1, new DateTime(2026, 12, 15, 10, 0, 0), new DateTime(2026, 12, 15, 11, 0, 0), "CONFIRMED")
        };

        var result = AppointmentScheduler.HasTimeConflict(
            existing,
            propertyId: 1,
            newStart: new DateTime(2026, 12, 15, 11, 0, 0),
            newEnd: new DateTime(2026, 12, 15, 12, 0, 0));

        Assert.False(result);
    }

    [Fact]
    public void HasTimeConflict_AdjacentSlotImmediatelyBefore_ReturnsFalse()
    {
        // Existing: 10:00 - 11:00, Requested: 09:00 - 10:00 (Adjacent -> Allowed)
        var existing = new List<AppointmentSlot>
        {
            new(1, new DateTime(2026, 12, 15, 10, 0, 0), new DateTime(2026, 12, 15, 11, 0, 0), "CONFIRMED")
        };

        var result = AppointmentScheduler.HasTimeConflict(
            existing,
            propertyId: 1,
            newStart: new DateTime(2026, 12, 15, 9, 0, 0),
            newEnd: new DateTime(2026, 12, 15, 10, 0, 0));

        Assert.False(result);
    }

    [Fact]
    public void HasTimeConflict_OverlappingSlot_ReturnsTrue()
    {
        // Existing: 10:00 - 11:00, Requested: 10:30 - 11:30 (Overlap -> Rejected)
        var existing = new List<AppointmentSlot>
        {
            new(1, new DateTime(2026, 12, 15, 10, 0, 0), new DateTime(2026, 12, 15, 11, 0, 0), "CONFIRMED")
        };

        var result = AppointmentScheduler.HasTimeConflict(
            existing,
            propertyId: 1,
            newStart: new DateTime(2026, 12, 15, 10, 30, 0),
            newEnd: new DateTime(2026, 12, 15, 11, 30, 0));

        Assert.True(result);
    }

    [Fact]
    public void HasTimeConflict_CancelledExistingSlot_ReturnsFalse()
    {
        // Cancelled slot frees up the time window
        var existing = new List<AppointmentSlot>
        {
            new(1, new DateTime(2026, 12, 15, 10, 0, 0), new DateTime(2026, 12, 15, 11, 0, 0), "CANCELLED")
        };

        var result = AppointmentScheduler.HasTimeConflict(
            existing,
            propertyId: 1,
            newStart: new DateTime(2026, 12, 15, 10, 0, 0),
            newEnd: new DateTime(2026, 12, 15, 11, 0, 0));

        Assert.False(result);
    }

    [Fact]
    public void HasTimeConflict_EndBeforeOrEqualStart_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            AppointmentScheduler.HasTimeConflict(
                Array.Empty<AppointmentSlot>(),
                propertyId: 1,
                newStart: new DateTime(2026, 12, 15, 11, 0, 0),
                newEnd: new DateTime(2026, 12, 15, 11, 0, 0)));
    }
}
