using Microsoft.AspNetCore.Identity;
using RealEstate.Api.Persistence.Entities;

namespace RealEstate.Api.Services;

internal static class PasswordHasher
{
    private static readonly PasswordHasher<User> Hasher = new();

    public static string Hash(User user, string password) => Hasher.HashPassword(user, password);

    public static bool Verify(User user, string password)
    {
        try
        {
            return Hasher.VerifyHashedPassword(user, user.PasswordHash, password)
                != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            // Synthetic seed accounts contain placeholders instead of Identity hashes.
            return false;
        }
    }
}
