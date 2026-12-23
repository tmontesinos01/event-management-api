using EventManagement.Application.DTOs.Auth;
using EventManagement.Application.Exceptions;
using EventManagement.Application.Interfaces;
using EventManagement.Application.Services;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using Moq;

namespace EventManagement.UnitTests;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IUsuarioRepository> _users = new();
    private readonly Mock<IPerfilRepository> _profiles = new();
    private readonly Mock<IJwtTokenService> _tokens = new();
    private readonly Mock<IPasswordHasher> _passwords = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _unitOfWork.Setup(unit => unit.Usuarios).Returns(_users.Object);
        _unitOfWork.Setup(unit => unit.Perfiles).Returns(_profiles.Object);
        _service = new AuthService(_unitOfWork.Object, _tokens.Object, _passwords.Object);
    }

    [Fact]
    public async Task LoginAsync_ReturnsTokenExpirationAndLoadedRole()
    {
        var expiresAt = DateTime.UtcNow.AddHours(3);
        var profile = new Perfil { Id = 1, Nombre = "Usuario" };
        var user = new Usuario
        {
            Id = 14,
            Email = "user@example.test",
            Nombre = "Test",
            Password = "hashed",
            IdPerfil = profile.Id,
            Activo = true,
            Perfil = profile
        };
        _users.Setup(repository => repository.GetByEmailAsync(user.Email)).ReturnsAsync(user);
        _passwords.Setup(hasher => hasher.Verify("password", "hashed")).Returns(true);
        _tokens.Setup(tokenService => tokenService.GenerateToken(user))
            .Returns(new GeneratedToken("signed-token", expiresAt));

        var result = await _service.LoginAsync(new LoginRequest { Email = user.Email, Password = "password" });

        Assert.Equal("signed-token", result.Token);
        Assert.Equal(expiresAt, result.ExpiresAt);
        Assert.Equal(profile.Nombre, result.Role);
    }

    [Fact]
    public async Task LoginAsync_RejectsInactiveAccount()
    {
        var user = new Usuario
        {
            Id = 5,
            Email = "inactive@example.test",
            Password = "hashed",
            Activo = false,
            Perfil = new Perfil { Id = 1, Nombre = "Usuario" }
        };
        _users.Setup(repository => repository.GetByEmailAsync(user.Email)).ReturnsAsync(user);
        _passwords.Setup(hasher => hasher.Verify("password", "hashed")).Returns(true);

        var exception = await Assert.ThrowsAsync<AppException>(() =>
            _service.LoginAsync(new LoginRequest { Email = user.Email, Password = "password" }));

        Assert.Equal(401, exception.StatusCode);
        _tokens.Verify(tokenService => tokenService.GenerateToken(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_RejectsAccountWithoutProfile()
    {
        var user = new Usuario
        {
            Id = 6,
            Email = "orphan@example.test",
            Password = "hashed",
            Activo = true,
            Perfil = null!
        };
        _users.Setup(repository => repository.GetByEmailAsync(user.Email)).ReturnsAsync(user);
        _passwords.Setup(hasher => hasher.Verify("password", "hashed")).Returns(true);

        var exception = await Assert.ThrowsAsync<AppException>(() =>
            _service.LoginAsync(new LoginRequest { Email = user.Email, Password = "password" }));

        Assert.Equal(401, exception.StatusCode);
    }
}
