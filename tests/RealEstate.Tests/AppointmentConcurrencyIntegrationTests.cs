using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;
using RealEstate.Api.Services;

namespace RealEstate.Tests;

public sealed class AppointmentConcurrencyIntegrationTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _dbPath;
    private readonly WebApplicationFactory<Program> _factory;

    public AppointmentConcurrencyIntegrationTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"realestate-concurrency-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDirectory);
        _dbPath = Path.Combine(_tempDirectory, "test.db");

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
        });
    }

    private static (DateTime StartUtc, DateTime EndUtc) FutureSlot(int daysAhead, int startHourUtc)
    {
        var day = DateTime.UtcNow.AddDays(daysAhead);
        var start = new DateTime(day.Year, day.Month, day.Day, startHourUtc, 0, 0, DateTimeKind.Utc);
        return (start, start.AddHours(1));
    }

    [Fact]
    public async Task FullBookingLifecycle_BookRetrieveCancelAndRebookFreedSlot_Succeeds()
    {
        using var customerClient = await TestSession.Login(_factory, "Customer");
        var (startUtc, endUtc) = FutureSlot(daysAhead: 5, startHourUtc: 10);

        var bookRequest = new CreateAppointmentRequest(
            PropertyListingId: 1,
            StartUtc: startUtc,
            EndUtc: endUtc,
            Notes: "Initial viewing request");

        var createResponse = await customerClient.PostAsJsonAsync("/api/appointments", bookRequest);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(1, created.PropertyListingId);
        Assert.Equal(1, created.AgentId);
        Assert.Equal("Pending", created.Status);

        var listResponse = await customerClient.GetAsync("/api/appointments?propertyListingId=1");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var appointments = await listResponse.Content.ReadFromJsonAsync<List<AppointmentResponse>>();
        Assert.NotNull(appointments);
        Assert.Contains(appointments, a => a.Id == created.Id && a.Status == "Pending");

        var cancelResponse = await customerClient.PostAsync($"/api/appointments/{created.Id}/cancel", content: null);
        Assert.Equal(HttpStatusCode.OK, cancelResponse.StatusCode);

        var cancelPayload = await cancelResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("CANCELLED", cancelPayload.GetProperty("status").GetString());

        var rebookRequest = new CreateAppointmentRequest(
            PropertyListingId: 1,
            StartUtc: startUtc,
            EndUtc: endUtc,
            Notes: "Re-booked after cancellation");

        var rebookResponse = await customerClient.PostAsJsonAsync("/api/appointments", rebookRequest);
        Assert.Equal(HttpStatusCode.Created, rebookResponse.StatusCode);

        var rebooked = await rebookResponse.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(rebooked);
        Assert.NotEqual(created.Id, rebooked.Id);
        Assert.Equal("Pending", rebooked.Status);

        var afterRebookList = await customerClient.GetFromJsonAsync<List<AppointmentResponse>>(
            "/api/appointments?propertyListingId=1");
        Assert.NotNull(afterRebookList);

        var activeForSlot = afterRebookList
            .Where(a => DateTime.Parse(a.StartUtc).ToUniversalTime() == startUtc &&
                        !string.Equals(a.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.Single(activeForSlot);
        Assert.Equal(rebooked.Id, activeForSlot[0].Id);
    }

    [Fact]
    public async Task CreateAppointment_WhenUnauthenticated_ReturnsUnauthorized()
    {
        using var guestClient = _factory.CreateClient();
        var (startUtc, endUtc) = FutureSlot(daysAhead: 6, startHourUtc: 11);

        var request = new CreateAppointmentRequest(
            PropertyListingId: 1,
            StartUtc: startUtc,
            EndUtc: endUtc,
            Notes: "Unauthenticated attempt");

        var response = await guestClient.PostAsJsonAsync("/api/appointments", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_RejectsPastDate_AndRejectsInactiveListing()
    {
        using var customerClient = await TestSession.Login(_factory, "Customer");

        var pastStart = DateTime.UtcNow.AddHours(-2);
        var pastEnd = DateTime.UtcNow.AddHours(-1);

        var pastResponse = await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(PropertyListingId: 1, StartUtc: pastStart, EndUtc: pastEnd));
        Assert.Equal(HttpStatusCode.BadRequest, pastResponse.StatusCode);
        var pastBody = await pastResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains("future", pastBody.GetProperty("error").GetString(), StringComparison.OrdinalIgnoreCase);

        // Deactivate property 2 and verify booking it is rejected with 409 Conflict.
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
            var property = await db.Properties.SingleAsync(p => p.Id == 2);
            property.IsAvailable = false;
            await db.SaveChangesAsync();
        }

        var (futureStart, futureEnd) = FutureSlot(daysAhead: 6, startHourUtc: 15);
        var inactiveResponse = await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(PropertyListingId: 2, StartUtc: futureStart, EndUtc: futureEnd));
        Assert.Equal(HttpStatusCode.Conflict, inactiveResponse.StatusCode);
        var inactiveBody = await inactiveResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains("no longer available", inactiveBody.GetProperty("error").GetString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateAppointment_FiveConcurrentRequestsForSameSlot_AllowsExactlyOneAndRejectsFourWithConflict()
    {
        using var customerClient = await TestSession.Login(_factory, "Customer");
        var (startUtc, endUtc) = FutureSlot(daysAhead: 7, startHourUtc: 14);

        var tasks = Enumerable.Range(1, 5)
            .Select(attempt => customerClient.PostAsJsonAsync(
                "/api/appointments",
                new CreateAppointmentRequest(
                    PropertyListingId: 1,
                    StartUtc: startUtc,
                    EndUtc: endUtc,
                    Notes: $"Concurrent booking attempt #{attempt}")))
            .ToArray();

        var responses = await Task.WhenAll(tasks);

        try
        {
            Assert.DoesNotContain(responses, r => r.StatusCode == HttpStatusCode.InternalServerError);

            var createdResponses = responses.Where(r => r.StatusCode == HttpStatusCode.Created).ToList();
            var conflictResponses = responses.Where(r => r.StatusCode == HttpStatusCode.Conflict).ToList();

            Assert.Single(createdResponses);
            Assert.Equal(4, conflictResponses.Count);

            var created = await createdResponses[0].Content.ReadFromJsonAsync<AppointmentResponse>();
            Assert.NotNull(created);
            Assert.Equal(1, created.PropertyListingId);
            Assert.Equal(1, created.AgentId);

            // Verify via the API that only 1 active appointment exists for the slot.
            var apiAppointments = await customerClient.GetFromJsonAsync<List<AppointmentResponse>>(
                "/api/appointments?propertyListingId=1");
            Assert.NotNull(apiAppointments);

            var apiActiveForSlot = apiAppointments
                .Where(a => DateTime.Parse(a.StartUtc).ToUniversalTime() == startUtc &&
                            DateTime.Parse(a.EndUtc).ToUniversalTime() == endUtc &&
                            !string.Equals(a.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                .ToList();

            Assert.Single(apiActiveForSlot);
            Assert.Equal(created.Id, apiActiveForSlot[0].Id);

            // Verify directly in SQLite that only 1 active appointment was persisted for the slot.
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

            var persistedForSlot = await dbContext.Viewings
                .AsNoTracking()
                .Where(v => v.PropertyListingId == 1 &&
                            v.AgentId == 1 &&
                            v.StartUtc == startUtc &&
                            v.EndUtc == endUtc &&
                            v.Status != AppointmentStatus.Cancelled)
                .ToListAsync();

            Assert.Single(persistedForSlot);
            Assert.Equal(created.Id, persistedForSlot[0].Id);
            Assert.Equal(AppointmentStatus.Pending, persistedForSlot[0].Status);
        }
        finally
        {
            foreach (var response in responses)
            {
                response.Dispose();
            }
        }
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
