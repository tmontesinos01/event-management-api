using EventManagement.Domain.Common;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Media persistente asociada a un evento.
/// </summary>
public class EventoImage : BaseEntity
{
    public int EventoId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string MediaKind { get; set; } = "image";

    // Navegación
    public Evento Evento { get; set; } = null!;
}
