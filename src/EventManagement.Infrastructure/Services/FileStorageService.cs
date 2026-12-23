using EventManagement.Application.Interfaces;
using EventManagement.Application.DTOs;
using EventManagement.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace EventManagement.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly FileStorageSettings _settings;

    public LocalFileStorageService(IOptions<FileStorageSettings> options)
    {
        _settings = options.Value;
    }

    public async Task<StoredFile> SaveFileAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        if (content == null || (content.CanSeek && content.Length == 0))
        {
            throw new ArgumentException("Archivo no válido");
        }

        var directoryPath = _settings.UploadPath;
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var uniqueFileName = $"{Guid.NewGuid():N}{GetExtension(contentType)}";
        var fullPath = Path.Combine(directoryPath, uniqueFileName);

        await using (var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            await content.CopyToAsync(stream, cancellationToken);
        }

        return new StoredFile($"{_settings.BaseUrl.TrimEnd('/')}/{uniqueFileName}", uniqueFileName);
    }

    public Task<bool> DeleteFileAsync(string objectName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(objectName) || Path.GetFileName(objectName) != objectName)
            return Task.FromResult(false);

        var fullPath = Path.Combine(_settings.UploadPath, objectName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public string GetPublicUrl(string objectName)
        => $"{_settings.BaseUrl.TrimEnd('/')}/{Uri.EscapeDataString(objectName)}";

    private static string GetExtension(string contentType) => contentType.ToLowerInvariant() switch
    {
        "image/jpeg" => ".jpg",
        "image/png" => ".png",
        "image/webp" => ".webp",
        "image/gif" => ".gif",
        "audio/mpeg" => ".mp3",
        "audio/mp4" => ".m4a",
        "audio/wav" or "audio/x-wav" => ".wav",
        "audio/ogg" => ".ogg",
        _ => throw new ArgumentException("El tipo de archivo no está permitido.")
    };
}
