using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Eventos.
/// </summary>
public interface IEventoRepository : IRepository<Evento>
{
    Task<IEnumerable<Evento>> GetActiveEventosAsync();
    Task<IEnumerable<Evento>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<Evento>> GetByCreatorAsync(int usuarioId);
    Task<Evento?> GetByIdWithDetailsAsync(int id);
    Task<Evento?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Evento>> GetAllForUpdateAsync(CancellationToken cancellationToken = default);
}
