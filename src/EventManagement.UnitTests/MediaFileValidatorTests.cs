using System.Text;
using EventManagement.API.Services;

namespace EventManagement.UnitTests;

public class MediaFileValidatorTests
{
    [Fact]
    public async Task ValidateAsync_AcceptsMatchingPngSignature()
    {
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x00];
        await using var content = new MemoryStream(png);

        var result = await MediaFileValidator.ValidateAsync(content, "image/png", 1024);

        Assert.Equal("image", result.Kind);
        Assert.Equal(0, content.Position);
    }

    [Fact]
    public async Task ValidateAsync_AcceptsAudioSignature()
    {
        await using var content = new MemoryStream(Encoding.ASCII.GetBytes("OggS\u0000\u0002"));

        var result = await MediaFileValidator.ValidateAsync(content, "audio/ogg", 1024);

        Assert.Equal("audio", result.Kind);
    }

    [Fact]
    public async Task ValidateAsync_RejectsMismatchedSignature()
    {
        await using var content = new MemoryStream([0xFF, 0xD8, 0xFF, 0x00]);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            MediaFileValidator.ValidateAsync(content, "image/png", 1024));
    }

    [Fact]
    public async Task ValidateAsync_RejectsUnsupportedContentType()
    {
        await using var content = new MemoryStream(Encoding.UTF8.GetBytes("<svg/>"));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            MediaFileValidator.ValidateAsync(content, "image/svg+xml", 1024));
    }
}
