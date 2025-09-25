using Microsoft.Extensions.Logging;
using MotoRental.Domain.Interfaces.Services;

namespace MotoRental.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly ILogger<LocalFileStorageService> _logger;
    private readonly string _storagePath;

    public LocalFileStorageService(ILogger<LocalFileStorageService> logger)
    {
        _logger = logger;
        _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        
        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task<string> SaveImageAsync(string base64Image, string fileName)
    {
        try
        {
            var imageBytes = Convert.FromBase64String(base64Image);
            var fileExtension = GetFileExtension(base64Image);
            var fullFileName = $"{fileName}.{fileExtension}";
            var filePath = Path.Combine(_storagePath, fullFileName);

            await File.WriteAllBytesAsync(filePath, imageBytes);
            
            _logger.LogInformation("Image saved successfully: {FilePath}", filePath);
            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving image {FileName}", fileName);
            throw;
        }
    }

    public async Task<byte[]?> GetImageAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return null;

            return await File.ReadAllBytesAsync(filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading image {FilePath}", filePath);
            return null;
        }
    }

    public async Task DeleteImageAsync(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath));
                _logger.LogInformation("Image deleted successfully: {FilePath}", filePath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image {FilePath}", filePath);
        }
    }

    public bool IsValidImageFormat(string base64Image)
    {
        try
        {
            var imageBytes = Convert.FromBase64String(base64Image);
            
            // Check PNG signature
            if (imageBytes.Length >= 8 && 
                imageBytes[0] == 0x89 && imageBytes[1] == 0x50 && 
                imageBytes[2] == 0x4E && imageBytes[3] == 0x47)
            {
                return true;
            }

            // Check BMP signature
            if (imageBytes.Length >= 2 && 
                imageBytes[0] == 0x42 && imageBytes[1] == 0x4D)
            {
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    private static string GetFileExtension(string base64Image)
    {
        var imageBytes = Convert.FromBase64String(base64Image);
        
        // Check PNG signature
        if (imageBytes.Length >= 8 && 
            imageBytes[0] == 0x89 && imageBytes[1] == 0x50 && 
            imageBytes[2] == 0x4E && imageBytes[3] == 0x47)
        {
            return "png";
        }

        // Check BMP signature
        if (imageBytes.Length >= 2 && 
            imageBytes[0] == 0x42 && imageBytes[1] == 0x4D)
        {
            return "bmp";
        }

        return "png"; // default
    }
}
