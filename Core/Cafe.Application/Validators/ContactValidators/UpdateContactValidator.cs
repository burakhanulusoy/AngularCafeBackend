using Cafe.Application.Features.Commands.ContactCommands;
using FluentValidation;

namespace Cafe.Application.Validators.ContactValidators
{
    public class UpdateContactValidator : AbstractValidator<UpdateContactCommand>
    {
        public UpdateContactValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Geçerli bir iletiþim kaydý seçilmelidir.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adres boþ olamaz.")
                .MaximumLength(300).WithMessage("Adres en fazla 300 karakter olabilir.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Telefon numarasý boþ olamaz.")
                .Matches(@"^[0-9+\s()-]{10,20}$").WithMessage("Geçerli bir telefon numarasý giriniz.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boþ olamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.");

            RuleFor(x => x.MapUrl)
                .Must(BeValidUrl).WithMessage("Geçerli bir harita linki giriniz.")
                .When(x => !string.IsNullOrWhiteSpace(x.MapUrl));

            RuleFor(x => x.StartingHour)
                .NotNull().WithMessage("Açýlýþ saati boþ olamaz.");

            RuleFor(x => x.ClosingHour)
                .NotNull().WithMessage("Kapanýþ saati boþ olamaz.")
                .GreaterThan(x => x.StartingHour).WithMessage("Kapanýþ saati, açýlýþ saatinden sonra olmalýdýr.")
                .When(x => x.StartingHour is not null);
        }

        private static bool BeValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}