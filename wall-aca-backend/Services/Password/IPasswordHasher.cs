namespace wall_aca_backend.Services.Password;

public interface IPasswordHasher
{
    byte[] Hash(string password);
    bool Verify(string password, byte[] hash);
}