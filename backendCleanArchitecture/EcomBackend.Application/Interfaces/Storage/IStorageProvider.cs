namespace EcomBackend.Application.Interfaces.Storage
{
    /// <summary>
    /// Abstraction for file storage operations.
    /// Implementations can be:
    /// - LocalStorageProvider (for development - stores in wwwroot/uploads)
    /// - AzureBlobStorageProvider (for Azure Blob Storage)
    /// - ExternalServerStorageProvider (for external image server)
    /// </summary>
    public interface IStorageProvider
    {
        /// <summary>
        /// Uploads a file and returns the URL path to access it
        /// </summary>
        /// <param name="fileStream">The file content stream</param>
        /// <param name="fileName">Original file name</param>
        /// <param name="folder">Optional subfolder (e.g., "products", "variants")</param>
        /// <returns>The relative or absolute URL to access the uploaded file</returns>
        Task<string> UploadAsync(Stream fileStream, string fileName, string? folder = null);

        /// <summary>
        /// Deletes a file by its URL path
        /// </summary>
        /// <param name="fileUrl">The URL of the file to delete</param>
        Task<bool> DeleteAsync(string fileUrl);

        /// <summary>
        /// Checks if a file exists
        /// </summary>
        /// <param name="fileUrl">The URL of the file to check</param>
        Task<bool> ExistsAsync(string fileUrl);

        /// <summary>
        /// Gets the full URL for a stored file (for external storage providers)
        /// </summary>
        /// <param name="relativePath">The relative path returned from UploadAsync</param>
        string GetFullUrl(string relativePath);
    }
}
