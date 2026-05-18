using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Votos de Eventos.
/// </summary>
public interface IEventoVoteRepository
{
    Task<EventoVote?> GetByIdAsync(string id);
    Task<EventoVote?> GetByEventoAndUsuarioAsync(string eventoId, string usuarioId);
    Task<IEnumerable<EventoVote>> GetByEventoIdAsync(string eventoId);
    Task AddAsync(EventoVote vote);
    void Update(EventoVote vote);
    void Remove(EventoVote vote);
    Task RemoveAllAsync();
}
