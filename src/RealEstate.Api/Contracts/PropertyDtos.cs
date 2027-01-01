namespace RealEstate.Api.Contracts;

public sealed record PropertyResponse(
    int Id,
    string Title,
    string Description,
    string City,
    string Address,
    string ListingType,
    string? ImageUrl,
    decimal Price,
    string Currency,
    int Bedrooms,
    int AreaSqm,
    bool IsAvailable,
    int AgentId,
    string AgentName,
    DateTime CreatedAtUtc);

public sealed class CreatePropertyRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int? AgentId { get; init; }
    public bool IsAvailable { get; init; } = true;
    public string? ListingType { get; init; } = "Sale";
    public string? ImageUrl { get; init; }
    public string? Currency { get; init; } = "USD";
    public int Bedrooms { get; init; }
    public int AreaSqm { get; init; }
}

public sealed class UpdatePropertyRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int? AgentId { get; init; }
    public bool IsAvailable { get; init; } = true;
    public string? ListingType { get; init; } = "Sale";
    public string? ImageUrl { get; init; }
    public string? Currency { get; init; } = "USD";
    public int Bedrooms { get; init; }
    public int AreaSqm { get; init; }
}
