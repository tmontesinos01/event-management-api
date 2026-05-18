using EventManagement.Application.Interfaces;

namespace EventManagement.Infrastructure.Services;

/// <summary>
/// Implementación del servicio de hashing usando BCrypt.
/// </summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
