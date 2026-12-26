using EventManagement.Application.DTOs.Eventos;
using EventManagement.Application.DTOs.Usuarios;
using EventManagement.Application.Exceptions;
using EventManagement.Application.Services;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using Moq;

namespace EventManagement.UnitTests;

public class AuthorizationServiceTests
{
    [Fact]
    public async Task UserCannotChangeOwnProfile()
    {
        var unit = new Mock<IUnitOfWork>();
        var users = new Mock<IUsuarioRepository>();
        unit.Setup(value => value.Usuarios).Returns(users.Object);
        users.Setup(repository => repository.GetByIdAsync(17))
            .ReturnsAsync(new Usuario { Id = 17, Nombre = "User", Email = "user@example.test", Activo = true });

        var service = new UsuarioService(unit.Object);
        var exception = await Assert.ThrowsAsync<AppException>(() =>
            service.UpdateAsync(17, new UsuarioUpdateDto { Nombre = "User", IdPerfil = 2 }, 17, isAdmin: false));

        Assert.Equal(403, exception.StatusCode);
        users.Verify(repository => repository.Update(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task NonAdminCannotEditAnotherUsersEvent()
    {
        var unit = new Mock<IUnitOfWork>();
        var events = new Mock<IEventoRepository>();
        unit.Setup(value => value.Eventos).Returns(events.Object);
        events.Setup(repository => repository.GetByIdWithDetailsAsync(11))
            .ReturnsAsync(new Evento { Id = 11, CreatedBy = 42, IsDeleted = false });

        var service = new EventoService(unit.Object);
        var exception = await Assert.ThrowsAsync<AppException>(() =>
            service.UpdateAsync(11, new EventoUpdateDto(), usuarioId: 8, isAdmin: false));

        Assert.Equal(403, exception.StatusCode);
        events.Verify(repository => repository.Update(It.IsAny<Evento>()), Times.Never);
    }
}
