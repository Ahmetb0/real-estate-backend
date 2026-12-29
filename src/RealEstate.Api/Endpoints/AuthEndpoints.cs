using System.Net.Mail;
using System.Security.Cryptography;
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
        var tokens = new EphemeralDataProtectionProvider()
            .CreateProtector("RealEstate.Auth.v1").ToTimeLimitedDataProtector();
        var auth = app.MapGroup("/api/auth");

        auth.MapPost("/register", async (Registration input, RealEstateDbContext db, CancellationToken ct) =>
        {
            var name = input.FullName?.Trim();
            var email = NormalizeEmail(input.Email);
            if (string.IsNullOrEmpty(name) || name.Length > 120 ||
                string.IsNullOrEmpty(email) || email.Length > 160 ||
                !MailAddress.TryCreate(email, out var address) || address.Address != email ||
                string.IsNullOrWhiteSpace(input.Password) || input.Password.Length is < 8 or > 256)
                return Results.BadRequest();

            var user = new User { FullName = name, Email = email, Role = "Customer" };
            user.PasswordHash = PasswordHasher.Hash(user, input.Password);
            db.Users.Add(user);
            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
            {
                return Results.Conflict();
            }

            return Results.Json(Profile(user), statusCode: 201);
        });

        auth.MapPost("/login", async (Login input, RealEstateDbContext db, CancellationToken ct) =>
        {
            var email = NormalizeEmail(input.Email);
            if (string.IsNullOrEmpty(email) || email.Length > 160 ||
                string.IsNullOrEmpty(input.Password) || input.Password.Length > 256)
                return Results.BadRequest();

            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email, ct);
            if (user is null || !PasswordHasher.Verify(user, input.Password))
                return Results.Unauthorized();

            var expiresAtUtc = DateTimeOffset.UtcNow.AddHours(1);
            var token = tokens.Protect(user.Id.ToString(), expiresAtUtc);
            return Results.Ok(new { token, expiresAtUtc, user = Profile(user) });
        });

        auth.MapGet("/me", async (HttpRequest request, RealEstateDbContext db, CancellationToken ct) =>
        {
            var header = request.Headers.Authorization.ToString();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return Results.Unauthorized();

            int id;
            try
            {
                if (!int.TryParse(tokens.Unprotect(header[7..]), out id))
                    return Results.Unauthorized();
            }
            catch (CryptographicException)
            {
                return Results.Unauthorized();
            }

            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, ct);
            if (user is null)
                return Results.Unauthorized();
            return Results.Ok(Profile(user));
        });
    }
}
