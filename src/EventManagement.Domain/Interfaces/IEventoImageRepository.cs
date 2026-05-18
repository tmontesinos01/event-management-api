using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Imágenes de Eventos.
/// </summary>
public interface IEventoImageRepository
{
    Task<IEnumerable<EventoImage>> GetByEventoIdAsync(string eventoId);
    Task<EventoImage?> GetByIdAsync(string id);
    Task AddAsync(EventoImage image);
    void Remove(EventoImage image);
}
