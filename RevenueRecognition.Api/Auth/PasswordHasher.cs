using Microsoft.AspNetCore.Identity;

namespace RevenueRecognition.Api.Auth;

public static class PasswordHasher
{
    private static readonly PasswordHasher<string> Hasher = new();

    public static string Hash(string password)
    {
        return Hasher.HashPassword(string.Empty, password);
    }

    public static bool Verify(string password, string hash)
    {
        return Hasher.VerifyHashedPassword(string.Empty, hash, password) != PasswordVerificationResult.Failed;
    }
}
