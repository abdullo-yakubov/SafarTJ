using Microsoft.Extensions.Logging;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Infrastructure.Services;

// MOCK IMPLEMENTATION — replace with real S3-compatible client
public class LocalFileStorageService : IFileStorageService
{
    private readonly ILogger<LocalFileStorageService> _logger;
    private readonly string _basePath;

    public LocalFileStorageService(ILogger<LocalFileStorageService> logger)
    {
        _logger = logger;
        _basePath = Path.Combine(Path.GetTempPath(), "safartj-uploads");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, string folder, CancellationToken ct = default)
    {
        var dir = Path.Combine(_basePath, folder);
        Directory.CreateDirectory(dir);
        var unique = $"{Guid.NewGuid()}-{fileName}";
        var path = Path.Combine(dir, unique);
        await using var fs = File.Create(path);
        await fileStream.CopyToAsync(fs, ct);
        var url = $"/local-uploads/{folder}/{unique}";
        _logger.LogInformation("[STORAGE MOCK] Saved file to {Path}, returning URL {Url}", path, url);
        return url;
    }

    public Task DeleteAsync(string url, CancellationToken ct = default)
    {
        _logger.LogInformation("[STORAGE MOCK] Delete file at {Url}", url);
        return Task.CompletedTask;
    }
}
