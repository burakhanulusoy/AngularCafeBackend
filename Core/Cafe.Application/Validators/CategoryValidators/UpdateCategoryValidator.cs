using Cafe.Application.Features.Commands.CategoryCommands;
using FluentValidation;

namespace Cafe.Application.Validators.CategoryValidators
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryValidator()
        {


            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Kategori adý boþ olamaz.")
                .MinimumLength(2).WithMessage("Kategori adý en az 2 karakter olmalýdýr.")
                .MaximumLength(50).WithMessage("Kategori adý en fazla 50 karakter olabilir.");
        }
    }
}
