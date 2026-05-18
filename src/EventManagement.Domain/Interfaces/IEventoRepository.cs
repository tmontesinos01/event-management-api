using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Eventos.
/// </summary>
public interface IEventoRepository : IRepository<Evento>
{
    Task<IEnumerable<Evento>> GetActiveEventosAsync();
    Task<IEnumerable<Evento>> GetByCategoryAsync(string categoryId);
    Task<IEnumerable<Evento>> GetByCreatorAsync(string usuarioId);
    Task<Evento?> GetByIdWithDetailsAsync(string id);
}
