using EventManagement.Domain.Common;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Entidad de dominio: Evento.
/// Entidad principal del sistema. Contiene geolocalización, fechas,
/// contadores de likes/dislikes y relaciones con categorías e imágenes.
/// </summary>
public class Evento : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public string CategoryId { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Schema.ForeignKey("Creator")]
    public string? CreatorId { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string? Address { get; set; }

    public int Likes { get; set; } = 0;

    public int Dislikes { get; set; } = 0;

    public DateTime DateFrom { get; set; }

    public DateTime DateTo { get; set; }

    public bool IsDeleted { get; set; } = false;

    // Navegación
    public Usuario Creator { get; set; } = null!;
    public Categoria Category { get; set; } = null!;
    public ICollection<EventoImage> Images { get; set; } = new List<EventoImage>();
    public ICollection<EventoVote> Votes { get; set; } = new List<EventoVote>();
}
