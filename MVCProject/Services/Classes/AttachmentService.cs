using MVCProject.Services.Interfaces;
using System.Net.Mime;

namespace MVCProject.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".pdf" };
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _env = environment;
        }

        public bool Delete(string fileName, string folderName)
        {
            if(string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
            {
                return false;
            }
            try
            {
                var folderPath = Path.Combine(_env.ContentRootPath, folderName);
                var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));
                if(!File.Exists(fullPath))
                {
                    return false;
                }
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete file: {fileName}");
                return false;
            }
        }

        public (Stream stream, ContentType contenttype)? GetFile(string fileName, string folderName)
        {
            if(string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
            {
                _logger.LogWarning("File name or folder name is null or empty.");
                return null;
            }
            var folderPath = Path.Combine(_env.ContentRootPath, folderName);
            var fullPath = Path.Combine(folderPath, Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => new ContentType("image/jpeg"),
                ".png" => new ContentType("image/png"),
                _ => new ContentType("application/octet-stream")
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read , FileShare.Read);
            return (stream, contentType);




        }





        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead) return null!;
            if (fileStream.Length == 0) return null!;


            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"File size exceeds the maximum limit of {MaxFileSize} bytes.");
                return null!;

            }
            var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(fileExtension) || !AllowedExtensions.Contains(fileExtension))
            {
                _logger.LogWarning($"File extension '{fileExtension}' is not allowed.");
                return null!;
            }
            var uploadFolder = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadFolder);

            var storedFileName = $"{Guid.NewGuid()}{fileExtension}";

            var filePath = Path.Combine(uploadFolder, storedFileName);

            try
            {
               await using (var fileStreamToWrite = new FileStream(filePath, FileMode.Create ,FileAccess.Write, FileShare.None))
                {
                   await fileStream.CopyToAsync(fileStreamToWrite, ct);
                }
                return await Task.FromResult(storedFileName);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while uploading the file.");
                return null!;

            }
        }
    }
}
