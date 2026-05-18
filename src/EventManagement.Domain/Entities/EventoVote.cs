using EventManagement.Domain.Common;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Entidad de dominio: Voto de un usuario a un evento.
/// El Id es compuesto: {eventoId}_{usuarioId}.
/// Un usuario solo puede votar una vez por evento (UNIQUE en evento_id + usuario_id).
/// </summary>
public class EventoVote : BaseEntity
{
    public string EventoId { get; set; } = string.Empty;

    public string UsuarioId { get; set; } = string.Empty;

    public VoteType Type { get; set; }

    // Navegación
    public Evento Evento { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;

    /// <summary>
    /// Genera el Id compuesto a partir de EventoId y UsuarioId.
    /// </summary>
    public void GenerateCompositeId()
    {
        Id = $"{EventoId}_{UsuarioId}";
    }
}

/// <summary>
/// Tipo de voto: like o dislike.
/// </summary>
public enum VoteType
{
    Like,
    Dislike
}
