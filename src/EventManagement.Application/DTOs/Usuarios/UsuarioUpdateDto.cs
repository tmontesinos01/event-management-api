using System.ComponentModel.DataAnnotations;

namespace EventManagement.Application.DTOs.Usuarios;

public class UsuarioUpdateDto
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    public string Nombre { get; set; } = string.Empty;

    // Aquí podríamos permitir actualizar el perfil, IsLike, GiveLike, etc.
    public string? IdPerfil { get; set; }

    public bool? IsLike { get; set; }
    
    public bool? GiveLike { get; set; }
}
