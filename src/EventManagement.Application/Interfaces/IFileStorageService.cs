using EventManagement.Application.DTOs;

namespace EventManagement.Application.Interfaces;

public interface IFileStorageService
{
    Task<StoredFile> SaveFileAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task<bool> DeleteFileAsync(string objectName, CancellationToken cancellationToken = default);
    string GetPublicUrl(string objectName);
}
