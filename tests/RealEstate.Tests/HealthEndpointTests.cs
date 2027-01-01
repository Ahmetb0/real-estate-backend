using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using RealEstate.Api.Persistence;

namespace RealEstate.Tests;

public sealed class HealthEndpointTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _dbPath;
    private readonly WebApplicationFactory<Program> _factory;

    public HealthEndpointTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"realestate-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDirectory);
        _dbPath = Path.Combine(_tempDirectory, "test.db");

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
        });
    }

    [Fact]
    public async Task GetHealth_ReturnsOkWithHealthyStatusAndDatabaseConnectivity()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;

        Assert.Equal("Healthy", root.GetProperty("status").GetString());
        Assert.True(root.TryGetProperty("timestampUtc", out var timestampElement));
        Assert.True(DateTime.TryParse(timestampElement.GetString(), out _));

        var database = root.GetProperty("database");
        Assert.Equal("SQLite", database.GetProperty("provider").GetString());
        Assert.True(database.GetProperty("connected").GetBoolean());
    }

    [Fact]
    public async Task Startup_SeedsSyntheticData_AndInitializerIsIdempotent()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/listings");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        Assert.Equal(6, document.RootElement.GetArrayLength());

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        await DatabaseInitializer.InitializeAsync(dbContext, NullLogger.Instance);

        Assert.Equal(3, await dbContext.Users.CountAsync());
        Assert.Contains(await dbContext.Users.ToListAsync(), u => u.Email == "admin@gmail.com" && u.Role == "Admin");
        Assert.Equal(2, await dbContext.Agents.CountAsync());
        Assert.Equal(6, await dbContext.Properties.CountAsync());
        Assert.Equal(3, await dbContext.Viewings.CountAsync());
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
