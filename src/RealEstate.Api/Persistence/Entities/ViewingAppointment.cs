namespace RealEstate.Api.Persistence.Entities;

public class ViewingAppointment
{
    public int Id { get; set; }
    public int PropertyListingId { get; set; }
    public PropertyListing? PropertyListing { get; set; }

    public int AgentId { get; set; }
    public Agent? Agent { get; set; }

    public int CustomerUserId { get; set; }
    public User? CustomerUser { get; set; }

    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public AppointmentStatus? StatusBeforeLateCancel { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
