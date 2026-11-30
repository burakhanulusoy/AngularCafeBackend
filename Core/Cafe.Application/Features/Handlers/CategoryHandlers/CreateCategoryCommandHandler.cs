using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.CategoryCommands;
using Cafe.Domain.Entities;
using FluentValidation;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class CreateCategoryCommandHandler(IGenericRepository<Category> _genericRepository,
                                              IUnitOfWork _unitOfWork,
                                              IValidator<CreateCategoryCommand> _validator) : IRequestHandler<CreateCategoryCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {




            var mappedCategory = request.Adapt<Category>();

            await _genericRepository.CreateAsync(mappedCategory);

            var result = await _unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Failed to create category!");




        }
    }
}
