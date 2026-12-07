using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.CategoryQueries;
using Cafe.Application.Features.Results.CategoryResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.CategoryHandlers
{
    public class GetCategoriesWithProductsQueryHandler(IGenericRepository<Category> genericRepository) : IRequestHandler<GetCategoriesWithProductsQuery, BaseResult<List<GetCategoriesWithProductsQueryResult>>>
    {
        public async Task<BaseResult<List<GetCategoriesWithProductsQueryResult>>> Handle(GetCategoriesWithProductsQuery request, CancellationToken cancellationToken)
        {

            var products = await genericRepository.GetAllAsync(x => x.Products);

            var mappedProducts = products.Adapt<List<GetCategoriesWithProductsQueryResult>>();

            return BaseResult<List<GetCategoriesWithProductsQueryResult>>.Success(mappedProducts);


        }
    }
}
