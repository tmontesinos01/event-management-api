using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Usuarios.
/// </summary>
public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<bool> ExistsByEmailAsync(string email);
    Task<int> CountByPerfilAsync(int perfilId);
    Task<int> CountActiveByPerfilAsync(int perfilId);
}
