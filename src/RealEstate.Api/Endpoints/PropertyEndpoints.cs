using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Authorization;
using RealEstate.Api.Contracts;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;

namespace RealEstate.Api.Endpoints;

public static class PropertyEndpoints
{
    public static RouteGroupBuilder MapPropertyEndpoints(this WebApplication app)
    {
        app.MapGet("/api/listings", (
            string? city,
            decimal? minPrice,
            decimal? maxPrice,
            string? listingType,
            RealEstateDbContext db,
            CancellationToken ct)
            => GetPropertiesAsync(city, minPrice, maxPrice, listingType, db, ct, availableOnly: true));

        var group = app.MapGroup("/api/properties")
            .WithTags("Properties")
            .RequireAuthorization(RealEstateAuthorization.ManageProperties);

        group.MapGet("/", (
            string? city,
            decimal? minPrice,
            decimal? maxPrice,
            string? listingType,
            RealEstateDbContext db,
            CancellationToken ct)
            => GetPropertiesAsync(city, minPrice, maxPrice, listingType, db, ct, availableOnly: false))
            .WithName("GetProperties");

        group.MapGet("/{id:int}", GetPropertyByIdAsync)
            .WithName("GetPropertyById");

        group.MapPost("/", CreatePropertyAsync)
            .WithName("CreateProperty");

        group.MapPut("/{id:int}", UpdatePropertyAsync)
            .WithName("UpdateProperty");

        group.MapDelete("/{id:int}", DeletePropertyAsync)
            .WithName("DeleteProperty");

        return group;
    }

