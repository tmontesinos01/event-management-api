using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

public class EventoVoteRepository : Repository<EventoVote>, IEventoVoteRepository
{
    public EventoVoteRepository(AppDbContext context) : base(context) { }

    public async Task<EventoVote?> GetByEventoAndUsuarioAsync(string eventoId, string usuarioId)
    {
        return await _dbSet.FirstOrDefaultAsync(v => v.EventoId == eventoId && v.UsuarioId == usuarioId);
    }

    public async Task<IEnumerable<EventoVote>> GetByEventoIdAsync(string eventoId)
    {
        return await _dbSet.Where(v => v.EventoId == eventoId).ToListAsync();
    }

    public async Task RemoveAllAsync()
    {
        await _dbSet.ExecuteDeleteAsync();
    }
}
