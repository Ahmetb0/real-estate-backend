namespace RealEstate.Api.Persistence.Entities;

public class ViewingAppointment
{
    public int Id { get; set; }
    public int PropertyListingId { get; set; }
    public PropertyListing? PropertyListing { get; set; }

    public int AgentId { get; set; }
    public Agent? Agent { get; set; }

    public string VisitorName { get; set; } = string.Empty;
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public string Status { get; set; } = "CONFIRMED";
}
