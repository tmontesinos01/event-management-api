using EventManagement.Application.DTOs.Auth;
using EventManagement.Application.Exceptions;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;

namespace EventManagement.Application.Services;

/// <summary>
/// Implementación de los casos de uso de Autenticación.
/// Gestiona registro de usuarios y generación de tokens JWT.
/// Usa IPasswordHasher para desacoplar la implementación de hashing.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Validar que el email no esté registrado
        if (await _unitOfWork.Usuarios.ExistsByEmailAsync(request.Email))
            throw AppException.Conflict($"El email '{request.Email}' ya está registrado.");

        var user = new Usuario
        {
            Id = Guid.NewGuid().ToString(),
            Nombre = request.FullName,
            Email = request.Email.ToLowerInvariant(),
            Password = _passwordHasher.Hash(request.Password),
            IdPerfil = "User", // Aquí habría que asignar un Perfil real si es relación foránea
            PerfilId = "User", // Satisfy the database foreign key constraint
            CreatedAt = DateTime.UtcNow,
            Activo = true
        };

        await _unitOfWork.Usuarios.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var token = _jwtTokenService.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            Email = user.Email,
            FullName = user.Nombre,
            Role = user.IdPerfil,
            ExpiresAt = DateTime.UtcNow.AddHours(24)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _unitOfWork.Usuarios.GetByEmailAsync(request.Email.ToLowerInvariant())
            ?? throw AppException.Unauthorized();

        // Verificar la contraseña usando la abstracción
        if (!_passwordHasher.Verify(request.Password, user.Password))
            throw AppException.Unauthorized();

        if (!user.Activo)
            throw AppException.Unauthorized("La cuenta está desactivada.");

        var token = _jwtTokenService.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            Email = user.Email,
            FullName = user.Nombre,
            Role = user.IdPerfil,
            ExpiresAt = DateTime.UtcNow.AddHours(24)
        };
    }
}
