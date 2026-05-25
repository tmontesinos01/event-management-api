using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Imágenes de Eventos.
/// </summary>
public interface IEventoImageRepository
{
    Task<IEnumerable<EventoImage>> GetByEventoIdAsync(int eventoId);
    Task<EventoImage?> GetByIdAsync(int id);
    Task AddAsync(EventoImage image);
    void Remove(EventoImage image);
}
