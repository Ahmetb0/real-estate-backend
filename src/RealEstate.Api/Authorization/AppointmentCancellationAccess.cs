using System.Globalization;
using System.Security.Claims;
using RealEstate.Core.Authorization;

namespace RealEstate.Api.Authorization;

public sealed class AppointmentCancellationAccess(AppointmentCancellationPolicy policy)
{
    public CancellationDecision Evaluate(
        ClaimsPrincipal user, int bookingClientUserId, int assignedAgentUserId, DateTimeOffset startTime)
    {
        var identity = user.Identities.FirstOrDefault(candidate => candidate.IsAuthenticated);
        if (identity is null)
        {
            return CancellationDecision.Unauthenticated;
        }

        if (!int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                NumberStyles.None, CultureInfo.InvariantCulture, out var userId) || userId <= 0)
        {
            return CancellationDecision.Forbidden;
        }

        if (identity.HasClaim(identity.RoleClaimType, "Admin"))
        {
            return policy.Decide(userId, CancellationRequesterRole.Admin,
                bookingClientUserId, assignedAgentUserId, startTime);
        }

        if ((identity.HasClaim(identity.RoleClaimType, "Client") ||
             identity.HasClaim(identity.RoleClaimType, "Customer")) && userId == bookingClientUserId)
        {
            return policy.Decide(userId, CancellationRequesterRole.Client,
                bookingClientUserId, assignedAgentUserId, startTime);
        }

        return policy.Decide(userId,
            identity.HasClaim(identity.RoleClaimType, "Agent")
                ? CancellationRequesterRole.Agent : CancellationRequesterRole.Other,
            bookingClientUserId, assignedAgentUserId, startTime);
    }
}
