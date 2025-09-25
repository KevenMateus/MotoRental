namespace MotoRental.Domain.Interfaces.Services;

public interface IFileStorageService
{
    Task<string> SaveImageAsync(string base64Image, string fileName);
    Task<byte[]?> GetImageAsync(string filePath);
    Task DeleteImageAsync(string filePath);
    bool IsValidImageFormat(string base64Image);
}
