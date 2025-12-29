using Microsoft.Extensions.Logging;

namespace advice.core.DAL
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FileService> _logger;  // Add this field

        public FileService(IWebHostEnvironment env, ILogger<FileService> logger)
        {
            _env = env;
            _logger = logger;  // Assign injected logger
        }

        public async Task<string> SaveAsync(IFormFile file, string folder)
        {
            var uploads = Path.Combine(_env.WebRootPath, folder);
            Directory.CreateDirectory(uploads);

            // Use the injected logger instance
            _logger.LogInformation("Uploading file: {FileName}, ContentType: {ContentType}", file.FileName, file.ContentType);

            var extension = Path.GetExtension(file.FileName);

            if (string.IsNullOrEmpty(extension))
            {
                extension = file.ContentType switch
                {
                    "application/pdf" => ".pdf",
                    "image/jpeg" => ".jpg",
                    "image/png" => ".png",
                    _ => ""
                };
            }

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(uploads, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }
    }
}
