namespace RealEstate.Core.Authorization;

public enum CancellationRequesterRole
{
    Client,
    Agent,
    Admin,
    Other
}

public static class CancellationAuthority
{
    public static bool CanCancel(
        int requesterUserId,
        CancellationRequesterRole requesterRole,
        int bookingClientUserId,
        int assignedAgentUserId)
    {
        return requesterRole switch
        {
            CancellationRequesterRole.Client => requesterUserId == bookingClientUserId,
            CancellationRequesterRole.Agent => requesterUserId == assignedAgentUserId,
            CancellationRequesterRole.Admin => true,
            _ => false
        };
    }
}
