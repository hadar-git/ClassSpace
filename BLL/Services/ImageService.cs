using Microsoft.AspNetCore.Http;

namespace BLL.Services
{
    public class ImageService : IImageService
    {
        private string folder;

        public ImageService(string folder)
        {
            this.folder = folder;
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            string ext = Path.GetExtension(file.FileName).ToLower();
            string[] allowed = { ".jpg", ".jpeg", ".png", ".webp", ".pdf", ".doc", ".docx" };
            if (!allowed.Contains(ext))
                throw new ArgumentException("מותר להעלות רק תמונה (jpg, png, webp), pdf או word");

            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("הקובץ גדול מדי, מותר עד 5MB");

            string fileName = Guid.NewGuid() + ext;

            using (FileStream stream = File.Create(Path.Combine(folder, fileName)))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }

        public void Delete(string fileName)
        {
            string path = Path.Combine(folder, fileName);
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
