using EventManagement.Domain.Common;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Entidad de dominio: Imagen de un Evento.
/// Tabla separada para soportar múltiples imágenes por evento.
/// </summary>
public class EventoImage : BaseEntity
{
    public string EventoId { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    // Navegación
    public Evento Evento { get; set; } = null!;
}
