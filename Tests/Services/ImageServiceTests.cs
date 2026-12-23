using BLL.Services;
using Microsoft.AspNetCore.Http;

namespace Tests.Services;

public class ImageServiceTests : IDisposable
{
    private const int MaxFileSize = 5 * 1024 * 1024;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly ImageService _service;

    public ImageServiceTests()
    {
        _service = new ImageService(_folder);
    }

    [Fact]
    public async Task SaveAsync_CreatesImageWithGeneratedName()
    {
        var imageContent = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0 };
        using var imageStream = new MemoryStream(imageContent);
        var imageFile = new FormFile(imageStream, 0, imageContent.Length, "ImageFile", "original.png");

        var fileName = await _service.SaveAsync(imageFile);

        Assert.Matches("^[a-f0-9]{32}\\.png$", fileName);
        Assert.Equal(imageContent, await File.ReadAllBytesAsync(Path.Combine(_folder, fileName)));
    }

    [Fact]
    public async Task SaveAsync_RejectsUnsupportedExtension()
    {
        using var imageStream = new MemoryStream(new byte[] { 1, 2, 3 });
        var imageFile = new FormFile(imageStream, 0, imageStream.Length, "ImageFile", "image.txt");

        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(imageFile));
    }

    [Fact]
    public async Task SaveAsync_RejectsUnsupportedContent()
    {
        using var imageStream = new MemoryStream(new byte[] { 1, 2, 3 });
        var imageFile = new FormFile(imageStream, 0, imageStream.Length, "ImageFile", "image.png");

        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(imageFile));
    }

    [Fact]
    public async Task SaveAsync_RejectsFilesOverTheSizeLimit()
    {
        using var imageStream = new MemoryStream(new byte[] { 0x89 });
        var imageFile = new FormFile(imageStream, 0, MaxFileSize + 1, "ImageFile", "large.png");

        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(imageFile));
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }
}
