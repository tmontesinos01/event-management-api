using EventManagement.Domain.Entities;
using EventManagement.Application.DTOs.Auth;

namespace EventManagement.Application.Interfaces;

/// <summary>
/// Puerto (interfaz) del servicio de generación de tokens JWT.
/// La implementación concreta reside en la capa de Infraestructura.
/// </summary>
public interface IJwtTokenService
{
    GeneratedToken GenerateToken(Usuario user);
}
