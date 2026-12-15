using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace NGO.Services;

public sealed class ImageStorage(IWebHostEnvironment environment)
{
    private const long MaximumFileSize = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp"
    };

    private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
    private static readonly byte[] Gif87aSignature = { 0x47, 0x49, 0x46, 0x38, 0x37, 0x61 };
    private static readonly byte[] Gif89aSignature = { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 };
    private static readonly byte[] RiffSignature = { 0x52, 0x49, 0x46, 0x46 };
    private static readonly byte[] WebpSignature = { 0x57, 0x45, 0x42, 0x50 };

    public async Task<string?> SaveAsync(IFormFile? file, ModelStateDictionary modelState, string fieldName, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return null;
        }

        if (file.Length > MaximumFileSize)
        {
            modelState.AddModelError(fieldName, "Image must be 5 MB or smaller.");
            return null;
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension))
        {
            modelState.AddModelError(fieldName, "Upload a JPG, PNG, GIF, or WEBP image.");
            return null;
        }

        var header = new byte[12];
        int headerLength;
        await using (var headerStream = file.OpenReadStream())
        {
            headerLength = await headerStream.ReadAsync(header.AsMemory(), cancellationToken);
        }

        if (!MatchesImageSignature(header, headerLength, extension))
        {
            modelState.AddModelError(fieldName, "The uploaded file is not a valid image of the selected type.");
            return null;
        }

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var assetsDirectory = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "assets");
        Directory.CreateDirectory(assetsDirectory);
        var destination = Path.Combine(assetsDirectory, fileName);

        try
        {
            await using (var input = file.OpenReadStream())
            await using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true))
            {
                await input.CopyToAsync(output, cancellationToken);
            }
        }
        catch
        {
            if (File.Exists(destination))
            {
                File.Delete(destination);
            }
            throw;
        }

        return $"/assets/{fileName}";
    }

    public Task DeleteAsync(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !imagePath.StartsWith("/assets/", StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        var fileName = imagePath["/assets/".Length..];
        if (string.IsNullOrWhiteSpace(fileName) || fileName != Path.GetFileName(fileName))
        {
            return Task.CompletedTask;
        }

        var assetsDirectory = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "assets");
        var filePath = Path.Combine(assetsDirectory, fileName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        return Task.CompletedTask;
    }

    private static bool MatchesImageSignature(byte[] header, int length, string extension)
    {
        var lowerExtension = extension.ToLowerInvariant();

        if (lowerExtension == ".jpg" || lowerExtension == ".jpeg")
        {
            return length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }

        if (lowerExtension == ".png")
        {
            return length >= 8 && header.AsSpan(0, 8).SequenceEqual(PngSignature);
        }

        if (lowerExtension == ".gif")
        {
            return length >= 6
                && (header.AsSpan(0, 6).SequenceEqual(Gif87aSignature)
                    || header.AsSpan(0, 6).SequenceEqual(Gif89aSignature));
        }

        if (lowerExtension == ".webp")
        {
            return length >= 12
                && header.AsSpan(0, 4).SequenceEqual(RiffSignature)
                && header.AsSpan(8, 4).SequenceEqual(WebpSignature);
        }

        return false;
    }
}
