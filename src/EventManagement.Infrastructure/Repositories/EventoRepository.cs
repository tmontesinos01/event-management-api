using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

public class EventoRepository : Repository<Evento>, IEventoRepository
{
    public EventoRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Evento>> GetActiveEventosAsync()
    {
        return await _dbSet.Where(e => !e.IsDeleted).ToListAsync();
    }

    public async Task<IEnumerable<Evento>> GetByCategoryAsync(string categoryId)
    {
        return await _dbSet.Where(e => e.CategoryId == categoryId && !e.IsDeleted).ToListAsync();
    }

    public async Task<IEnumerable<Evento>> GetByCreatorAsync(string usuarioId)
    {
        return await _dbSet.Where(e => e.CreatedBy == usuarioId && !e.IsDeleted).ToListAsync();
    }

    public async Task<Evento?> GetByIdWithDetailsAsync(string id)
    {
        return await _dbSet
            .Include(e => e.Category)
            .Include(e => e.Images)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
    }
}
