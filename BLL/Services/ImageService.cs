using Microsoft.AspNetCore.Http;

namespace BLL.Services;

public sealed class ImageService : IImageService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private readonly string _folder;

    public ImageService(string folder)
    {
        _folder = Path.GetFullPath(folder);
        Directory.CreateDirectory(_folder);
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (file.Length == 0)
            throw new ArgumentException("The image file is empty.", nameof(file));

        if (file.Length > MaxFileSize)
            throw new ArgumentException("The image file exceeds the 5 MB limit.", nameof(file));

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("Only JPEG, PNG, and WebP images are allowed.", nameof(file));

        extension = extension.ToLowerInvariant();
        var header = new byte[12];
        await using (var source = file.OpenReadStream())
        {
            var bytesRead = await source.ReadAsync(header.AsMemory());
            if (!HasValidSignature(extension, header, bytesRead))
                throw new ArgumentException("The uploaded file is not a valid supported image.", nameof(file));
        }

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(_folder, fileName);

        try
        {
            await using var destination = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await file.CopyToAsync(destination);
            return fileName;
        }
        catch
        {
            Delete(fileName);
            throw;
        }
    }

    public void Delete(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
            return;

        var path = Path.Combine(_folder, fileName);
        if (System.IO.File.Exists(path))
            System.IO.File.Delete(path);
    }

    private static bool HasValidSignature(string extension, byte[] header, int bytesRead)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" => bytesRead >= 3 &&
                header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 &&
                header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".webp" => bytesRead >= 12 &&
                header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
                header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P',
            _ => false
        };
    }
}
