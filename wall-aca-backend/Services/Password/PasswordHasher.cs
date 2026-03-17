using System.Security.Cryptography;
using System.Text;

namespace wall_aca_backend.Services.Password;

public class PasswordHasher : IPasswordHasher
{
    public byte[] Hash(string password)
    {
        var bytes = Encoding.UTF8.GetBytes(password);
        return SHA256.HashData(bytes);
    }

    public bool Verify(string password, byte[] hash)
    {
        var computed = Hash(password);
        return CryptographicOperations.FixedTimeEquals(hash, computed);
    }
}