using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Categoria>> GetActiveCategoriesAsync()
    {
        return await _dbSet.Where(c => !c.IsDeleted).ToListAsync();
    }

    public async Task<bool> ExistsByNombreAsync(string nombre)
    {
        return await _dbSet.AnyAsync(c => c.Nombre == nombre && !c.IsDeleted);
    }
}
