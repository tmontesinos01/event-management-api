namespace EventManagement.Domain.Common;

/// <summary>
/// Clase base para todas las entidades del dominio.
/// Usa string (VARCHAR(36)) para almacenar UUIDs generados por la aplicación.
/// </summary>
public abstract class BaseEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
