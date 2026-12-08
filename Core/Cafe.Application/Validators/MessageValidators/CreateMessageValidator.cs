using Cafe.Application.Features.Commands.MessageCommands;
using FluentValidation;

namespace Cafe.Application.Validators.MessageValidators
{
    public class CreateMessageValidator : AbstractValidator<CreateMessageCommand>
    {
        public CreateMessageValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad soyad boþ olamaz.")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boþ olamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olabilir.");

            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Konu boþ olamaz.")
                .MaximumLength(150).WithMessage("Konu en fazla 150 karakter olabilir.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Mesaj boþ olamaz.")
                .MinimumLength(10).WithMessage("Mesaj en az 10 karakter olmalýdýr.")
                .MaximumLength(2000).WithMessage("Mesaj en fazla 2000 karakter olabilir.");
        }
    }
}