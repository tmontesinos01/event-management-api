namespace EventManagement.Domain.Interfaces;

/// <summary>
/// Patrón Unit of Work.
/// Coordina la persistencia de cambios de múltiples repositorios
/// en una única transacción atómica.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IPerfilRepository Perfiles { get; }
    IUsuarioRepository Usuarios { get; }
    ICategoriaRepository Categorias { get; }
    IEventoRepository Eventos { get; }
    IEventoImageRepository EventoImages { get; }
    IEventoVoteRepository EventoVotes { get; }

    Task<int> SaveChangesAsync();
    Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default);
}
