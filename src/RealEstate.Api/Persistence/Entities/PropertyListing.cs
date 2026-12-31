namespace RealEstate.Api.Persistence.Entities;

public class PropertyListing
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ListingType { get; set; } = "Sale";
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";
    public int Bedrooms { get; set; }
    public int AreaSqm { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public int AgentId { get; set; }
    public Agent? Agent { get; set; }

    public ICollection<ViewingAppointment> Viewings { get; set; } = new List<ViewingAppointment>();
}
