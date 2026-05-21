using EventManagement.Application.Interfaces;
using EventManagement.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace EventManagement.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly FileStorageSettings _settings;

    public FileStorageService(IOptions<FileStorageSettings> options)
    {
        _settings = options.Value;
    }

    public async Task<string> SaveFileAsync(Stream content, string fileName)
    {
        if (content == null || content.Length == 0)
        {
            throw new ArgumentException("Archivo no válido");
        }

        var directoryPath = _settings.UploadPath;
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var fullPath = Path.Combine(directoryPath, uniqueFileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await content.CopyToAsync(stream);
        }

        return $"{_settings.BaseUrl.TrimEnd('/')}/{uniqueFileName}";
    }

    public bool DeleteFile(string fileUrl)
    {
        if (string.IsNullOrEmpty(fileUrl)) return false;

        var fileName = Path.GetFileName(fileUrl);
        var fullPath = Path.Combine(_settings.UploadPath, fileName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return true;
        }

        return false;
    }
}
