using System.IO;

namespace SafarTJ.Application.Common.Helpers;

public static class FileUploadValidator
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };
    private static readonly string[] AllowedMimeTypes = { "image/jpeg", "image/png", "image/webp", "application/pdf" };
    private const long MaxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB

    public static string ValidateAndGenerateName(string fileName, string contentType, long fileLength)
    {
        if (fileLength > MaxFileSizeInBytes)
        {
            throw new ArgumentException("File size exceeds the 5MB limit.");
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException("Invalid file extension.");
        }

        if (!AllowedMimeTypes.Contains(contentType.ToLowerInvariant()))
        {
            throw new ArgumentException("Invalid file MIME type.");
        }

        // Generate safe randomized unique name to prevent traversal attacks
        return $"{Guid.NewGuid()}{extension}";
    }
}
