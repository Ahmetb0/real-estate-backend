using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;
using RealEstate.Api.Services;
using Xunit;

namespace RealEstate.Tests;

public class AppointmentApiTests
{
    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private static readonly TimeProvider DefaultClock =
        new FixedTimeProvider(new DateTimeOffset(2026, 12, 30, 9, 0, 0, TimeSpan.Zero));

    private static async Task<(RealEstateDbContext Db, int PropertyId, int CustomerId)> CreateSeededDbAsync()
    {
        var options = new DbContextOptionsBuilder<RealEstateDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        var db = new RealEstateDbContext(options);
        await db.Database.OpenConnectionAsync();
        await db.Database.EnsureCreatedAsync();

        var customer = new User
        {
            FullName = "Test Customer",
            Email = "customer@test.local",
            PasswordHash = "hash",
            Role = "Customer",
            CreatedAtUtc = DateTime.UtcNow
        };
        var agentUser = new User
        {
            FullName = "Test Agent",
            Email = "agent@test.local",
            PasswordHash = "hash",
            Role = "Agent",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Users.AddRange(customer, agentUser);
        await db.SaveChangesAsync();

        var agent = new Agent
        {
            UserId = agentUser.Id,
            FullName = "Test Agent",
            Email = "agent@test.local",
            LicenseCode = "LIC-001",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Agents.Add(agent);
        await db.SaveChangesAsync();

        var property = new PropertyListing
        {
            Title = "Test Apartment",
            Description = "Sea view",
            City = "Izmir",
            Address = "Buca",
            ListingType = "Sale",
            Currency = "TRY",
            Price = 5_000_000m,
            AgentId = agent.Id,
            IsAvailable = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Properties.Add(property);
        await db.SaveChangesAsync();

        return (db, property.Id, customer.Id);
    }

    [Fact]
    public async Task CreateAppointment_AllowsValidAndAdjacentSlots_AndNormalizesUtc()
    {
        var (db, propertyId, customerId) = await CreateSeededDbAsync();
        await using var _ = db;
        var service = new BookingService(db, timeProvider: DefaultClock);

        var first = await service.CreateAppointmentAsync(
            new CreateAppointmentRequest(
                propertyId,
                new DateTime(2026, 12, 31, 10, 0, 0, DateTimeKind.Unspecified),
                new DateTime(2026, 12, 31, 11, 0, 0, DateTimeKind.Unspecified)),
            customerId);

        var adjacent = await service.CreateAppointmentAsync(
            new CreateAppointmentRequest(
                propertyId,
                new DateTime(2026, 12, 31, 11, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 12, 31, 12, 0, 0, DateTimeKind.Utc)),
            customerId);

        Assert.True(first.IsSuccess);
        Assert.Equal(201, first.StatusCode);
        Assert.EndsWith("Z", first.Appointment!.StartUtc);
        Assert.True(adjacent.IsSuccess);
        Assert.Equal(201, adjacent.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_RejectsOverlappingSlot_WithConflict()
    {
        var (db, propertyId, customerId) = await CreateSeededDbAsync();
        await using var _ = db;
        var service = new BookingService(db, timeProvider: DefaultClock);

        var first = await service.CreateAppointmentAsync(
            new CreateAppointmentRequest(
                propertyId,
                new DateTime(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 12, 31, 11, 0, 0, DateTimeKind.Utc)),
            customerId);

        var overlapping = await service.CreateAppointmentAsync(
            new CreateAppointmentRequest(
                propertyId,
                new DateTime(2026, 12, 31, 10, 30, 0, DateTimeKind.Utc),
                new DateTime(2026, 12, 31, 11, 30, 0, DateTimeKind.Utc)),
            customerId);

        Assert.True(first.IsSuccess);
        Assert.False(overlapping.IsSuccess);
        Assert.Equal(409, overlapping.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_AllowsRebooking_WhenExistingSlotIsCancelled()
    {
        var (db, propertyId, customerId) = await CreateSeededDbAsync();
        await using var _ = db;
        var service = new BookingService(db, timeProvider: DefaultClock);

        var start = new DateTime(2026, 12, 31, 14, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 12, 31, 15, 0, 0, DateTimeKind.Utc);

        var first = await service.CreateAppointmentAsync(new CreateAppointmentRequest(propertyId, start, end), customerId);
        Assert.True(first.IsSuccess);

        var entity = await db.Viewings.FindAsync(first.Appointment!.Id);
        entity!.Status = AppointmentStatus.Cancelled;
        await db.SaveChangesAsync();

        var rebooked = await service.CreateAppointmentAsync(new CreateAppointmentRequest(propertyId, start, end), customerId);
        Assert.True(rebooked.IsSuccess);
        Assert.Equal(201, rebooked.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_RejectsPastStartTime_WithBadRequest()
    {
        var (db, propertyId, customerId) = await CreateSeededDbAsync();
        await using var _ = db;
        var service = new BookingService(db, timeProvider: DefaultClock);

        var pastStart = new DateTime(2026, 12, 30, 8, 0, 0, DateTimeKind.Utc);
        var pastEnd = new DateTime(2026, 12, 30, 9, 0, 0, DateTimeKind.Utc);

        var result = await service.CreateAppointmentAsync(
            new CreateAppointmentRequest(propertyId, pastStart, pastEnd),
            customerId);

        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        Assert.Contains("future", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateAppointment_RejectsInactivePropertyListing_WithConflict()
    {
        var (db, propertyId, customerId) = await CreateSeededDbAsync();
        await using var _ = db;
        var property = await db.Properties.FindAsync(propertyId);
        property!.IsAvailable = false;
        await db.SaveChangesAsync();

        var service = new BookingService(db, timeProvider: DefaultClock);
        var start = new DateTime(2026, 12, 31, 14, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 12, 31, 15, 0, 0, DateTimeKind.Utc);

        var result = await service.CreateAppointmentAsync(
            new CreateAppointmentRequest(propertyId, start, end),
            customerId);

        Assert.False(result.IsSuccess);
        Assert.Equal(409, result.StatusCode);
        Assert.Contains("no longer available", result.Error, StringComparison.OrdinalIgnoreCase);
    }
}
