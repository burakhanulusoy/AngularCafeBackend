using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.CategoryCommands;
using Cafe.Domain.Entities;
using FluentValidation;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class UpdateCategoryCommandHandler(IGenericRepository<Category> _genericRepository, IUnitOfWork _unitOfWork, IValidator<UpdateCategoryCommand> _validator) : IRequestHandler<UpdateCategoryCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {

            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            var category = await _genericRepository.GetByIdAsync(request.Id);

            if (category == null)
            {
                return BaseResult<object>.Fail("Category not found");
            }

            request.Adapt(category);

            _genericRepository.Update(category);

            var result = await _unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Failed to update category!");



        }
    }
}
