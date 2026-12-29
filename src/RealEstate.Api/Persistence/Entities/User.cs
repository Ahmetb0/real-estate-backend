namespace RealEstate.Api.Persistence.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<ViewingAppointment> Viewings { get; set; } = new List<ViewingAppointment>();
}
