namespace EventManagement.Application.DTOs.Usuarios;

public class UsuarioResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int? IdPerfil { get; set; }
    public bool Activo { get; set; }
    public bool IsLike { get; set; }
    public bool GiveLike { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
