using System.Security.Claims;
using System.Text.Json;
using EventManagement.API.Controllers;
using EventManagement.API.Serialization;
using EventManagement.Application.DTOs.Eventos;
using EventManagement.Application.Exceptions;
using EventManagement.Application.Interfaces;
using EventManagement.Application.Services;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace EventManagement.UnitTests;

public class EventoMediaTests
{
    private const string Url = "/uploads/photo.jpg";

    private readonly Mock<IUnitOfWork> _unit = new();
    private readonly Mock<IEventoRepository> _events = new();
    private readonly Mock<IEventoImageRepository> _images = new();
    private readonly Evento _evento = new()
    {
        Id = 11,
        CreatedBy = 42,
        Images = [new EventoImage { EventoId = 11, Url = Url, MediaKind = "image" }]
    };

    public EventoMediaTests()
    {
        _unit.Setup(unit => unit.Eventos).Returns(_events.Object);
        _unit.Setup(unit => unit.EventoImages).Returns(_images.Object);
        _events.Setup(repository => repository.GetByIdWithDetailsAsync(11)).ReturnsAsync(_evento);
    }

    [Theory]
    [InlineData(42, false)]
    [InlineData(8, true)]
    public async Task OwnerOrAdminCanRemoveMedia(int userId, bool isAdmin)
    {
        var removed = await new EventoService(_unit.Object).RemoveMediaAsync(11, Url, userId, isAdmin);

        Assert.Equal(Url, removed);
        _images.Verify(repository => repository.Remove(_evento.Images.Single()), Times.Once);
        _unit.Verify(unit => unit.SaveChangesAsync(), Times.Once);
    }

    [Theory]
    [InlineData(8, Url, 403)]
    [InlineData(42, "/uploads/other-event.jpg", 404)]
    public async Task RemoveMediaRejectsWithoutDeleting(int userId, string url, int status)
    {
        var exception = await Assert.ThrowsAsync<AppException>(() =>
            new EventoService(_unit.Object).RemoveMediaAsync(11, url, userId, isAdmin: false));

        Assert.Equal(status, exception.StatusCode);
        _images.Verify(repository => repository.Remove(It.IsAny<EventoImage>()), Times.Never);
    }

    [Fact]
    public async Task UpdateKeepsMediaInResponse()
    {
        var categories = new Mock<ICategoriaRepository>();
        categories.Setup(repository => repository.GetByIdAsync(1)).ReturnsAsync(new Categoria { Id = 1 });
        _unit.Setup(unit => unit.Categorias).Returns(categories.Object);

        var result = await new EventoService(_unit.Object)
            .UpdateAsync(11, new EventoUpdateDto { Title = "New", CategoryId = 1 }, 42, isAdmin: false);

        Assert.Equal([Url], result.ImageUrls);
    }

    [Fact]
    public async Task UserWithoutEventsGetsEmptyList()
    {
        _events.Setup(repository => repository.GetByCreatorAsync(5)).ReturnsAsync([]);

        Assert.Empty(await new EventoService(_unit.Object).GetByCreatorAsync(5));
    }

    [Fact]
    public async Task RemoveMediaReturnsOkWhenFileCleanupFails()
    {
        var service = new Mock<IEventoService>();
        service.Setup(value => value.RemoveMediaAsync(11, Url, 42, false)).ReturnsAsync(Url);
        var storage = new Mock<IFileStorageService>();
        storage.Setup(value => value.DeleteFileAsync("photo.jpg", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new IOException());
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "42")], "tests");
        var controller = new EventosController(service.Object, Mock.Of<IEventoVoteService>())
        {
            ControllerContext = new() { HttpContext = new DefaultHttpContext { User = new(identity) } }
        };

        var result = await controller.RemoveMedia(11, Url, storage.Object, Mock.Of<ILogger<EventosController>>());

        Assert.IsType<OkObjectResult>(result);
        storage.Verify(value => value.DeleteFileAsync("photo.jpg", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("2026-12-26T01:57:00")]
    [InlineData("2026-12-26T01:57:00Z")]
    [InlineData("2026-12-25T22:57:00-03:00")]
    public void DatesAreReadAndWrittenAsUtc(string input)
    {
        var options = new JsonSerializerOptions { Converters = { new UtcDateTimeConverter() } };

        var date = JsonSerializer.Deserialize<DateTime?>($"\"{input}\"", options);

        Assert.Equal("\"2026-12-26T01:57:00Z\"", JsonSerializer.Serialize(date, options));
    }
}
