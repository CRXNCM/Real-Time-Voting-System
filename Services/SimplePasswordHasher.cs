using System.Security.Cryptography;
using System.Text;

namespace RealTimeVotingSystem.Services;

public static class SimplePasswordHasher
{
    public static string Hash(string password)
    {
        if (password == null)
        {
            throw new ArgumentNullException(nameof(password));
        }

        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}

