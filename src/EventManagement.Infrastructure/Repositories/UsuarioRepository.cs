using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

/// <summary>
/// Repositorio específico para la entidad Usuario.
/// </summary>
public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(AppDbContext context) : base(context) { }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _dbSet.Include(u => u.Perfil).FirstOrDefaultAsync(u => u.Email == email && u.Activo);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _dbSet.AnyAsync(u => u.Email == email);
    }

    public Task<int> CountByPerfilAsync(int perfilId)
    {
        return _dbSet.CountAsync(u => u.IdPerfil == perfilId);
    }

    public Task<int> CountActiveByPerfilAsync(int perfilId)
    {
        return _dbSet.CountAsync(u => u.IdPerfil == perfilId && u.Activo);
    }
}
