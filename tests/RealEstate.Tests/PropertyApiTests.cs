using System.Net;
using System.Net.Http.Headers;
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

    [Fact]
    public async Task GetProperties_SeededProperties_ReturnNonEmptyListingTypeAndImageUrl()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var response = await client.GetAsync("/api/properties");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var properties = await response.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(properties);
        Assert.Equal(6, properties.Count);
        Assert.All(properties, p =>
        {
            Assert.False(string.IsNullOrWhiteSpace(p.ListingType));
            Assert.True(p.ListingType is "Sale" or "Rent");
            Assert.False(string.IsNullOrWhiteSpace(p.ImageUrl));
            Assert.True(Uri.TryCreate(p.ImageUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps);
        });
    }

    [Fact]
    public async Task GetProperties_FilterByMinPrice_AndPriceRange_ReturnsMatchingProperties()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var minPriceResponse = await client.GetAsync("/api/properties?minPrice=200000");
        Assert.Equal(HttpStatusCode.OK, minPriceResponse.StatusCode);

        var highEndItems = await minPriceResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(highEndItems);
        Assert.Equal(3, highEndItems.Count);
        Assert.All(highEndItems, p => Assert.True(p.Price >= 200000m));

        var rangeResponse = await client.GetAsync("/api/properties?minPrice=1400&maxPrice=2000");
        Assert.Equal(HttpStatusCode.OK, rangeResponse.StatusCode);

        var rangeItems = await rangeResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(rangeItems);
        Assert.Equal(2, rangeItems.Count);
        Assert.All(rangeItems, p => Assert.InRange(p.Price, 1400m, 2000m));
    }

    [Fact]
    public async Task GetProperties_FilterByListingType_IsCaseInsensitive()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var rentResponse = await client.GetAsync("/api/properties?listingType=Rent");
        var rentLowerResponse = await client.GetAsync("/api/properties?listingType=rent");
        var saleResponse = await client.GetAsync("/api/properties?listingType=SALE");

        Assert.Equal(HttpStatusCode.OK, rentResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rentLowerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saleResponse.StatusCode);

        var rentItems = await rentResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        var rentLowerItems = await rentLowerResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        var saleItems = await saleResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();

        Assert.NotNull(rentItems);
        Assert.NotNull(rentLowerItems);
        Assert.NotNull(saleItems);

        Assert.Equal(3, rentItems.Count);
        Assert.Equal(3, rentLowerItems.Count);
        Assert.Equal(3, saleItems.Count);
        Assert.All(rentLowerItems, p => Assert.Equal("Rent", p.ListingType));
        Assert.All(saleItems, p => Assert.Equal("Sale", p.ListingType));
    }

    [Fact]
    public async Task GetProperties_CombinedFilters_CityMinPriceMaxPriceAndListingType_ReturnsMatchingProperties()
    {
        using var agentClient = await TestSession.Login(_factory, "Agent");

        var response = await agentClient.GetAsync("/api/properties?city=izmir&minPrice=1000&maxPrice=2000&listingType=rent");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var items = await response.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(items);
        Assert.Single(items);
        Assert.Equal("Izmir", items[0].City);
        Assert.Equal("Rent", items[0].ListingType);
        Assert.InRange(items[0].Price, 1000m, 2000m);

        using var publicClient = _factory.CreateClient();
        var publicResponse = await publicClient.GetAsync("/api/listings?city=istanbul&minPrice=400000&maxPrice=600000&listingType=sale");
        Assert.Equal(HttpStatusCode.OK, publicResponse.StatusCode);

        var publicItems = await publicResponse.Content.ReadFromJsonAsync<List<PropertyResponse>>();
        Assert.NotNull(publicItems);
        Assert.Single(publicItems);
        Assert.Equal("Istanbul", publicItems[0].City);
        Assert.Equal("Sale", publicItems[0].ListingType);
        Assert.InRange(publicItems[0].Price, 400000m, 600000m);
    }

    [Fact]
    public async Task CreateProperty_PersistsCustomListingTypeAndImageUrl_AndDefaultsOmittedListingTypeToSale()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var rentRequest = new CreatePropertyRequest
        {
            Title = "Bornova Campus 1BR Flat",
            Description = "Furnished rental flat close to metro line.",
            City = "Izmir",
            Address = "14 Demo University Ave, Bornova, Izmir",
            Price = 1350m,
            AgentId = 1,
            ListingType = "rent",
            ImageUrl = "https://picsum.photos/seed/prop-custom-1/800/500",
            Bedrooms = 1,
            AreaSqm = 55
        };

        var createRentResponse = await client.PostAsJsonAsync("/api/properties", rentRequest);
        Assert.Equal(HttpStatusCode.Created, createRentResponse.StatusCode);

        var createdRent = await createRentResponse.Content.ReadFromJsonAsync<PropertyResponse>();
        Assert.NotNull(createdRent);
        Assert.Equal("Rent", createdRent.ListingType);
        Assert.Equal(rentRequest.ImageUrl, createdRent.ImageUrl);

        var fetchedRent = await client.GetFromJsonAsync<PropertyResponse>($"/api/properties/{createdRent.Id}");
        Assert.NotNull(fetchedRent);
        Assert.Equal("Rent", fetchedRent.ListingType);
        Assert.Equal(rentRequest.ImageUrl, fetchedRent.ImageUrl);

        var defaultListingRequest = new
        {
            title = "Guzelbahce Detached Villa",
            city = "Izmir",
            address = "10 Sample Coast St, Guzelbahce, Izmir",
            price = 480000m,
            areaSqm = 180,
            agentId = 1
        };

        var createDefaultResponse = await client.PostAsJsonAsync("/api/properties", defaultListingRequest);
        Assert.Equal(HttpStatusCode.Created, createDefaultResponse.StatusCode);

        var createdDefault = await createDefaultResponse.Content.ReadFromJsonAsync<PropertyResponse>();
        Assert.NotNull(createdDefault);
        Assert.Equal("Sale", createdDefault.ListingType);
        Assert.Null(createdDefault.ImageUrl);
    }

    [Fact]
    public async Task CreateAndUpdateProperty_WithInvalidListingTypeOrMalformedImageUrl_ReturnsBadRequest()
    {
        using var client = await TestSession.Login(_factory, "Agent");

        var invalidCreate = new CreatePropertyRequest
        {
            Title = "Invalid Listing Sample",
            City = "Izmir",
            Price = 150000m,
            AgentId = 1,
            ListingType = "Invalid",
            ImageUrl = "not-a-valid-url"
        };

        var createResponse = await client.PostAsJsonAsync("/api/properties", invalidCreate);
        Assert.Equal(HttpStatusCode.BadRequest, createResponse.StatusCode);

        var createBody = await createResponse.Content.ReadAsStringAsync();
        using var createDoc = JsonDocument.Parse(createBody);
        var createErrors = createDoc.RootElement.GetProperty("errors");
        Assert.True(createErrors.TryGetProperty("listingType", out _));
        Assert.True(createErrors.TryGetProperty("imageUrl", out _));

        var invalidUpdate = new UpdatePropertyRequest
        {
            Title = "Updated Listing Sample",
            City = "Izmir",
            Price = 2000m,
            AgentId = 1,
            ListingType = "Lease",
            ImageUrl = "ftp://example.test/photo.jpg"
        };

        var updateResponse = await client.PutAsJsonAsync("/api/properties/1", invalidUpdate);
        Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

        var updateBody = await updateResponse.Content.ReadAsStringAsync();
        using var updateDoc = JsonDocument.Parse(updateBody);
        var updateErrors = updateDoc.RootElement.GetProperty("errors");
        Assert.True(updateErrors.TryGetProperty("listingType", out _));
        Assert.True(updateErrors.TryGetProperty("imageUrl", out _));
    }

    [Fact]
    public async Task Admin_CanCreatePropertyWithoutAgentId_AndListingImmediatelyAppearsInPublicListings()
    {
        using var adminClient = _factory.CreateClient();
        var loginResponse = await adminClient.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "admin@gmail.com", password = "12345678" });
        loginResponse.EnsureSuccessStatusCode();

        var loginPayload = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        adminClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", loginPayload.GetProperty("token").GetString());

        var payload = new
        {
            title = "Urla Vineyard Modern Villa",
            description = "Newly built stone villa with garden and pool.",
            city = "Izmir",
            address = "19 Sample Vineyard Rd, Urla, Izmir",
            listingType = "sale",
            price = 620000m,
            bedrooms = 4,
            areaSqm = 225,
            imageUrl = "https://picsum.photos/seed/urla-villa/800/500"
        };

        var createResponse = await adminClient.PostAsJsonAsync("/api/properties", payload);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<PropertyResponse>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("Urla Vineyard Modern Villa", created.Title);
        Assert.Equal("Sale", created.ListingType);
        Assert.Equal("USD", created.Currency);
        Assert.Equal(4, created.Bedrooms);
        Assert.Equal(225, created.AreaSqm);
        Assert.True(created.IsAvailable);
        Assert.Equal(1, created.AgentId);
        Assert.Equal("Alex Morgan (Synthetic)", created.AgentName);
        Assert.Equal("https://picsum.photos/seed/urla-villa/800/500", created.ImageUrl);

        using var publicClient = _factory.CreateClient();
        var listings = await publicClient.GetFromJsonAsync<List<PropertyResponse>>("/api/listings");
        Assert.NotNull(listings);
        Assert.Contains(listings, p => p.Id == created.Id && p.Title == created.Title && p.IsAvailable);
    }

    [Fact]
    public async Task CreateProperty_CustomerReceivesForbidden_AnonymousReceivesUnauthorized_AndInvalidPayloadReturnsErrorJson()
    {
        var validPayload = new
        {
            title = "Role Test Residence",
            description = "Testing RBAC enforcement.",
            city = "Ankara",
            address = "5 Sample Test St, Ankara",
            listingType = "Rent",
            price = 1750m,
            bedrooms = 2,
            areaSqm = 90
        };

        using var guestClient = _factory.CreateClient();
        var guestResponse = await guestClient.PostAsJsonAsync("/api/properties", validPayload);
        Assert.Equal(HttpStatusCode.Unauthorized, guestResponse.StatusCode);

        using var customerClient = await TestSession.Login(_factory, "Customer");
        var customerResponse = await customerClient.PostAsJsonAsync("/api/properties", validPayload);
        Assert.Equal(HttpStatusCode.Forbidden, customerResponse.StatusCode);

        using var agentClient = await TestSession.Login(_factory, "Agent");
        var invalidPayload = new
        {
            title = "",
            city = "Izmir",
            address = "",
            price = -100m,
            bedrooms = -1,
            areaSqm = 0
        };

        var badResponse = await agentClient.PostAsJsonAsync("/api/properties", invalidPayload);
        Assert.Equal(HttpStatusCode.BadRequest, badResponse.StatusCode);

        var badBody = await badResponse.Content.ReadAsStringAsync();
        using var badDoc = JsonDocument.Parse(badBody);
        Assert.False(string.IsNullOrWhiteSpace(badDoc.RootElement.GetProperty("error").GetString()));
        var errors = badDoc.RootElement.GetProperty("errors");
        Assert.True(errors.TryGetProperty("title", out _));
        Assert.True(errors.TryGetProperty("address", out _));
        Assert.True(errors.TryGetProperty("price", out _));
        Assert.True(errors.TryGetProperty("bedrooms", out _));
        Assert.True(errors.TryGetProperty("areaSqm", out _));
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
