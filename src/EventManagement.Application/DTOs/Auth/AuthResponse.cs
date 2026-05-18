namespace EventManagement.Application.DTOs.Auth;

/// <summary>
/// DTO de respuesta tras autenticación exitosa.
/// Contiene el token JWT y datos básicos del usuario.
/// </summary>
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
