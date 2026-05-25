using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Perfiles.
/// </summary>
public interface IPerfilRepository : IRepository<Perfil>
{
    Task<bool> ExistsByNombreAsync(string nombre);
    Task<Perfil?> GetByNameAsync(string v);
}
