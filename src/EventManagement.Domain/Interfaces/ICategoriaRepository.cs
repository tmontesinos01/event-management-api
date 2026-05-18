using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Categorías.
/// </summary>
public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<IEnumerable<Categoria>> GetActiveCategoriesAsync();
    Task<bool> ExistsByNombreAsync(string nombre);
}
