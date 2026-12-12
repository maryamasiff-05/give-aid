using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace GiveAid.Services
{
    public interface IFileUploadService
    {
        Task<(bool Success, string? FilePath, string? Error)> SaveImageAsync(IFormFile? file, string subfolder);
        void DeleteFileIfLocal(string? relativeUrl);
    }

    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".svg", ".gif" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        public FileUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<(bool Success, string? FilePath, string? Error)> SaveImageAsync(IFormFile? file, string subfolder)
        {
            if (file == null || file.Length == 0)
            {
                return (true, null, null);
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return (false, null, "Image file size must not exceed 5 MB.");
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
            {
                return (false, null, "Only .jpg, .jpeg, .png, .webp, .gif, and .svg image files are allowed.");
            }

            var safeSubfolder = new string(subfolder.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
            if (string.IsNullOrEmpty(safeSubfolder)) safeSubfolder = "misc";

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", safeSubfolder);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploadsFolder, uniqueName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return (true, $"/uploads/{safeSubfolder}/{uniqueName}", null);
        }

        public void DeleteFileIfLocal(string? relativeUrl)
        {
            if (string.IsNullOrWhiteSpace(relativeUrl) || !relativeUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                return;

            var trimmed = relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, trimmed);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
