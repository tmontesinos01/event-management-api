using System.Linq.Expressions;
using EventManagement.Domain.Common;

namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Interfaz genérica del patrón Repository.
/// Define las operaciones CRUD base para cualquier entidad del dominio.
/// Usa string Id (VARCHAR(36) UUID).
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}
