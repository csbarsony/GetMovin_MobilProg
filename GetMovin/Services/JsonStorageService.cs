using System.Text.Json;

namespace GetMovin.Services
{
    public class JsonStorageService : IJsonStorageService
    {
        private readonly string _dataDirectory;

        public JsonStorageService()
        {
            _dataDirectory = FileSystem.AppDataDirectory;
        }

        public async Task<T> LoadAsync<T>(string fileName) where T : new()
        {
            try
            {
                var filePath = Path.Combine(_dataDirectory, fileName);

                if (!File.Exists(filePath))
                {
                    return new T();
                }

                var json = await File.ReadAllTextAsync(filePath);
                return JsonSerializer.Deserialize<T>(json) ?? new T();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading {fileName}: {ex.Message}");
                return new T();
            }
        }

        public async Task SaveAsync<T>(string fileName, T data)
        {
            try
            {
                var filePath = Path.Combine(_dataDirectory, fileName);
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving {fileName}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteFileAsync(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_dataDirectory, fileName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting {fileName}: {ex.Message}");
                return false;
            }
        }
    }
}
