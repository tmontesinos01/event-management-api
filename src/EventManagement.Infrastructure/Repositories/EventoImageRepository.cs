using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

public class EventoImageRepository : Repository<EventoImage>, IEventoImageRepository
{
    public EventoImageRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<EventoImage>> GetByEventoIdAsync(int eventoId)
    {
        return await _dbSet.Where(ei => ei.EventoId.Equals(eventoId)).ToListAsync();
    }
}
