using EventManagement.Domain.Common;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Entidad de dominio: Usuario del sistema.
/// Relacionado con un Perfil. Gestiona autenticación y preferencias de likes.
/// </summary>
public class Usuario : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string IdPerfil { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Schema.ForeignKey("Perfil")]
    public string PerfilId { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    /// <summary>
    /// Indica si el usuario puede recibir likes.
    /// </summary>
    public bool IsLike { get; set; } = false;

    /// <summary>
    /// Indica si el usuario puede dar likes.
    /// </summary>
    public bool GiveLike { get; set; } = false;

    // Navegación
    public Perfil Perfil { get; set; } = null!;
    public ICollection<Evento> EventosCreados { get; set; } = new List<Evento>();
    public ICollection<EventoVote> Votos { get; set; } = new List<EventoVote>();
}
