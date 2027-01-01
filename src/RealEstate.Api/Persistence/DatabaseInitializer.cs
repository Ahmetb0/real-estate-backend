using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence.Entities;
using RealEstate.Api.Services;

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

        // EnsureCreated does not upgrade existing Sprint 2 SQLite databases.
        await using (var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken))
        {
            if (!await dbContext.Database.SqlQueryRaw<int>(
                    "SELECT 1 AS Value FROM pragma_table_info('Agents') WHERE name = 'UserId'").AnyAsync(cancellationToken))
            {
                await dbContext.Database.ExecuteSqlRawAsync("""
                    ALTER TABLE Agents ADD COLUMN UserId INTEGER REFERENCES Users(Id) ON DELETE RESTRICT;
                    CREATE UNIQUE INDEX IX_Agents_UserId ON Agents(UserId);
                    """, cancellationToken);
            }
            if (!await dbContext.Database.SqlQueryRaw<int>(
                    "SELECT 1 AS Value FROM pragma_table_info('Viewings') WHERE name = 'StatusBeforeLateCancel'").AnyAsync(cancellationToken))
                await dbContext.Database.ExecuteSqlRawAsync(
                    "ALTER TABLE Viewings ADD COLUMN StatusBeforeLateCancel TEXT", cancellationToken);
            if (!await dbContext.Database.SqlQueryRaw<int>(
                    "SELECT 1 AS Value FROM pragma_table_info('Properties') WHERE name = 'ImageUrl'").AnyAsync(cancellationToken))
                await dbContext.Database.ExecuteSqlRawAsync(
                    "ALTER TABLE Properties ADD COLUMN ImageUrl TEXT", cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        var hasExistingData =
            await dbContext.Users.AnyAsync(cancellationToken) ||
            await dbContext.Agents.AnyAsync(cancellationToken) ||
            await dbContext.Properties.AnyAsync(cancellationToken) ||
            await dbContext.Viewings.AnyAsync(cancellationToken);

        if (hasExistingData)
        {
            await EnsureAdminUserAsync(dbContext, logger, cancellationToken);
            await EnsureDemoAgentPasswordAsync(dbContext, logger, cancellationToken);
            logger.LogInformation("Database already initialized; skipping synthetic seed data.");
            return;
        }

        var seedTimestampUtc = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

        // Synthetic, non-personal placeholder records for repeatable local and CI runs.
        var demoAgentUser = new User
        {
            FullName = "Alex Morgan (Synthetic)",
            Email = "alex.agent@example.test",
            Role = "Agent",
            CreatedAtUtc = seedTimestampUtc
        };
        demoAgentUser.PasswordHash = PasswordHasher.Hash(demoAgentUser, "12345678");

        var users = new List<User>
        {
            new()
            {
                FullName = "Jordan Demo (Synthetic)",
                Email = "jordan.customer@example.test",
                PasswordHash = "SYNTHETIC_DEMO_HASH_CUSTOMER_01",
                Role = "Customer",
                CreatedAtUtc = seedTimestampUtc
            },
            demoAgentUser
        };

        dbContext.Users.AddRange(users);
        await dbContext.SaveChangesAsync(cancellationToken);

        var agents = new List<Agent>
        {
            new()
            {
                FullName = "Alex Morgan (Synthetic)",
                UserId = users[1].Id,
                Email = "alex.morgan@example.test",
                LicenseCode = "SYN-AG-1001",
                IsActive = true,
                CreatedAtUtc = seedTimestampUtc
            },
            new()
            {
                FullName = "Taylor Reed (Synthetic)",
                Email = "taylor.reed@example.test",
                LicenseCode = "SYN-AG-1002",
                IsActive = true,
                CreatedAtUtc = seedTimestampUtc
            }
        };

        dbContext.Agents.AddRange(agents);
        await dbContext.SaveChangesAsync(cancellationToken);

        var properties = new List<PropertyListing>
        {
            new()
            {
                Title = "Alsancak Seafront 2BR Apartment",
                Description = "Bright two-bedroom apartment within walking distance of the waterfront promenade.",
                City = "Izmir",
                Address = "101 Sample Promenade Rd, Alsancak, Izmir",
                ListingType = "Rent",
                ImageUrl = "https://picsum.photos/seed/prop-1/800/500",
                Price = 1850m,
                Currency = "USD",
                Bedrooms = 2,
                AreaSqm = 95,
                IsAvailable = true,
                CreatedAtUtc = seedTimestampUtc,
                AgentId = agents[0].Id
            },
            new()
            {
                Title = "Karsiyaka Modern 3BR Residence",
                Description = "Spacious corner residence with a wide balcony and underground parking.",
                City = "Izmir",
                Address = "245 Demo Coast Ave, Karsiyaka, Izmir",
                ListingType = "Sale",
                ImageUrl = "https://picsum.photos/seed/prop-2/800/500",
                Price = 240000m,
                Currency = "USD",
                Bedrooms = 3,
                AreaSqm = 135,
                IsAvailable = true,
                CreatedAtUtc = seedTimestampUtc.AddHours(1),
                AgentId = agents[0].Id
            },
            new()
            {
                Title = "Kadikoy Central Studio Loft",
                Description = "Compact loft apartment close to transit hubs and neighborhood cafes.",
                City = "Istanbul",
                Address = "18 Synthetic Market St, Kadikoy, Istanbul",
                ListingType = "Rent",
                ImageUrl = "https://picsum.photos/seed/prop-3/800/500",
                Price = 1450m,
                Currency = "USD",
                Bedrooms = 1,
                AreaSqm = 58,
                IsAvailable = true,
                CreatedAtUtc = seedTimestampUtc.AddHours(2),
                AgentId = agents[1].Id
            },
            new()
            {
                Title = "Besiktas Bosphorus View Penthouse",
                Description = "Top-floor penthouse offering panoramic city and sea views.",
                City = "Istanbul",
                Address = "88 Mock Hill Blvd, Besiktas, Istanbul",
                ListingType = "Sale",
                ImageUrl = "https://picsum.photos/seed/prop-4/800/500",
                Price = 520000m,
                Currency = "USD",
                Bedrooms = 4,
                AreaSqm = 210,
                IsAvailable = true,
                CreatedAtUtc = seedTimestampUtc.AddHours(3),
                AgentId = agents[1].Id
            },
            new()
            {
                Title = "Cankaya Garden Family Townhouse",
                Description = "Quiet townhouse with a private courtyard and renovated kitchen.",
                City = "Ankara",
                Address = "42 Example Park Ln, Cankaya, Ankara",
                ListingType = "Sale",
                ImageUrl = "https://picsum.photos/seed/prop-5/800/500",
                Price = 310000m,
                Currency = "USD",
                Bedrooms = 3,
                AreaSqm = 160,
                IsAvailable = true,
                CreatedAtUtc = seedTimestampUtc.AddHours(4),
                AgentId = agents[0].Id
            },
            new()
            {
                Title = "Oran Parkside 2BR Flat",
                Description = "Contemporary flat overlooking green parklands with 24/7 site security.",
                City = "Ankara",
                Address = "73 Placeholder Forest Rd, Oran, Ankara",
                ListingType = "Rent",
                ImageUrl = "https://picsum.photos/seed/prop-6/800/500",
                Price = 1200m,
                Currency = "USD",
                Bedrooms = 2,
                AreaSqm = 88,
                IsAvailable = true,
                CreatedAtUtc = seedTimestampUtc.AddHours(5),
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
                CustomerUserId = users[0].Id,
                StartUtc = new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc),
                EndUtc = new DateTime(2026, 12, 28, 11, 0, 0, DateTimeKind.Utc),
                Status = AppointmentStatus.Confirmed,
                Notes = "Initial property walkthrough.",
                CreatedAtUtc = seedTimestampUtc.AddDays(1)
            },
            new()
            {
                PropertyListingId = properties[2].Id,
                AgentId = agents[1].Id,
                CustomerUserId = users[0].Id,
                StartUtc = new DateTime(2026, 12, 29, 14, 0, 0, DateTimeKind.Utc),
                EndUtc = new DateTime(2026, 12, 29, 15, 0, 0, DateTimeKind.Utc),
                Status = AppointmentStatus.Pending,
                Notes = "Customer requested natural lighting inspection.",
                CreatedAtUtc = seedTimestampUtc.AddDays(2)
            },
            new()
            {
                PropertyListingId = properties[4].Id,
                AgentId = agents[0].Id,
                CustomerUserId = users[0].Id,
                StartUtc = new DateTime(2026, 12, 30, 11, 0, 0, DateTimeKind.Utc),
                EndUtc = new DateTime(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc),
                Status = AppointmentStatus.Completed,
                Notes = "Follow-up viewing completed.",
                CreatedAtUtc = seedTimestampUtc.AddDays(3)
            }
        };

        dbContext.Viewings.AddRange(viewings);
        await dbContext.SaveChangesAsync(cancellationToken);

        await EnsureAdminUserAsync(dbContext, logger, cancellationToken);

        logger.LogInformation(
            "Seeded synthetic database records: {UserCount} users, {AgentCount} agents, {PropertyCount} properties, {ViewingCount} viewings.",
            await dbContext.Users.CountAsync(cancellationToken),
            agents.Count,
            properties.Count,
            viewings.Count);
    }

    private static async Task EnsureAdminUserAsync(
        RealEstateDbContext dbContext,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        const string adminEmail = "admin@gmail.com";

        if (await dbContext.Users.AnyAsync(u => u.Email == adminEmail, cancellationToken))
        {
            return;
        }

        var adminUser = new User
        {
            FullName = "System Admin",
            Email = adminEmail,
            Role = "Admin",
            CreatedAtUtc = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc)
        };
        adminUser.PasswordHash = PasswordHasher.Hash(adminUser, "12345678");

        dbContext.Users.Add(adminUser);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded default Admin account ({AdminEmail}).", adminEmail);
    }

    private static async Task EnsureDemoAgentPasswordAsync(
        RealEstateDbContext dbContext,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        const string agentEmail = "alex.agent@example.test";
        const string legacyPlaceholderHash = "SYNTHETIC_DEMO_HASH_AGENT_01";

        var agentUser = await dbContext.Users
            .SingleOrDefaultAsync(u => u.Email == agentEmail, cancellationToken);

        if (agentUser is null || agentUser.PasswordHash != legacyPlaceholderHash)
        {
            return;
        }

        agentUser.PasswordHash = PasswordHasher.Hash(agentUser, "12345678");
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Upgraded demo Agent account ({AgentEmail}) to a login-ready password hash.", agentEmail);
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
