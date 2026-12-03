using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace FoodRescue.web.Services
{
    public interface IImageService
    {
        Task<(bool Success, string? Error, string? Url)> SaveAsync(IFormFile file);
        void Delete(string? url);
    }

    public class ImageService : IImageService
    {
        private const long MaxBytes = 2 * 1024 * 1024;
        private readonly IWebHostEnvironment _env;

        public ImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        private string UploadFolder => Path.Combine(_env.WebRootPath, "uploads");

        public async Task<(bool Success, string? Error, string? Url)> SaveAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return (false, "No file selected.", null);
            if (file.Length > MaxBytes)
                return (false, "The image must be 2 MB or less.", null);

            var header = new byte[12];
            int read;
            await using (var s = file.OpenReadStream())
            {
                read = await s.ReadAsync(header, 0, header.Length);
            }
            if (read < 12)
                return (false, "This file is not a valid image.", null);

            string? ext = DetectExtension(header);
            if (ext == null)
                return (false, "Only JPG, PNG or WEBP images are allowed.", null);

            Directory.CreateDirectory(UploadFolder);
            var fileName = Guid.NewGuid().ToString("N") + ext;
            var fullPath = Path.Combine(UploadFolder, fileName);

            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }

            return (true, null, "/uploads/" + fileName);
        }

        public void Delete(string? url)
        {
            if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("/uploads/"))
                return;

            // GetFileName strips any folder part, so the path cannot escape /uploads.
            var fullPath = Path.Combine(UploadFolder, Path.GetFileName(url));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        private static string? DetectExtension(byte[] h)
        {
            // JPEG: FF D8 FF
            if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47
                && h[4] == 0x0D && h[5] == 0x0A && h[6] == 0x1A && h[7] == 0x0A) return ".png";

            // WEBP: "RIFF" at bytes 0-3 and "WEBP" at bytes 8-11
            if (h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
                && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50) return ".webp";

            return null;
        }
    }
}c