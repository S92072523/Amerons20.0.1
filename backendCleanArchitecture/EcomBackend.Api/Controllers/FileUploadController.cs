using EcomBackend.Application.Interfaces.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FileUploadController : ControllerBase
    {
        private readonly IStorageProvider _storageProvider;
        private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };
        private readonly long _maxFileSize = 10 * 1024 * 1024; // 10MB

        public FileUploadController(IStorageProvider storageProvider)
        {
            _storageProvider = storageProvider;
        }

        /// <summary>
        /// Upload a single image file
        /// </summary>
        /// <param name="file">The image file to upload</param>
        /// <param name="folder">Optional folder name (e.g., "products", "variants")</param>
        /// <returns>The URL path to the uploaded image</returns>
        [HttpPost("upload")]
        public async Task<ActionResult<FileUploadResponse>> Upload(IFormFile file, [FromQuery] string? folder = null)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file provided" });
            }

            // Validate file size
            if (file.Length > _maxFileSize)
            {
                return BadRequest(new { error = $"File size exceeds maximum allowed size of {_maxFileSize / 1024 / 1024}MB" });
            }

            // Validate file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedImageExtensions.Contains(extension))
            {
                return BadRequest(new { error = $"File type not allowed. Allowed types: {string.Join(", ", _allowedImageExtensions)}" });
            }

            try
            {
                using var stream = file.OpenReadStream();
                var url = await _storageProvider.UploadAsync(stream, file.FileName, folder);

                return Ok(new FileUploadResponse
                {
                    Url = url,
                    FileName = file.FileName,
                    Size = file.Length,
                    ContentType = file.ContentType
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to upload file", details = ex.Message });
            }
        }

        /// <summary>
        /// Upload multiple image files
        /// </summary>
        /// <param name="files">The image files to upload</param>
        /// <param name="folder">Optional folder name</param>
        /// <returns>List of uploaded file URLs</returns>
        [HttpPost("upload-multiple")]
        public async Task<ActionResult<MultipleFileUploadResponse>> UploadMultiple(List<IFormFile> files, [FromQuery] string? folder = null)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest(new { error = "No files provided" });
            }

            var results = new List<FileUploadResponse>();
            var errors = new List<string>();

            foreach (var file in files)
            {
                // Validate file size
                if (file.Length > _maxFileSize)
                {
                    errors.Add($"{file.FileName}: File size exceeds maximum allowed");
                    continue;
                }

                // Validate file extension
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!_allowedImageExtensions.Contains(extension))
                {
                    errors.Add($"{file.FileName}: File type not allowed");
                    continue;
                }

                try
                {
                    using var stream = file.OpenReadStream();
                    var url = await _storageProvider.UploadAsync(stream, file.FileName, folder);

                    results.Add(new FileUploadResponse
                    {
                        Url = url,
                        FileName = file.FileName,
                        Size = file.Length,
                        ContentType = file.ContentType
                    });
                }
                catch (Exception ex)
                {
                    errors.Add($"{file.FileName}: {ex.Message}");
                }
            }

            return Ok(new MultipleFileUploadResponse
            {
                UploadedFiles = results,
                Errors = errors
            });
        }

        /// <summary>
        /// Delete a file by its URL
        /// </summary>
        /// <param name="url">The URL of the file to delete</param>
        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return BadRequest(new { error = "URL is required" });
            }

            var deleted = await _storageProvider.DeleteAsync(url);

            if (deleted)
            {
                return Ok(new { message = "File deleted successfully" });
            }
            else
            {
                return NotFound(new { error = "File not found or could not be deleted" });
            }
        }
    }

    public class FileUploadResponse
    {
        public string Url { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long Size { get; set; }
        public string ContentType { get; set; } = string.Empty;
    }

    public class MultipleFileUploadResponse
    {
        public List<FileUploadResponse> UploadedFiles { get; set; } = new();
        public List<string> Errors { get; set; } = new();
    }
}
