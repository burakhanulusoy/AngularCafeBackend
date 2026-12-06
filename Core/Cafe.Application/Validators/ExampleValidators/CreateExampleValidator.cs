using Cafe.Application.Features.Commands.ExampleCommands;
using FluentValidation;

namespace Cafe.Application.Validators.ExampleValidators
{
    public class CreateExampleValidator : AbstractValidator<CreateExampleCommand>
    {
        public CreateExampleValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Ýsim alaný boþ býrakýlamaz.")
               .MinimumLength(3).WithMessage("Ýsim en az 3 karakter olmalýdýr.");

            RuleFor(x => x.ImageFile)
                .NotNull().WithMessage("Fotoðraf seçilmelidir.")
                .Must(file => file == null || file.Length > 0)
                .WithMessage("Yüklenen dosya boþ olamaz.");
        }
    }
}
