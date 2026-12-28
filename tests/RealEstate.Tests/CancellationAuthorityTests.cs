using RealEstate.Core.Authorization;

namespace RealEstate.Tests;

public class CancellationAuthorityTests
{
    private const int BookingClientId = 101;
    private const int AssignedAgentId = 202;

    [Fact]
    public void CanCancel_WhenRequesterIsBookingClient_ReturnsTrue()
    {
        var result = CancellationAuthority.CanCancel(
            BookingClientId,
            CancellationRequesterRole.Client,
            BookingClientId,
            AssignedAgentId);

        Assert.True(result);
    }

    [Fact]
    public void CanCancel_WhenRequesterIsAssignedAgent_ReturnsTrue()
    {
        var result = CancellationAuthority.CanCancel(
            AssignedAgentId,
            CancellationRequesterRole.Agent,
            BookingClientId,
            AssignedAgentId);

        Assert.True(result);
    }

    [Fact]
    public void CanCancel_WhenRequesterIsAnotherClient_ReturnsFalse()
    {
        var result = CancellationAuthority.CanCancel(
            requesterUserId: 303,
            CancellationRequesterRole.Client,
            BookingClientId,
            AssignedAgentId);

        Assert.False(result);
    }

    [Fact]
    public void CanCancel_WhenRequesterIsAnotherAgent_ReturnsFalse()
    {
        var result = CancellationAuthority.CanCancel(
            requesterUserId: 404,
            CancellationRequesterRole.Agent,
            BookingClientId,
            AssignedAgentId);

        Assert.False(result);
    }

    [Fact]
    public void CanCancel_WhenRequesterHasAnotherRole_ReturnsFalse()
    {
        var result = CancellationAuthority.CanCancel(
            requesterUserId: BookingClientId,
            CancellationRequesterRole.Other,
            BookingClientId,
            AssignedAgentId);

        Assert.False(result);
    }
}
