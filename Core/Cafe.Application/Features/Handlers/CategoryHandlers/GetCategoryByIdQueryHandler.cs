using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.CategoryQueries;
using Cafe.Application.Features.Results.CategoryResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class GetCategoryByIdQueryHandler(IGenericRepository<Category> _genericRepository) : IRequestHandler<GetCategoryByIdQuery, BaseResult<GetCategoryByIdQueryResult>>
    {
        public async Task<BaseResult<GetCategoryByIdQueryResult>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {

            var category = await _genericRepository.GetByIdAsync(request.Id);

            if (category is null)
                return BaseResult<GetCategoryByIdQueryResult>.Fail("Category Not Found!");

            var mappedCategory = category.Adapt<GetCategoryByIdQueryResult>();

            return BaseResult<GetCategoryByIdQueryResult>.Success(mappedCategory);


        }
    }
}
