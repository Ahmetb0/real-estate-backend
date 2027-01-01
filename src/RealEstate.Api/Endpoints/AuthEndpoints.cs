using System.Net.Mail;
using System.Security.Claims;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;
using RealEstate.Api.Services;

namespace RealEstate.Api.Endpoints;

public static class AuthEndpoints
{
    public record Registration(string? FullName, string? Email, string? Password);
    public record Login(string? Email, string? Password);

    private static object Profile(User user) =>
        new { user.Id, user.FullName, user.Email, user.Role };

    private static string? NormalizeEmail(string? email) => email?.Trim().ToLowerInvariant();

    public static void MapAuthEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/api/auth");

        auth.MapPost("/register", async (Registration input, RealEstateDbContext db, CancellationToken ct) =>
        {
            var name = input.FullName?.Trim();
            var email = NormalizeEmail(input.Email);
            if (string.IsNullOrEmpty(name) || name.Length > 120 ||
                string.IsNullOrEmpty(email) || email.Length > 160 ||
                !MailAddress.TryCreate(email, out var address) || address.Address != email ||
                string.IsNullOrWhiteSpace(input.Password) || input.Password.Length is < 8 or > 256)
                return Results.BadRequest(new { error = "Please provide a valid full name, email address, and password (8-256 characters)." });

            var user = new User { FullName = name, Email = email, Role = "Customer" };
            user.PasswordHash = PasswordHasher.Hash(user, input.Password);
            db.Users.Add(user);
            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
            {
                return Results.Conflict(new { error = "An account with this email already exists." });
            }

            return Results.Json(Profile(user), statusCode: 201);
        });

        auth.MapPost("/login", async (Login input, ITimeLimitedDataProtector tokens, RealEstateDbContext db, CancellationToken ct) =>
        {
            var email = NormalizeEmail(input.Email);
            if (string.IsNullOrEmpty(email) || email.Length > 160 ||
                string.IsNullOrEmpty(input.Password) || input.Password.Length > 256)
                return Results.BadRequest(new { error = "Email and password are required." });

            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email, ct);
            if (user is null || !PasswordHasher.Verify(user, input.Password))
                return Results.Json(new { error = "Invalid email or password." }, statusCode: StatusCodes.Status401Unauthorized);

            var expiresAtUtc = DateTimeOffset.UtcNow.AddHours(1);
            var token = tokens.Protect(user.Id.ToString(), expiresAtUtc);
            return Results.Ok(new { token, expiresAtUtc, user = Profile(user) });
        });

        auth.MapGet("/me", (ClaimsPrincipal user) => Results.Ok(new
        {
            Id = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!),
            FullName = user.Identity!.Name,
            Email = user.FindFirstValue(ClaimTypes.Email),
            Role = user.FindFirstValue(ClaimTypes.Role)
        })).RequireAuthorization();
    }
}
