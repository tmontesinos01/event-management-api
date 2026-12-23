using EventManagement.Application.DTOs;
using EventManagement.Application.Interfaces;
using EventManagement.Infrastructure.Settings;
using Google;
using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Options;
using System.Net;

namespace EventManagement.Infrastructure.Services;

public sealed class GcsFileStorageService : IFileStorageService
{
    private readonly StorageClient _storage;
    private readonly string _bucket;

    public GcsFileStorageService(StorageClient storage, IOptions<CloudStorageSettings> options)
    {
        _storage = storage;
        _bucket = options.Value.Bucket;
    }

    public async Task<StoredFile> SaveFileAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        if (content == null || (content.CanSeek && content.Length == 0))
            throw new ArgumentException("Archivo no válido.");

        var objectName = $"{Guid.NewGuid():N}{GetExtension(contentType)}";
        await _storage.UploadObjectAsync(_bucket, objectName, contentType, content, cancellationToken: cancellationToken);
        return new StoredFile(GetPublicUrl(objectName), objectName);
    }

    public async Task<bool> DeleteFileAsync(string objectName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(objectName) || Path.GetFileName(objectName) != objectName)
            return false;

        try
        {
            await _storage.DeleteObjectAsync(_bucket, objectName, cancellationToken: cancellationToken);
            return true;
        }
        catch (GoogleApiException ex) when (ex.HttpStatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    public string GetPublicUrl(string objectName)
        => $"https://storage.googleapis.com/{Uri.EscapeDataString(_bucket)}/{Uri.EscapeDataString(objectName)}";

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
