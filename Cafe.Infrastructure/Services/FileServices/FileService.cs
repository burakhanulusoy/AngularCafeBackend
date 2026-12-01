using Cafe.Application.Contracts.Infrastructure;
using Cafe.Domain.Entities.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Cafe.Infrastructure.Services.FileServices
{
    public class FileService(IWebHostEnvironment env) : IFileService
    {
        public async Task<string> UploadImageAsync<TEntity>(IFormFile file, CancellationToken cancellationToken = default)
            where TEntity : BaseEntity
        {
            // Entity adını klasör adı yapıyoruz: Product → "product"
            var folderName = typeof(TEntity).Name.ToLower();

            // Kayıt yapılacak tam yol: .../wwwroot/images/product
            var folderPath = Path.Combine(env.WebRootPath, "images", folderName);

            // Klasör yoksa oluşturur, varsa bir şey yapmaz
            Directory.CreateDirectory(folderPath);

            // Aynı isimli dosyalar çakışmasın diye rastgele isim veriyoruz: 3fa85f64-....jpg
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            // Dosyanın diskteki tam yolu
            var filePath = Path.Combine(folderPath, fileName);

            // Dosyayı diske yazıyoruz
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream, cancellationToken);

            // Veritabanına kaydedilecek adres: /images/product/3fa85f64-....jpg
            return $"/images/{folderName}/{fileName}";
        }

        public void DeleteImage(string? imagePath)
        {
            // Fotoğraf yoksa silinecek bir şey de yok
            if (string.IsNullOrEmpty(imagePath))
                return;

            // "/images/product/abc.jpg" → ".../wwwroot/images/product/abc.jpg"
            var fullPath = Path.Combine(env.WebRootPath, imagePath.TrimStart('/'));

            // Dosya diskte varsa sil
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}