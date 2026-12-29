using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Api.Contracts;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;

namespace RealEstate.Tests;

public sealed class PropertyApiTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _dbPath;
    private readonly WebApplicationFactory<Program> _factory;

    public PropertyApiTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"realestate-property-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDirectory);
        _dbPath = Path.Combine(_tempDirectory, "test.db");

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
        });
    }

    [Fact]
    public async Task GetProperties_ReturnsAllSeededPropertiesOrderedById()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var response = await client.GetAsync("/api/properties");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var properties = await response.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(properties);
        Assert.Equal(6, properties.Count);
        Assert.Equal(properties.OrderBy(p => p.Id).Select(p => p.Id), properties.Select(p => p.Id));
        Assert.All(properties, p =>
        {
            Assert.False(string.IsNullOrWhiteSpace(p.Title));
            Assert.False(string.IsNullOrWhiteSpace(p.City));
            Assert.False(string.IsNullOrWhiteSpace(p.AgentName));
            Assert.True(p.Price > 0);
        });
    }

    [Fact]
    public async Task GetProperties_FilterByCity_IsCaseInsensitive()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var exactResponse = await client.GetAsync("/api/properties?city=Izmir");
        var lowerResponse = await client.GetAsync("/api/properties?city=izmir");
        var partialResponse = await client.GetAsync("/api/properties?city=IZM");

        Assert.Equal(HttpStatusCode.OK, exactResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lowerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, partialResponse.StatusCode);

        var exactItems = await exactResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        var lowerItems = await lowerResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        var partialItems = await partialResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();

        Assert.NotNull(exactItems);
        Assert.NotNull(lowerItems);
        Assert.NotNull(partialItems);

        Assert.Equal(2, exactItems.Count);
        Assert.Equal(2, lowerItems.Count);
        Assert.Equal(2, partialItems.Count);
        Assert.All(lowerItems, p => Assert.Equal("Izmir", p.City));
    }

    [Fact]
    public async Task GetProperties_FilterByMaxPrice_AndCombinedWithCity_ReturnsMatchingProperties()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var maxPriceResponse = await client.GetAsync("/api/properties?maxPrice=5000");
        Assert.Equal(HttpStatusCode.OK, maxPriceResponse.StatusCode);

        var affordableItems = await maxPriceResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(affordableItems);
        Assert.Equal(3, affordableItems.Count);
        Assert.All(affordableItems, p => Assert.True(p.Price <= 5000m));

        var combinedResponse = await client.GetAsync("/api/properties?city=izmir&maxPrice=2000");
        Assert.Equal(HttpStatusCode.OK, combinedResponse.StatusCode);

        var combinedItems = await combinedResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(combinedItems);
        Assert.Single(combinedItems);
        Assert.Equal("Izmir", combinedItems[0].City);
        Assert.True(combinedItems[0].Price <= 2000m);
    }

    [Fact]
    public async Task GetPropertyById_ReturnsOkForExisting_AndNotFoundForMissing()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var existingResponse = await client.GetAsync("/api/properties/1");
        Assert.Equal(HttpStatusCode.OK, existingResponse.StatusCode);

        var property = await existingResponse.Content.ReadFromJsonAsync<PropertyResponse>();
        Assert.NotNull(property);
        Assert.Equal(1, property.Id);
        Assert.Equal("Izmir", property.City);

        var missingResponse = await client.GetAsync("/api/properties/99999");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Fact]
    public async Task CreateProperty_WithValidPayload_ReturnsCreatedAndPersists()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var request = new CreatePropertyRequest
        {
            Title = "Bostanli Terrace 3BR Apartment",
            Description = "Sunlit apartment with spacious terrace near ferry pier.",
            City = "Izmir",
            Address = "55 Sample Terrace Blvd, Bostanli, Izmir",
            Price = 295000m,
            AgentId = 1,
            IsAvailable = true,
            ListingType = "Sale",
            Currency = "USD",
            Bedrooms = 3,
            AreaSqm = 142
        };

        var response = await client.PostAsJsonAsync("/api/properties", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<PropertyResponse>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(request.Title, created.Title);
        Assert.Equal(request.Description, created.Description);
        Assert.Equal(request.City, created.City);
        Assert.Equal(request.Address, created.Address);
        Assert.Equal(request.Price, created.Price);
        Assert.Equal(request.AgentId, created.AgentId);
        Assert.Equal("Alex Morgan (Synthetic)", created.AgentName);

        var getResponse = await client.GetAsync($"/api/properties/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task CreateProperty_WithInvalidPayload_ReturnsBadRequestWithValidationErrors()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var invalidRequest = new CreatePropertyRequest
        {
            Title = "   ",
            City = string.Empty,
            Price = 0m,
            AgentId = 9999
        };

        var response = await client.PostAsJsonAsync("/api/properties", invalidRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        var errors = document.RootElement.GetProperty("errors");

        Assert.True(errors.TryGetProperty("title", out _));
        Assert.True(errors.TryGetProperty("city", out _));
        Assert.True(errors.TryGetProperty("price", out _));
        Assert.True(errors.TryGetProperty("agentId", out _));
    }

    [Fact]
    public async Task UpdateProperty_UpdatesExisting_RejectsInvalid_AndReturnsNotFoundForMissing()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var updateRequest = new UpdatePropertyRequest
        {
            Title = "Updated Alsancak Waterfront Apartment",
            Description = "Recently renovated waterfront residence.",
            City = "Izmir",
            Address = "101 Sample Promenade Rd, Apt 4B, Izmir",
            Price = 2100m,
            AgentId = 2,
            IsAvailable = false,
            ListingType = "Rent",
            Currency = "USD",
            Bedrooms = 2,
            AreaSqm = 98
        };

        var updateResponse = await client.PutAsJsonAsync("/api/properties/1", updateRequest);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updated = await updateResponse.Content.ReadFromJsonAsync<PropertyResponse>();
        Assert.NotNull(updated);
        Assert.Equal(1, updated.Id);
        Assert.Equal(updateRequest.Title, updated.Title);
        Assert.Equal(updateRequest.Price, updated.Price);
        Assert.Equal(updateRequest.AgentId, updated.AgentId);
        Assert.Equal("Taylor Reed (Synthetic)", updated.AgentName);
        Assert.False(updated.IsAvailable);

        var invalidUpdate = new UpdatePropertyRequest
        {
            Title = string.Empty,
            City = "Izmir",
            Price = -50m,
            AgentId = 1
        };

        var badResponse = await client.PutAsJsonAsync("/api/properties/1", invalidUpdate);
        Assert.Equal(HttpStatusCode.BadRequest, badResponse.StatusCode);

        var notFoundResponse = await client.PutAsJsonAsync("/api/properties/99999", updateRequest);
        Assert.Equal(HttpStatusCode.NotFound, notFoundResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteProperty_DeletesExisting_AndSubsequentGetReturnsNotFound()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var deleteResponse = await client.DeleteAsync("/api/properties/1");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDelete = await client.GetAsync("/api/properties/1");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);

        var deleteMissingResponse = await client.DeleteAsync("/api/properties/1");
        Assert.Equal(HttpStatusCode.NotFound, deleteMissingResponse.StatusCode);
    }

    [Fact]
    public async Task DatabaseSchema_EnforcesUniqueUserEmail_AndPersistsAppointmentStatuses()
    {
        using var client = await TestSession.Login(_factory, "Agent");
        _ = await client.GetAsync("/health");

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        var viewings = await dbContext.Viewings
            .Include(v => v.CustomerUser)
            .Include(v => v.PropertyListing)
            .Include(v => v.Agent)
            .ToListAsync();

        Assert.Equal(3, viewings.Count);
        Assert.Contains(viewings, v => v.Status == AppointmentStatus.Confirmed);
        Assert.Contains(viewings, v => v.Status == AppointmentStatus.Pending);
        Assert.Contains(viewings, v => v.Status == AppointmentStatus.Completed);
        Assert.All(viewings, v =>
        {
            Assert.NotNull(v.CustomerUser);
            Assert.NotNull(v.PropertyListing);
            Assert.NotNull(v.Agent);
        });

        dbContext.Users.Add(new User
        {
            FullName = "Duplicate Email User",
            Email = "jordan.customer@example.test",
            PasswordHash = "SYNTHETIC_DUPLICATE_HASH",
            Role = "Customer",
            CreatedAtUtc = DateTime.UtcNow
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();

        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }
}
