using EventManagement.Domain.Entities;

namespace EventManagement.Application.Interfaces;

/// <summary>
/// Puerto (interfaz) del servicio de generación de tokens JWT.
/// La implementación concreta reside en la capa de Infraestructura.
/// </summary>
public interface IJwtTokenService
{
    string GenerateToken(Usuario user);
}
