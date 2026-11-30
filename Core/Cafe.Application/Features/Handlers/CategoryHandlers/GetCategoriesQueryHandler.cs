using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.CategoryQueries;
using Cafe.Application.Features.Results.CategoryResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class GetCategoriesQueryHandler(IGenericRepository<Category> _genericRepository) : IRequestHandler<GetCategoriesQuery, BaseResult<List<GetCategoriesQueryResult>>>
    {
        public async Task<BaseResult<List<GetCategoriesQueryResult>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _genericRepository.GetAllAsync();
            var mappedCategories = categories.Adapt<List<GetCategoriesQueryResult>>();
            return BaseResult<List<GetCategoriesQueryResult>>.Success(mappedCategories);
        }
    }
}
