using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

public class PerfilRepository : Repository<Perfil>, IPerfilRepository
{
    public PerfilRepository(AppDbContext context) : base(context) { }

    public async Task<bool> ExistsByNombreAsync(string nombre)
    {
        return await _dbSet.AnyAsync(p => p.Nombre == nombre);
    }
    public async Task<Perfil?> GetByNameAsync(string nombre)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Nombre == nombre);
    }
}
