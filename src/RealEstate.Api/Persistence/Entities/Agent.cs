namespace RealEstate.Api.Persistence.Entities;

public class Agent
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string LicenseCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<PropertyListing> Properties { get; set; } = new List<PropertyListing>();
    public ICollection<ViewingAppointment> Viewings { get; set; } = new List<ViewingAppointment>();
}
