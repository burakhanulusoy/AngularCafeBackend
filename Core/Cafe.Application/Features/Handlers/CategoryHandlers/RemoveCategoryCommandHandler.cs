using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.CategoryCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class RemoveCategoryCommandHandler(IGenericRepository<Category> _genericRepository, IUnitOfWork _unitOfWork) : IRequestHandler<RemoveCategoryCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {

            var category = await _genericRepository.GetByIdAsync(request.Id);

            if (category is null)
            {
                return BaseResult<object>.Fail("Category not found.");
            }


            _genericRepository.Delete(category);

            var result = await _unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Failed to remove category!");



        }
    }
}
