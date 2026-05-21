using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using EventManagement.API.Controllers;
using EventManagement.Application.DTOs.Eventos;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Interfaces;
using EventManagement.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using EventManagement.API.DTOs;

namespace EventManagement.UnitTests;

public class EventosControllerTests
{
    private readonly Mock<IEventoService> _eventoServiceMock;
    private readonly Mock<IEventoVoteService> _eventoVoteServiceMock;
    private readonly Mock<IFileStorageService> _fileStorageServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IEventoImageRepository> _eventoImageRepoMock;
    private readonly EventosController _controller;

    public EventosControllerTests()
    {
        _eventoServiceMock = new Mock<IEventoService>();
        _eventoVoteServiceMock = new Mock<IEventoVoteService>();
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _eventoImageRepoMock = new Mock<IEventoImageRepository>();

        _unitOfWorkMock.Setup(u => u.EventoImages).Returns(_eventoImageRepoMock.Object);

        _controller = new EventosController(_eventoServiceMock.Object, _eventoVoteServiceMock.Object);
    }

    private void SetupUserContext(string userId)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId)
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task UploadImage_ValidFileAndOwner_ReturnsOkWithUrl()
    {
        // Arrange
        var userId = "user123";
        var eventoId = "event456";
        SetupUserContext(userId);

        var fileMock = new Mock<IFormFile>();
        var content = "dummy image content";
        var ms = new MemoryStream();
        var writer = new StreamWriter(ms);
        writer.Write(content);
        writer.Flush();
        ms.Position = 0;

        fileMock.Setup(f => f.OpenReadStream()).Returns(ms);
        fileMock.Setup(f => f.FileName).Returns("image.jpg");
        fileMock.Setup(f => f.Length).Returns(ms.Length);

        var eventoDto = new EventoResponseDto
        {
            Id = eventoId,
            CreatedBy = userId,
            Title = "Event Title"
        };

        _eventoServiceMock.Setup(s => s.GetByIdAsync(eventoId)).ReturnsAsync(eventoDto);
        _fileStorageServiceMock.Setup(s => s.SaveFileAsync(It.IsAny<Stream>(), It.IsAny<string>()))
            .ReturnsAsync("https://pilipoint.com/uploads/image.jpg");

        _eventoImageRepoMock.Setup(r => r.AddAsync(It.IsAny<EventoImage>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var request = new UploadImageRequest { File = fileMock.Object };
        var result = await _controller.UploadImage(eventoId, request, _fileStorageServiceMock.Object, _unitOfWorkMock.Object);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        
        var value = okResult.Value;
        var urlProperty = value.GetType().GetProperty("Url");
        Assert.NotNull(urlProperty);
        var urlValue = urlProperty.GetValue(value) as string;
        Assert.Equal("https://pilipoint.com/uploads/image.jpg", urlValue);
    }

    [Fact]
    public async Task UploadImage_NotOwner_ReturnsForbid()
    {
        // Arrange
        var userId = "user123";
        var otherUserId = "user999";
        var eventoId = "event456";
        SetupUserContext(userId);

        var fileMock = new Mock<IFormFile>();
        var eventoDto = new EventoResponseDto
        {
            Id = eventoId,
            CreatedBy = otherUserId,
            Title = "Event Title"
        };

        _eventoServiceMock.Setup(s => s.GetByIdAsync(eventoId)).ReturnsAsync(eventoDto);

        // Act
        var request = new UploadImageRequest { File = fileMock.Object };
        var result = await _controller.UploadImage(eventoId, request, _fileStorageServiceMock.Object, _unitOfWorkMock.Object);

        // Assert
        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task UploadImage_EventNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = "user123";
        var eventoId = "event456";
        SetupUserContext(userId);

        var fileMock = new Mock<IFormFile>();
        _eventoServiceMock.Setup(s => s.GetByIdAsync(eventoId)).ReturnsAsync((EventoResponseDto)null);

        // Act
        var request = new UploadImageRequest { File = fileMock.Object };
        var result = await _controller.UploadImage(eventoId, request, _fileStorageServiceMock.Object, _unitOfWorkMock.Object);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFoundResult.Value);
    }
}
