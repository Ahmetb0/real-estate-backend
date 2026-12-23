using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence.Entities;

namespace RealEstate.Api.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        RealEstateDbContext dbContext,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        EnsureDatabaseDirectoryExists(dbContext.Database.GetConnectionString());

        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        var hasExistingData =
            await dbContext.Agents.AnyAsync(cancellationToken) ||
            await dbContext.Properties.AnyAsync(cancellationToken) ||
            await dbContext.Viewings.AnyAsync(cancellationToken);

        if (hasExistingData)
        {
            logger.LogInformation("Database already initialized; skipping synthetic seed data.");
            return;
        }

        // Synthetic, non-personal placeholder records for repeatable local and CI runs.
        var agents = new List<Agent>
        {
            new()
            {
                FullName = "Alex Morgan (Synthetic)",
                Email = "alex.morgan@example.test",
                LicenseCode = "SYN-AG-1001",
                IsActive = true
            },
            new()
            {
                FullName = "Taylor Reed (Synthetic)",
                Email = "taylor.reed@example.test",
                LicenseCode = "SYN-AG-1002",
                IsActive = true
            }
        };

        dbContext.Agents.AddRange(agents);
        await dbContext.SaveChangesAsync(cancellationToken);

        var properties = new List<PropertyListing>
        {
            new()
            {
                Title = "Sample Riverside 2BR Apartment",
                City = "Sampletown",
                ListingType = "Rent",
                Price = 1850m,
                Currency = "USD",
                Bedrooms = 2,
                AreaSqm = 92,
                IsAvailable = true,
                AgentId = agents[0].Id
            },
            new()
            {
                Title = "Sample Oakview Family Townhouse",
                City = "Demo City",
                ListingType = "Sale",
                Price = 345000m,
                Currency = "USD",
                Bedrooms = 3,
                AreaSqm = 148,
                IsAvailable = true,
                AgentId = agents[0].Id
            },
            new()
            {
                Title = "Sample Central Studio Loft",
                City = "Mockville",
                ListingType = "Rent",
                Price = 1250m,
                Currency = "USD",
                Bedrooms = 1,
                AreaSqm = 54,
                IsAvailable = true,
                AgentId = agents[1].Id
            }
        };

        dbContext.Properties.AddRange(properties);
        await dbContext.SaveChangesAsync(cancellationToken);

        var viewings = new List<ViewingAppointment>
        {
            new()
            {
                PropertyListingId = properties[0].Id,
                AgentId = agents[0].Id,
                VisitorName = "Jordan Demo",
                StartUtc = new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc),
                EndUtc = new DateTime(2026, 12, 28, 11, 0, 0, DateTimeKind.Utc),
                Status = "CONFIRMED"
            },
            new()
            {
                PropertyListingId = properties[2].Id,
                AgentId = agents[1].Id,
                VisitorName = "Casey Sample",
                StartUtc = new DateTime(2026, 12, 29, 14, 0, 0, DateTimeKind.Utc),
                EndUtc = new DateTime(2026, 12, 29, 15, 0, 0, DateTimeKind.Utc),
                Status = "CONFIRMED"
            }
        };

        dbContext.Viewings.AddRange(viewings);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seeded synthetic database records: {AgentCount} agents, {PropertyCount} properties, {ViewingCount} viewings.",
            agents.Count,
            properties.Count,
            viewings.Count);
    }

    private static void EnsureDatabaseDirectoryExists(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var builder = new SqliteConnectionStringBuilder(connectionString);
        var dataSource = builder.DataSource;

        if (string.IsNullOrWhiteSpace(dataSource) ||
            dataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fullPath = Path.GetFullPath(dataSource);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
