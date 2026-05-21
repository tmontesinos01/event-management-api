using EventManagement.Infrastructure.Services;
using EventManagement.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Moq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EventManagement.UnitTests;

public class FileStorageServiceTests
{
    private readonly string _testUploadPath;
    private readonly string _testBaseUrl;
    private readonly Mock<IOptions<FileStorageSettings>> _optionsMock;

    public FileStorageServiceTests()
    {
        _testUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "test_uploads");
        _testBaseUrl = "https://pilipoint.com/uploads";

        var settings = new FileStorageSettings
        {
            UploadPath = _testUploadPath,
            BaseUrl = _testBaseUrl
        };

        _optionsMock = new Mock<IOptions<FileStorageSettings>>();
        _optionsMock.Setup(o => o.Value).Returns(settings);
    }

    [Fact]
    public async Task SaveFileAsync_ValidFile_SavesToDiskAndReturnsUrl()
    {
        // Arrange
        var service = new FileStorageService(_optionsMock.Object);
        var content = "dummy image content";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        var fileName = "test.png";

        // Act
        var resultUrl = await service.SaveFileAsync(stream, fileName);

        // Assert
        Assert.NotNull(resultUrl);
        Assert.StartsWith(_testBaseUrl, resultUrl);

        var savedFileName = Path.GetFileName(resultUrl);
        var savedFilePath = Path.Combine(_testUploadPath, savedFileName);

        Assert.True(File.Exists(savedFilePath));

        // Clean up
        if (File.Exists(savedFilePath))
        {
            File.Delete(savedFilePath);
        }
        if (Directory.Exists(_testUploadPath))
        {
            Directory.Delete(_testUploadPath, true);
        }
    }

    [Fact]
    public async Task SaveFileAsync_NullOrEmptyStream_ThrowsArgumentException()
    {
        // Arrange
        var service = new FileStorageService(_optionsMock.Object);
        Stream nullStream = null;
        var emptyStream = new MemoryStream();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveFileAsync(nullStream, "test.png"));
        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveFileAsync(emptyStream, "test.png"));
    }

    [Fact]
    public void DeleteFile_ExistingFile_DeletesAndReturnsTrue()
    {
        // Arrange
        var service = new FileStorageService(_optionsMock.Object);
        Directory.CreateDirectory(_testUploadPath);
        var testFilePath = Path.Combine(_testUploadPath, "delete_me.png");
        File.WriteAllText(testFilePath, "temp");

        var fileUrl = $"{_testBaseUrl}/delete_me.png";

        // Act
        var deleteResult = service.DeleteFile(fileUrl);

        // Assert
        Assert.True(deleteResult);
        Assert.False(File.Exists(testFilePath));

        // Clean up
        if (Directory.Exists(_testUploadPath))
        {
            Directory.Delete(_testUploadPath, true);
        }
    }
}
