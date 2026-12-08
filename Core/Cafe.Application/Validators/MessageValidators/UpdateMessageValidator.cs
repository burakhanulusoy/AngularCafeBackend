using Cafe.Application.Features.Commands.MessageCommands;
using FluentValidation;

namespace Cafe.Application.Validators.MessageValidators
{
    public class UpdateMessageStatusValidator : AbstractValidator<UpdateMessageStatusCommand>
    {
        public UpdateMessageStatusValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Geçerli bir mesaj seçilmelidir.");

            RuleFor(x => x.MessageStatus)
                .NotNull().WithMessage("Mesaj durumu seçilmelidir.")
                .IsInEnum().WithMessage("Geçersiz bir mesaj durumu.");
        }
    }
}