using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Repositories;

/// <summary>
/// Implementación del patrón Unit of Work.
/// Agrupa todos los repositorios y garantiza que los cambios
/// se persisten en una única transacción atómica.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    private IPerfilRepository? _perfiles;
    private IUsuarioRepository? _usuarios;
    private ICategoriaRepository? _categorias;
    private IEventoRepository? _eventos;
    private IEventoImageRepository? _eventoImages;
    private IEventoVoteRepository? _eventoVotes;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IPerfilRepository Perfiles => _perfiles ??= new PerfilRepository(_context);
    public IUsuarioRepository Usuarios => _usuarios ??= new UsuarioRepository(_context);
    public ICategoriaRepository Categorias => _categorias ??= new CategoriaRepository(_context);
    public IEventoRepository Eventos => _eventos ??= new EventoRepository(_context);
    public IEventoImageRepository EventoImages => _eventoImages ??= new EventoImageRepository(_context);
    public IEventoVoteRepository EventoVotes => _eventoVotes ??= new EventoVoteRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            _context.ChangeTracker.Clear();
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            await operation();
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        });
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
