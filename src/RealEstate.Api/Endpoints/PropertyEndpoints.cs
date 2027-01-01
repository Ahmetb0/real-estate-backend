using System.Security.Claims;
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
            => GetPropertiesAsync(city, minPrice, maxPrice, listingType, db, ct, availableOnly: true, ownerUserId: null));

        var group = app.MapGroup("/api/properties")
            .WithTags("Properties")
            .RequireAuthorization(RealEstateAuthorization.ManageProperties);

        group.MapGet("/", (
            string? city,
            decimal? minPrice,
            decimal? maxPrice,
            string? listingType,
            ClaimsPrincipal user,
            RealEstateDbContext db,
            CancellationToken ct) =>
        {
            if (user.IsInRole("Admin"))
            {
                return GetPropertiesAsync(city, minPrice, maxPrice, listingType, db, ct, availableOnly: false, ownerUserId: null);
            }

            if (!TryGetUserId(user, out var userId))
            {
                return Task.FromResult(Results.Unauthorized());
            }

            return GetPropertiesAsync(city, minPrice, maxPrice, listingType, db, ct, availableOnly: false, ownerUserId: userId);
        })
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
        bool availableOnly,
        int? ownerUserId)
    {
        var query = dbContext.Properties
            .AsNoTracking()
            .AsQueryable();

        if (availableOnly)
        {
            query = query.Where(p => p.IsAvailable);
        }

        if (ownerUserId.HasValue)
        {
            query = query.Where(p => p.Agent != null && p.Agent.UserId == ownerUserId.Value);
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
        ClaimsPrincipal user,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var isAdmin = user.IsInRole("Admin");
        if (!isAdmin && !TryGetUserId(user, out _))
        {
            return Results.Unauthorized();
        }

        var property = await dbContext.Properties
            .AsNoTracking()
            .Include(p => p.Agent)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            return Results.NotFound();
        }

        if (!isAdmin && !IsOwnedByCaller(property.Agent, user))
        {
            return Results.Forbid();
        }

        return Results.Ok(ToResponse(property, property.Agent?.FullName ?? string.Empty));
    }

    private static async Task<IResult> CreatePropertyAsync(
        CreatePropertyRequest request,
        ClaimsPrincipal user,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var isAdmin = user.IsInRole("Admin");
        if (!isAdmin && !TryGetUserId(user, out _))
        {
            return Results.Unauthorized();
        }

        var (errors, forbidden, agent, normalizedListingType, normalizedImageUrl) = await ValidatePropertyInputAsync(
            request.Title,
            request.Description,
            request.City,
            request.Address,
            request.ListingType,
            request.ImageUrl,
            request.Price,
            request.AgentId,
            existingAgentId: null,
            request.Bedrooms,
            request.AreaSqm,
            user,
            isAdmin,
            dbContext,
            cancellationToken);

        if (forbidden)
        {
            return Results.Forbid();
        }

        if (errors.Count > 0)
        {
            return ValidationBadRequest(errors);
        }

        var property = new PropertyListing
        {
            Title = request.Title.Trim(),
            Description = (request.Description ?? string.Empty).Trim(),
            City = request.City.Trim(),
            Address = request.Address.Trim(),
            ListingType = normalizedListingType,
            ImageUrl = normalizedImageUrl,
            Price = request.Price,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant(),
            Bedrooms = request.Bedrooms,
            AreaSqm = request.AreaSqm,
            IsAvailable = request.IsAvailable,
            AgentId = agent!.Id,
            CreatedAtUtc = DateTime.UtcNow
        };

        dbContext.Properties.Add(property);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = ToResponse(property, agent.FullName);
        return Results.Created($"/api/properties/{property.Id}", response);
    }

    private static async Task<IResult> UpdatePropertyAsync(
        int id,
        UpdatePropertyRequest request,
        ClaimsPrincipal user,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var isAdmin = user.IsInRole("Admin");
        if (!isAdmin && !TryGetUserId(user, out _))
        {
            return Results.Unauthorized();
        }

        var property = await dbContext.Properties
            .Include(p => p.Agent)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            return Results.NotFound();
        }

        if (!isAdmin && !IsOwnedByCaller(property.Agent, user))
        {
            return Results.Forbid();
        }

        var (errors, forbidden, agent, normalizedListingType, normalizedImageUrl) = await ValidatePropertyInputAsync(
            request.Title,
            request.Description,
            request.City,
            request.Address,
            request.ListingType,
            request.ImageUrl,
            request.Price,
            request.AgentId,
            existingAgentId: property.AgentId,
            request.Bedrooms,
            request.AreaSqm,
            user,
            isAdmin,
            dbContext,
            cancellationToken);

        if (forbidden)
        {
            return Results.Forbid();
        }

        if (errors.Count > 0)
        {
            return ValidationBadRequest(errors);
        }

        property.Title = request.Title.Trim();
        property.Description = (request.Description ?? string.Empty).Trim();
        property.City = request.City.Trim();
        property.Address = request.Address.Trim();
        property.ListingType = normalizedListingType;
        property.ImageUrl = normalizedImageUrl;
        property.Price = request.Price;
        property.Currency = string.IsNullOrWhiteSpace(request.Currency) ? property.Currency : request.Currency.Trim().ToUpperInvariant();
        property.Bedrooms = request.Bedrooms;
        property.AreaSqm = request.AreaSqm;
        property.IsAvailable = request.IsAvailable;
        property.AgentId = agent!.Id;

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = ToResponse(property, agent.FullName);
        return Results.Ok(response);
    }

    private static async Task<IResult> DeletePropertyAsync(
        int id,
        ClaimsPrincipal user,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var isAdmin = user.IsInRole("Admin");
        if (!isAdmin && !TryGetUserId(user, out _))
        {
            return Results.Unauthorized();
        }

        var property = await dbContext.Properties
            .Include(p => p.Agent)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            return Results.NotFound();
        }

        if (!isAdmin && !IsOwnedByCaller(property.Agent, user))
        {
            return Results.Forbid();
        }

        dbContext.Properties.Remove(property);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<(Dictionary<string, string[]> Errors, bool Forbidden, Agent? Agent, string NormalizedListingType, string? NormalizedImageUrl)> ValidatePropertyInputAsync(
        string? title,
        string? description,
        string? city,
        string? address,
        string? listingType,
        string? imageUrl,
        decimal price,
        int? requestedAgentId,
        int? existingAgentId,
        int bedrooms,
        int areaSqm,
        ClaimsPrincipal user,
        bool isAdmin,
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

        if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > 2000)
        {
            errors["description"] = ["Description must not exceed 2000 characters."];
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            errors["city"] = ["City is required."];
        }
        else if (city.Trim().Length > 100)
        {
            errors["city"] = ["City must not exceed 100 characters."];
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            errors["address"] = ["Address is required."];
        }
        else if (address.Trim().Length > 300)
        {
            errors["address"] = ["Address must not exceed 300 characters."];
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

        if (areaSqm <= 0)
        {
            errors["areaSqm"] = ["AreaSqm must be greater than zero."];
        }

        Agent? agent = null;
        if (requestedAgentId.HasValue)
        {
            if (requestedAgentId.Value <= 0)
            {
                errors["agentId"] = ["A valid AgentId is required."];
            }
            else
            {
                agent = await dbContext.Agents
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == requestedAgentId.Value, cancellationToken);

                if (agent is null)
                {
                    errors["agentId"] = [$"Agent with ID {requestedAgentId.Value} was not found."];
                }
                else if (!isAdmin && !IsOwnedByCaller(agent, user))
                {
                    return (errors, true, null, normalizedListingType, normalizedImageUrl);
                }
            }
        }
        else if (existingAgentId.HasValue)
        {
            agent = await dbContext.Agents
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == existingAgentId.Value, cancellationToken);

            if (agent is null)
            {
                errors["agentId"] = [$"Agent with ID {existingAgentId.Value} was not found."];
            }
        }
        else
        {
            agent = await ResolveDefaultAgentAsync(user, isAdmin, dbContext, cancellationToken);
            if (agent is null)
            {
                if (!isAdmin)
                {
                    return (errors, true, null, normalizedListingType, normalizedImageUrl);
                }

                errors["agentId"] = ["No active agent is available to assign to this property."];
            }
        }

        return (errors, false, agent, normalizedListingType, normalizedImageUrl);
    }

    private static async Task<Agent?> ResolveDefaultAgentAsync(
        ClaimsPrincipal user,
        bool isAdmin,
        RealEstateDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!isAdmin)
        {
            if (!TryGetUserId(user, out var userId))
            {
                return null;
            }

            return await dbContext.Agents
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.IsActive && a.UserId == userId, cancellationToken);
        }

        return await dbContext.Agents
            .AsNoTracking()
            .Where(a => a.IsActive)
            .OrderBy(a => a.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? await dbContext.Agents
                .AsNoTracking()
                .OrderBy(a => a.Id)
                .FirstOrDefaultAsync(cancellationToken);
    }

    private static bool TryGetUserId(ClaimsPrincipal user, out int userId) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out userId) && userId > 0;

    private static bool IsOwnedByCaller(Agent? agent, ClaimsPrincipal user) =>
        TryGetUserId(user, out var userId) &&
        agent is { UserId: int agentUserId } &&
        agentUserId == userId;

    private static IResult ValidationBadRequest(Dictionary<string, string[]> errors)
    {
        var summary = string.Join(" ", errors.Values.SelectMany(messages => messages));
        return Results.BadRequest(new
        {
            title = "One or more validation errors occurred.",
            status = StatusCodes.Status400BadRequest,
            error = summary,
            errors
        });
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
