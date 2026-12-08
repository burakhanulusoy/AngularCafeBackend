using Cafe.Application.Features.Commands.BannerCommands;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Validators.BannerValidators
{
    public class CreateBannerValidator : AbstractValidator<CreateBannerCommand>
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        public CreateBannerValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Baþlýk boþ olamaz.")
                .MaximumLength(100).WithMessage("Baþlýk en fazla 100 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açýklama boþ olamaz.")
                .MaximumLength(500).WithMessage("Açýklama en fazla 500 karakter olabilir.");

            RuleFor(x => x.ImageFile)
                .NotNull().WithMessage("Resim zorunludur.")
                .Must(BeValidImage).WithMessage("Sadece jpg, jpeg, png ve webp dosyalarý yüklenebilir.")
                .Must(f => f!.Length <= 5 * 1024 * 1024).WithMessage("Resim en fazla 5 MB olabilir.");
        }

        private static bool BeValidImage(IFormFile? file)
        {
            if (file is null) return false;
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return AllowedExtensions.Contains(extension);
        }
    }
}