using EventManagement.Domain.Common;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Entidad de dominio: Perfil de usuario.
/// Define el rol o tipo de usuario en el sistema.
/// </summary>
public class Perfil : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    // Navegación
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
