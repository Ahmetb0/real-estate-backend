using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Authorization;
using RealEstate.Api.Endpoints;
using RealEstate.Api.Persistence;

const string FrontendCorsPolicy = "FrontendCors";

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=data/realestate.db";

string[] defaultAllowedOrigins =
[
    "http://localhost:5173",
    "http://127.0.0.1:5173",
    "http://localhost:4173",
    "http://127.0.0.1:4173",
    "http://localhost:3000",
    "http://127.0.0.1:3000"
];

var configuredOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>();

if (configuredOrigins is null || configuredOrigins.Length == 0)
{
    var rawOrigins = builder.Configuration["Cors:AllowedOrigins"];
    configuredOrigins = !string.IsNullOrWhiteSpace(rawOrigins)
        ? rawOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        : [];
}

var allowedOrigins = defaultAllowedOrigins
    .Concat(configuredOrigins
        .Where(origin => !string.IsNullOrWhiteSpace(origin))
        .Select(origin => origin.Trim().TrimEnd('/')))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();

builder.Services.AddOpenApi();
builder.Services.AddSingleton<RealEstate.Api.Services.BookingConcurrencyGate>();
builder.Services.AddScoped<RealEstate.Api.Services.BookingService>();
builder.Services.AddRealEstateAuthorization(builder.Configuration);
builder.Services.AddDbContext<RealEstateDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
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
app.UseAuthentication();
app.UseAuthorization();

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

app.MapPropertyEndpoints();
app.MapAuthEndpoints();
app.MapCancellationEndpoints();
app.MapAppointmentEndpoints();

app.Run();

public partial class Program { }

