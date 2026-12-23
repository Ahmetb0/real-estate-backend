using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence;

const string FrontendCorsPolicy = "FrontendCors";

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=data/realestate.db";

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>();

if (allowedOrigins is null || allowedOrigins.Length == 0)
{
    var rawOrigins = builder.Configuration["Cors:AllowedOrigins"];
    allowedOrigins = !string.IsNullOrWhiteSpace(rawOrigins)
        ? rawOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        : ["http://localhost:5173"];
}

builder.Services.AddOpenApi();
builder.Services.AddDbContext<RealEstateDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");
    await DatabaseInitializer.InitializeAsync(dbContext, logger);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(FrontendCorsPolicy);

app.MapGet("/health", async (RealEstateDbContext dbContext, CancellationToken cancellationToken) =>
{
    var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);
    var payload = new
    {
        status = canConnect ? "Healthy" : "Unhealthy",
        timestampUtc = DateTime.UtcNow,
        database = new
        {
            provider = "SQLite",
            connected = canConnect
        }
    };

    return canConnect
        ? Results.Ok(payload)
        : Results.Json(payload, statusCode: StatusCodes.Status503ServiceUnavailable);
})
.WithName("GetHealth");

app.MapGet("/api/properties", async (RealEstateDbContext dbContext, CancellationToken cancellationToken) =>
{
    var properties = await dbContext.Properties
        .AsNoTracking()
        .Include(p => p.Agent)
        .OrderBy(p => p.Id)
        .Select(p => new
        {
            p.Id,
            p.Title,
            p.City,
            p.ListingType,
            p.Price,
            p.Currency,
            p.Bedrooms,
            p.AreaSqm,
            p.IsAvailable,
            AgentName = p.Agent != null ? p.Agent.FullName : string.Empty
        })
        .ToListAsync(cancellationToken);

    return Results.Ok(properties);
})
.WithName("GetProperties");

app.Run();

public partial class Program { }
