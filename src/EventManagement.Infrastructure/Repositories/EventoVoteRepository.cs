using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

public class EventoVoteRepository : Repository<EventoVote>, IEventoVoteRepository
{
    public EventoVoteRepository(AppDbContext context) : base(context) { }

    public async Task<EventoVote?> GetByEventoAndUsuarioAsync(int eventoId, int usuarioId)
    {
        return await _dbSet.FirstOrDefaultAsync(v => v.EventoId.Equals(eventoId) && v.UsuarioId.Equals(usuarioId));
    }

    public async Task<IEnumerable<EventoVote>> GetByEventoIdAsync(int eventoId)
    {
        return await _dbSet.Where(v => v.EventoId.Equals(eventoId)).ToListAsync();
    }

    public async Task RemoveAllAsync()
    {
        await _dbSet.ExecuteDeleteAsync();
    }
}
