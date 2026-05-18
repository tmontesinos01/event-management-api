namespace EventManagement.Application.Interfaces;

/// <summary>
/// Puerto (interfaz) para el servicio de hashing de contraseñas.
/// Abstrae la implementación concreta (BCrypt) fuera de la capa de Aplicación.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
