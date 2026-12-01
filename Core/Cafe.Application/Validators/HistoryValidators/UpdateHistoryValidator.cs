using Cafe.Application.Features.Commands.HistoryCommands;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Validators.HistoryValidators
{
    public class UpdateHistoryValidator : AbstractValidator<UpdateHistoryCommand>
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        public UpdateHistoryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Geçerli bir kayýt seçilmelidir.");

            RuleFor(x => x.MainDescriprtion)
                .NotEmpty().WithMessage("Ana açýklama boþ olamaz.")
                .MaximumLength(2000).WithMessage("Ana açýklama en fazla 2000 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açýklama boþ olamaz.")
                .MaximumLength(1000).WithMessage("Açýklama en fazla 1000 karakter olabilir.");

            RuleFor(x => x.Description2)
                .MaximumLength(1000).WithMessage("Ýkinci açýklama en fazla 1000 karakter olabilir.");

            RuleFor(x => x.CreatedYear)
                .NotEmpty().WithMessage("Kuruluþ yýlý boþ olamaz.")
                .Matches(@"^\d{4}$").WithMessage("Kuruluþ yýlý 4 haneli bir sayý olmalýdýr (örn: 2015).")
                .Must(BeValidYear).WithMessage("Kuruluþ yýlý gelecekte olamaz.");

            // Resim sadece gönderildiyse kontrol edilir
            When(x => x.ImageFile is not null, () =>
            {
                RuleFor(x => x.ImageFile)
                    .Must(BeValidImage).WithMessage("Sadece jpg, jpeg, png ve webp dosyalarý yüklenebilir.")
                    .Must(f => f!.Length <= 5 * 1024 * 1024).WithMessage("Resim en fazla 5 MB olabilir.");
            });
        }

        private static bool BeValidYear(string? year)
            => int.TryParse(year, out var y) && y <= DateTime.UtcNow.Year;

        private static bool BeValidImage(IFormFile? file)
        {
            if (file is null) return false;
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return AllowedExtensions.Contains(extension);
        }
    }
}