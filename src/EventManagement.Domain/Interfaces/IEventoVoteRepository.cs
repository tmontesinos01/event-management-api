using EventManagement.Domain.Entities;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Repositorio de Votos de Eventos.
/// </summary>
public interface IEventoVoteRepository
{
    Task<EventoVote?> GetByIdAsync(int id);
    Task<EventoVote?> GetByEventoAndUsuarioAsync(int eventoId, int usuarioId);
    Task<IEnumerable<EventoVote>> GetByEventoIdAsync(int eventoId);
    Task AddAsync(EventoVote vote);
    void Update(EventoVote vote);
    void Remove(EventoVote vote);
    Task RemoveAllAsync();
}
