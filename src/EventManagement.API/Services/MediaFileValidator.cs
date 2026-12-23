namespace EventManagement.API.Services;

public sealed record ValidatedMedia(string Kind, string ContentType);

public static class MediaFileValidator
{
    private static readonly IReadOnlyDictionary<string, (string Kind, Func<byte[], bool> Signature)> AllowedTypes =
        new Dictionary<string, (string, Func<byte[], bool>)>(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ("image", bytes => bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF),
            ["image/png"] = ("image", bytes => bytes.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })),
            ["image/webp"] = ("image", bytes => bytes.Length >= 12 && HasAscii(bytes, 0, "RIFF") && HasAscii(bytes, 8, "WEBP")),
            ["image/gif"] = ("image", bytes => HasAscii(bytes, 0, "GIF87a") || HasAscii(bytes, 0, "GIF89a")),
            ["audio/mpeg"] = ("audio", bytes => HasAscii(bytes, 0, "ID3") ||
                (bytes.Length >= 2 && bytes[0] == 0xFF && (bytes[1] & 0xE0) == 0xE0 && (bytes[1] & 0x06) != 0)),
            ["audio/mp4"] = ("audio", bytes => bytes.Length >= 8 && HasAscii(bytes, 4, "ftyp")),
            ["audio/wav"] = ("audio", bytes => bytes.Length >= 12 && HasAscii(bytes, 0, "RIFF") && HasAscii(bytes, 8, "WAVE")),
            ["audio/x-wav"] = ("audio", bytes => bytes.Length >= 12 && HasAscii(bytes, 0, "RIFF") && HasAscii(bytes, 8, "WAVE")),
            ["audio/ogg"] = ("audio", bytes => HasAscii(bytes, 0, "OggS"))
        };

    public static async Task<ValidatedMedia> ValidateAsync(Stream content, string contentType, long maxBytes, CancellationToken cancellationToken = default)
    {
        var normalizedType = contentType.Split(';', 2)[0].Trim();
        if (!AllowedTypes.TryGetValue(normalizedType, out var mediaType))
            throw new ArgumentException("El tipo de archivo no está permitido.");

        if (!content.CanSeek)
            throw new ArgumentException("No se pudo validar el contenido del archivo.");

        var originalPosition = content.Position;
        var header = new byte[12];
        var count = 0;
        while (count < header.Length)
        {
            var read = await content.ReadAsync(header.AsMemory(count), cancellationToken);
            if (read == 0) break;
            count += read;
        }
        content.Position = originalPosition;

        if (!mediaType.Signature(header.AsSpan(0, count).ToArray()))
            throw new ArgumentException("El contenido no coincide con el formato declarado.");

        return new ValidatedMedia(mediaType.Kind, normalizedType);
    }

    private static bool HasAscii(byte[] bytes, int offset, string value)
    {
        if (bytes.Length < offset + value.Length) return false;
        for (var index = 0; index < value.Length; index++)
        {
            if (bytes[offset + index] != (byte)value[index]) return false;
        }
        return true;
    }
}
