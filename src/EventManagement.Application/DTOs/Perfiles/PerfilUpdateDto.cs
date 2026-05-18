using System.ComponentModel.DataAnnotations;

namespace EventManagement.Application.DTOs.Perfiles;

public class PerfilUpdateDto
{
    [Required(ErrorMessage = "El nombre del perfil es requerido.")]
    [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}
