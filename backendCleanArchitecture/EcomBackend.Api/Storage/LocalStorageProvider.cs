using EcomBackend.Application.Interfaces.Storage;

namespace EcomBackend.Api.Storage
{
    /// <summary>
    /// Local file system storage provider for development.
    /// Stores files in wwwroot/uploads/ folder.
    /// 
    /// In the future, you can easily switch to:
    /// - AzureBlobStorageProvider for Azure Blob Storage
    /// - S3StorageProvider for AWS S3
    /// - ExternalServerStorageProvider for a dedicated image server
    /// </summary>
    public class LocalStorageProvider : IStorageProvider
    {
        private readonly IWebHostEnvironment _environment;
        private readonly string _baseUploadPath;
        private readonly string _baseUrl;

        public LocalStorageProvider(IWebHostEnvironment environment)
        {
            _environment = environment;
            _baseUploadPath = Path.Combine(_environment.WebRootPath, "uploads");
            _baseUrl = "/uploads";

            // Ensure uploads directory exists
            if (!Directory.Exists(_baseUploadPath))
            {
                Directory.CreateDirectory(_baseUploadPath);
            }
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, string? folder = null)
        {
            // Generate unique filename to avoid collisions
            var fileExtension = Path.GetExtension(fileName);
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";

            // Determine target folder
            var targetFolder = string.IsNullOrEmpty(folder) 
                ? _baseUploadPath 
                : Path.Combine(_baseUploadPath, folder);

            // Ensure folder exists
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            // Full file path
            var filePath = Path.Combine(targetFolder, uniqueFileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(stream);
            }

            // Return relative URL
            var relativePath = string.IsNullOrEmpty(folder)
                ? $"{_baseUrl}/{uniqueFileName}"
                : $"{_baseUrl}/{folder}/{uniqueFileName}";

            return relativePath;
        }

        public Task<bool> DeleteAsync(string fileUrl)
        {
            try
            {
                // Convert URL to file path
                var relativePath = fileUrl.TrimStart('/');
                var fullPath = Path.Combine(_environment.WebRootPath, relativePath);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return Task.FromResult(true);
                }
                return Task.FromResult(false);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public Task<bool> ExistsAsync(string fileUrl)
        {
            var relativePath = fileUrl.TrimStart('/');
            var fullPath = Path.Combine(_environment.WebRootPath, relativePath);
            return Task.FromResult(File.Exists(fullPath));
        }

        public string GetFullUrl(string relativePath)
        {
            // For local storage, just return the relative path
            // The frontend will resolve it relative to the backend URL
            return relativePath;
        }
    }
}
