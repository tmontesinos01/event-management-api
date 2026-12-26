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
        return await _dbSet
            .Include(evento => evento.Images)
            .Where(evento => !evento.IsDeleted)
            .ToListAsync();
    }

    public async Task<IEnumerable<Evento>> GetByCategoryAsync(int categoryId)
    {
        return await _dbSet.Where(e => e.CategoryId.Equals(categoryId) && !e.IsDeleted).ToListAsync();
    }

    public async Task<IEnumerable<Evento>> GetByCreatorAsync(int usuarioId)
    {
        return await _dbSet
            .Include(e => e.Images)
            .Where(e => e.CreatedBy.Equals(usuarioId) && !e.IsDeleted)
            .ToListAsync();
    }

    public async Task<Evento?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(e => e.Category)
            .Include(e => e.Images)
            .FirstOrDefaultAsync(e => e.Id.Equals(id) && !e.IsDeleted);
    }

    public Task<Evento?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbSet
            .FromSqlInterpolated($"SELECT * FROM `Eventos` WHERE `Id` = {id} FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Evento>> GetAllForUpdateAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FromSqlRaw("SELECT * FROM `Eventos` FOR UPDATE")
            .ToListAsync(cancellationToken);
    }
}
