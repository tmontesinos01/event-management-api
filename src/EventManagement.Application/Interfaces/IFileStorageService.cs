namespace EventManagement.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream content, string fileName);
    bool DeleteFile(string fileUrl);
}
