using System;
using System.Collections.Generic;

namespace RealEstate.Core.Services;

public record AppointmentSlot(
    int PropertyId,
    DateTime StartTime,
    DateTime EndTime,
    string Status = "CONFIRMED");

public static class AppointmentScheduler
{
    private static readonly HashSet<string> ActiveStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDING",
        "CONFIRMED",
        "PENDING_LATE_CANCEL"
    };

    /// <summary>
    /// Checks whether a requested appointment interval conflicts with active slots
    /// on the same property. Strict inequality allows back-to-back (adjacent) slots
    /// such as 10:00-11:00 and 11:00-12:00.
    /// </summary>
    public static bool HasTimeConflict(
        IEnumerable<AppointmentSlot> existingSlots,
        int propertyId,
        DateTime newStart,
        DateTime newEnd)
    {
        if (newEnd <= newStart)
        {
            throw new ArgumentException("EndTime must be strictly after StartTime.");
        }

        foreach (var slot in existingSlots)
        {
            if (slot.PropertyId != propertyId)
            {
                continue;
            }

            if (!ActiveStatuses.Contains(slot.Status))
            {
                continue;
            }

            if (newStart < slot.EndTime && newEnd > slot.StartTime)
            {
                return true;
            }
        }

        return false;
    }
}
