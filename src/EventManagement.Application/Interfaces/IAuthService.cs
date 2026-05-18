using EventManagement.Application.DTOs.Auth;

namespace EventManagement.Application.Interfaces;

/// <summary>
/// Puerto (interfaz) del servicio de Autenticación.
/// Define los casos de uso de registro e inicio de sesión.
/// </summary>
public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
}
