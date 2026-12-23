using System.Security.Claims;
using EventManagement.API.Controllers;
using EventManagement.API.DTOs;
using EventManagement.Application.DTOs;
using EventManagement.Application.DTOs.Eventos;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;

namespace EventManagement.UnitTests;

public class EventosControllerTests
{
    private static readonly byte[] ValidPng =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x00
    ];

    private readonly Mock<IEventoService> _eventoService = new();
    private readonly Mock<IEventoVoteService> _voteService = new();
    private readonly Mock<IFileStorageService> _storageService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IEventoImageRepository> _images = new();
    private readonly EventosController _controller;
    private readonly IOptions<FileStorageSettings> _settings =
        Options.Create(new FileStorageSettings { MaxFileSizeBytes = 5 * 1024 * 1024 });

    public EventosControllerTests()
    {
        _unitOfWork.Setup(unit => unit.EventoImages).Returns(_images.Object);
        _controller = new EventosController(_eventoService.Object, _voteService.Object);
    }

    private void SetupUser(int userId)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
            "tests");
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    private static IFormFile CreateFile(byte[] contents, string contentType, string fileName)
    {
        var file = new Mock<IFormFile>();
        file.SetupGet(item => item.Length).Returns(contents.Length);
        file.SetupGet(item => item.FileName).Returns(fileName);
        file.SetupGet(item => item.ContentType).Returns(contentType);
        file.Setup(item => item.OpenReadStream()).Returns(() => new MemoryStream(contents));
        return file.Object;
    }

    [Fact]
    public async Task UploadImage_ValidImageAndOwner_PersistsMediaAndReturnsUrl()
    {
        const int userId = 123;
        const int eventId = 456;
        SetupUser(userId);
        _eventoService.Setup(service => service.GetByIdAsync(eventId))
            .ReturnsAsync(new EventoResponseDto { Id = eventId, CreatedBy = userId });
        _storageService.Setup(storage => storage.SaveFileAsync(
                It.IsAny<Stream>(), It.IsAny<string>(), "image/png", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredFile("https://storage.googleapis.com/media/events/test.png", "test.png"));
        _images.Setup(repository => repository.AddAsync(It.IsAny<EventoImage>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(unit => unit.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _controller.UploadImage(
            eventId,
            new UploadImageRequest { File = CreateFile(ValidPng, "image/png", "untrusted-name.png") },
            _storageService.Object,
            _unitOfWork.Object,
            _settings);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("https://storage.googleapis.com/media/events/test.png",
            ok.Value!.GetType().GetProperty("Url")!.GetValue(ok.Value));
        _images.Verify(repository => repository.AddAsync(It.Is<EventoImage>(
            image => image.EventoId == eventId && image.MediaKind == "image")), Times.Once);
    }

    [Fact]
    public async Task UploadImage_NonOwner_ReturnsForbidWithoutSaving()
    {
        SetupUser(123);
        _eventoService.Setup(service => service.GetByIdAsync(456))
            .ReturnsAsync(new EventoResponseDto { Id = 456, CreatedBy = 999 });

        var result = await _controller.UploadImage(
            456,
            new UploadImageRequest { File = CreateFile(ValidPng, "image/png", "untrusted-name.png") },
            _storageService.Object,
            _unitOfWork.Object,
            _settings);

        Assert.IsType<ForbidResult>(result);
        _storageService.Verify(storage => storage.SaveFileAsync(
            It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UploadImage_EventNotFound_ReturnsNotFoundAfterNonEmptyFileCheck()
    {
        SetupUser(123);
        _eventoService.Setup(service => service.GetByIdAsync(456))
            .ReturnsAsync((EventoResponseDto?)null);

        var result = await _controller.UploadImage(
            456,
            new UploadImageRequest { File = CreateFile(ValidPng, "image/png", "untrusted-name.png") },
            _storageService.Object,
            _unitOfWork.Object,
            _settings);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UploadImage_MismatchedContentAndMimeType_IsRejected()
    {
        SetupUser(123);
        _eventoService.Setup(service => service.GetByIdAsync(456))
            .ReturnsAsync(new EventoResponseDto { Id = 456, CreatedBy = 123 });

        var result = await _controller.UploadImage(
            456,
            new UploadImageRequest { File = CreateFile([0xFF, 0xD8, 0xFF, 0x00], "image/png", "image.png") },
            _storageService.Object,
            _unitOfWork.Object,
            _settings);

        Assert.IsType<BadRequestObjectResult>(result);
        _storageService.Verify(storage => storage.SaveFileAsync(
            It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UploadImage_DatabaseFailureDeletesUploadedObject()
    {
        SetupUser(123);
        _eventoService.Setup(service => service.GetByIdAsync(456))
            .ReturnsAsync(new EventoResponseDto { Id = 456, CreatedBy = 123 });
        _storageService.Setup(storage => storage.SaveFileAsync(
                It.IsAny<Stream>(), It.IsAny<string>(), "image/png", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredFile("https://storage.googleapis.com/media/test.png", "test.png"));
        _images.Setup(repository => repository.AddAsync(It.IsAny<EventoImage>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(unit => unit.SaveChangesAsync()).ThrowsAsync(new InvalidOperationException());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.UploadImage(
            456,
            new UploadImageRequest { File = CreateFile(ValidPng, "image/png", "image.png") },
            _storageService.Object,
            _unitOfWork.Object,
            _settings));

        _storageService.Verify(storage => storage.DeleteFileAsync("test.png", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UploadMedia_AudioPersistsSeparatelyFromImages()
    {
        SetupUser(123);
        _eventoService.Setup(service => service.GetByIdAsync(456))
            .ReturnsAsync(new EventoResponseDto { Id = 456, CreatedBy = 123 });
        _storageService.Setup(storage => storage.SaveFileAsync(
                It.IsAny<Stream>(), It.IsAny<string>(), "audio/ogg", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StoredFile("https://storage.googleapis.com/media/test.ogg", "test.ogg"));
        _images.Setup(repository => repository.AddAsync(It.IsAny<EventoImage>())).Returns(Task.CompletedTask);
        _unitOfWork.Setup(unit => unit.SaveChangesAsync()).ReturnsAsync(1);

        var audioBytes = System.Text.Encoding.ASCII.GetBytes("OggS\u0000\u0002");
        var result = await _controller.UploadImage(
            456,
            new UploadImageRequest { File = CreateFile(audioBytes, "audio/ogg", "voice.ogg") },
            _storageService.Object,
            _unitOfWork.Object,
            _settings);

        Assert.IsType<OkObjectResult>(result);
        _images.Verify(repository => repository.AddAsync(It.Is<EventoImage>(
            media => media.MediaKind == "audio")), Times.Once);
    }
}