    private static async Task<IResult> GetPropertiesAsync(
        string? city,
        decimal? minPrice,
        decimal? maxPrice,
        string? listingType,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken,
        bool availableOnly)
    {
        var query = dbContext.Properties
            .AsNoTracking()
            .AsQueryable();

        if (availableOnly)
        {
            query = query.Where(p => p.IsAvailable);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var normalizedCity = city.Trim().ToLowerInvariant();
            query = query.Where(p => p.City.ToLower().Contains(normalizedCity));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(listingType))
        {
            var normalizedListingType = listingType.Trim().ToLowerInvariant();
            query = query.Where(p => p.ListingType.ToLower() == normalizedListingType);
        }

        var properties = await query
            .OrderBy(p => p.Id)
            .Select(p => new PropertyResponse(
                p.Id,
                p.Title,
                p.Description,
                p.City,
                p.Address,
                p.ListingType,
                p.ImageUrl,
                p.Price,
                p.Currency,
                p.Bedrooms,
                p.AreaSqm,
                p.IsAvailable,
                p.AgentId,
                p.Agent != null ? p.Agent.FullName : string.Empty,
                p.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Results.Ok(properties);
    }

    private static async Task<IResult> GetPropertyByIdAsync(
        int id,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var property = await dbContext.Properties
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PropertyResponse(
                p.Id,
                p.Title,
                p.Description,
                p.City,
                p.Address,
                p.ListingType,
                p.ImageUrl,
                p.Price,
                p.Currency,
                p.Bedrooms,
                p.AreaSqm,
                p.IsAvailable,
                p.AgentId,
                p.Agent != null ? p.Agent.FullName : string.Empty,
                p.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        return property is null ? Results.NotFound() : Results.Ok(property);
    }

    private static async Task<IResult> CreatePropertyAsync(
        CreatePropertyRequest request,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var (errors, agent, normalizedListingType, normalizedImageUrl) = await ValidatePropertyInputAsync(
            request.Title,
            request.City,
            request.ListingType,
            request.ImageUrl,
            request.Price,
            request.AgentId,
            request.Bedrooms,
            request.AreaSqm,
            dbContext,
            cancellationToken);

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var property = new PropertyListing
        {
            Title = request.Title.Trim(),
            Description = (request.Description ?? string.Empty).Trim(),
            City = request.City.Trim(),
            Address = (request.Address ?? string.Empty).Trim(),
            ListingType = normalizedListingType,
            ImageUrl = normalizedImageUrl,
            Price = request.Price,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant(),
            Bedrooms = request.Bedrooms,
            AreaSqm = request.AreaSqm,
            IsAvailable = request.IsAvailable,
            AgentId = request.AgentId,
            CreatedAtUtc = DateTime.UtcNow
        };

        dbContext.Properties.Add(property);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = ToResponse(property, agent!.FullName);
        return Results.Created($"/api/properties/{property.Id}", response);
    }

    private static async Task<IResult> UpdatePropertyAsync(
        int id,
        UpdatePropertyRequest request,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var property = await dbContext.Properties
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            return Results.NotFound();
        }

        var (errors, agent, normalizedListingType, normalizedImageUrl) = await ValidatePropertyInputAsync(
            request.Title,
            request.City,
            request.ListingType,
            request.ImageUrl,
            request.Price,
            request.AgentId,
            request.Bedrooms,
            request.AreaSqm,
            dbContext,
            cancellationToken);

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        property.Title = request.Title.Trim();
        property.Description = (request.Description ?? string.Empty).Trim();
        property.City = request.City.Trim();
        property.Address = (request.Address ?? string.Empty).Trim();
        property.ListingType = normalizedListingType;
        property.ImageUrl = normalizedImageUrl;
        property.Price = request.Price;
        property.Currency = string.IsNullOrWhiteSpace(request.Currency) ? property.Currency : request.Currency.Trim().ToUpperInvariant();
        property.Bedrooms = request.Bedrooms;
        property.AreaSqm = request.AreaSqm;
        property.IsAvailable = request.IsAvailable;
        property.AgentId = request.AgentId;

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = ToResponse(property, agent!.FullName);
        return Results.Ok(response);
    }

    private static async Task<IResult> DeletePropertyAsync(
        int id,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var property = await dbContext.Properties
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            return Results.NotFound();
        }

        dbContext.Properties.Remove(property);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<(Dictionary<string, string[]> Errors, Agent? Agent, string NormalizedListingType, string? NormalizedImageUrl)> ValidatePropertyInputAsync(
        string? title,
        string? city,
        string? listingType,
        string? imageUrl,
        decimal price,
        int agentId,
        int bedrooms,
        int areaSqm,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors["title"] = ["Title is required."];
        }
        else if (title.Trim().Length > 200)
        {
            errors["title"] = ["Title must not exceed 200 characters."];
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            errors["city"] = ["City is required."];
        }
        else if (city.Trim().Length > 100)
        {
            errors["city"] = ["City must not exceed 100 characters."];
        }

        var normalizedListingType = "Sale";
        if (!string.IsNullOrWhiteSpace(listingType))
        {
            var trimmedListingType = listingType.Trim();
            if (trimmedListingType.Equals("Sale", StringComparison.OrdinalIgnoreCase))
            {
                normalizedListingType = "Sale";
            }
            else if (trimmedListingType.Equals("Rent", StringComparison.OrdinalIgnoreCase))
            {
                normalizedListingType = "Rent";
            }
            else
            {
                errors["listingType"] = ["ListingType must be either 'Sale' or 'Rent'."];
            }
        }

        string? normalizedImageUrl = null;
        if (!string.IsNullOrWhiteSpace(imageUrl))
        {
            var trimmedImageUrl = imageUrl.Trim();
            if (trimmedImageUrl.Length > 500)
            {
                errors["imageUrl"] = ["ImageUrl must not exceed 500 characters."];
            }
            else if (!Uri.TryCreate(trimmedImageUrl, UriKind.Absolute, out var uri) ||
                     (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                errors["imageUrl"] = ["ImageUrl must be a valid absolute http or https URL."];
            }
            else
            {
                normalizedImageUrl = trimmedImageUrl;
            }
        }

        if (price <= 0)
        {
            errors["price"] = ["Price must be greater than zero."];
        }

        if (bedrooms < 0)
        {
            errors["bedrooms"] = ["Bedrooms cannot be negative."];
        }

        if (areaSqm < 0)
        {
            errors["areaSqm"] = ["AreaSqm cannot be negative."];
        }

        Agent? agent = null;
        if (agentId <= 0)
        {
            errors["agentId"] = ["A valid AgentId is required."];
        }
        else
        {
            agent = await dbContext.Agents
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == agentId, cancellationToken);

            if (agent is null)
            {
                errors["agentId"] = [$"Agent with ID {agentId} was not found."];
            }
        }

        return (errors, agent, normalizedListingType, normalizedImageUrl);
    }

    private static PropertyResponse ToResponse(PropertyListing property, string agentName) =>
        new(
            property.Id,
            property.Title,
            property.Description,
            property.City,
            property.Address,
            property.ListingType,
            property.ImageUrl,
            property.Price,
            property.Currency,
            property.Bedrooms,
            property.AreaSqm,
            property.IsAvailable,
            property.AgentId,
            agentName,
            property.CreatedAtUtc);
}
