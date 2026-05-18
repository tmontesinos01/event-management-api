using EventManagement.Domain.Common;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Entidad de dominio: Categoría de eventos.
/// Soporta soft delete mediante IsDeleted.
/// </summary>
public class Categoria : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public bool IsDeleted { get; set; } = false;

    // Navegación
    public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
}
