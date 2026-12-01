using Cafe.Application.Features.Commands.ProductCommands;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Validators.ProductValidators
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        public UpdateProductValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Geçerli bir ürün seçilmelidir.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ürün adý boþ olamaz.")
                .MinimumLength(2).WithMessage("Ürün adý en az 2 karakter olmalýdýr.")
                .MaximumLength(100).WithMessage("Ürün adý en fazla 100 karakter olabilir.");

            RuleFor(x => x.Price)
                .NotNull().WithMessage("Fiyat boþ olamaz.")
                .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalýdýr.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Açýklama en fazla 500 karakter olabilir.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Kategori seçilmelidir.");

            // Fotoðraf sadece gönderildiyse kontrol edilir
            When(x => x.ImageFile is not null, () =>
            {
                RuleFor(x => x.ImageFile)
                    .Must(BeValidImage).WithMessage("Sadece jpg, jpeg, png ve webp dosyalarý yüklenebilir.")
                    .Must(f => f!.Length <= 5 * 1024 * 1024).WithMessage("Resim en fazla 5 MB olabilir.");
            });
        }

        private static bool BeValidImage(IFormFile? file)
        {
            if (file is null) return false;
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return AllowedExtensions.Contains(extension);
        }
    }
}