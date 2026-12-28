using RealEstate.Core.Scheduling;
using Xunit;

namespace RealEstate.Tests;

public class SlotReleaseTests
{
    [Theory]
    [InlineData("CANCELLED")]
    [InlineData("Cancelled")]
    [InlineData("cancelled")]
    public void CancelledAppointment_ReleasesSlot(string status)
    {
        Assert.True(SlotReleasePolicy.IsReleased(status));
    }

    [Theory]
    [InlineData("PENDING")]
    [InlineData("CONFIRMED")]
    [InlineData("PENDING_LATE_CANCEL")]
    [InlineData("UNKNOWN")]
    [InlineData("")]
    [InlineData(null)]
    public void WithoutConfirmedCancellation_SlotStaysReserved(string? status)
    {
        Assert.False(SlotReleasePolicy.IsReleased(status));
    }
}
