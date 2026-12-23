using System.Text;
using EventManagement.Infrastructure.Services;
using EventManagement.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace EventManagement.UnitTests;

public class FileStorageServiceTests
{
    [Fact]
    public async Task SaveFileAsync_UsesGeneratedNameAndCanDeleteObject()
    {
        var path = Path.Combine(Path.GetTempPath(), $"event-api-tests-{Guid.NewGuid():N}");
        var service = new LocalFileStorageService(Options.Create(new FileStorageSettings
        {
            UploadPath = path,
            BaseUrl = "/uploads"
        }));

        try
        {
            await using var content = new MemoryStream(Encoding.UTF8.GetBytes("not validated by storage"));
            var saved = await service.SaveFileAsync(content, "../../untrusted.png", "image/png");
            var storedPath = Path.Combine(path, saved.ObjectName);

            Assert.StartsWith("/uploads/", saved.Url);
            Assert.EndsWith(".png", saved.ObjectName);
            Assert.True(File.Exists(storedPath));
            Assert.True(await service.DeleteFileAsync(saved.ObjectName));
            Assert.False(File.Exists(storedPath));
        }
        finally
        {
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
    }

    [Fact]
    public async Task SaveFileAsync_EmptyContentThrows()
    {
        var service = new LocalFileStorageService(Options.Create(new FileStorageSettings
        {
            UploadPath = Path.Combine(Path.GetTempPath(), $"event-api-tests-{Guid.NewGuid():N}"),
            BaseUrl = "/uploads"
        }));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SaveFileAsync(new MemoryStream(), "test.png", "image/png"));
    }

    [Fact]
    public async Task DeleteFileAsync_RejectsPathTraversal()
    {
        var service = new LocalFileStorageService(Options.Create(new FileStorageSettings
        {
            UploadPath = Path.GetTempPath(),
            BaseUrl = "/uploads"
        }));

        Assert.False(await service.DeleteFileAsync("../outside"));
    }
}
