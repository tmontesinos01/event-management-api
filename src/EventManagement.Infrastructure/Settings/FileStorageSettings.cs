namespace EventManagement.Infrastructure.Settings;

public class FileStorageSettings
{
    public string Provider { get; set; } = "Local";
    public string UploadPath { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
}
