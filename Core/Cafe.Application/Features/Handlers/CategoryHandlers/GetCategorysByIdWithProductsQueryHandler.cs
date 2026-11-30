using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.CategoryQueries;
using Cafe.Application.Features.Results.CategoryResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class GetCategoryByIdWithProductsQueryHandler(IGenericRepository<Category> _genericRepository)
        : IRequestHandler<GetCategoryByIdWithProductsQuery, BaseResult<GetCategoryByIdWithProductsQueryResult>>
    {
        public async Task<BaseResult<GetCategoryByIdWithProductsQueryResult>> Handle(
            GetCategoryByIdWithProductsQuery request, CancellationToken cancellationToken)
        {
            var category = await _genericRepository.GetAsync(
                x => x.Id == request.categoryId,
                x => x.Products);

            if (category is null)
                return BaseResult<GetCategoryByIdWithProductsQueryResult>.Fail("Kategori bulunamadý.");

            var mapped = category.Adapt<GetCategoryByIdWithProductsQueryResult>();
            return BaseResult<GetCategoryByIdWithProductsQueryResult>.Success(mapped);
        }
    }
}