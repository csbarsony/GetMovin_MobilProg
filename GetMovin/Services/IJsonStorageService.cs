
namespace GetMovin.Services
{
    public interface IJsonStorageService
    {
        Task<bool> DeleteFileAsync(string fileName);
        Task<T> LoadAsync<T>(string fileName) where T : new();
        Task SaveAsync<T>(string fileName, T data);
    }
}