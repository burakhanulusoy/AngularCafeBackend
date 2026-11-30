using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.CategoryCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class UpdateCategoryCommandHandler(IGenericRepository<Category> _genericRepository, IUnitOfWork _unitOfWork) : IRequestHandler<UpdateCategoryCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {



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
