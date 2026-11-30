using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.ProductQueries;
using Cafe.Application.Features.Results.ProductResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ProductHandlers
{
    public class GetProductsWithCategoryQueryHandler(IGenericRepository<Product> _genericRepository) : IRequestHandler<GetProductsWithCategoryQuery, BaseResult<List<GetProductsWithCategoryQueryResult>>>
    {
        public async Task<BaseResult<List<GetProductsWithCategoryQueryResult>>> Handle(GetProductsWithCategoryQuery request, CancellationToken cancellationToken)
        {

            var products = await _genericRepository.GetAllAsync(x => x.Category);

            var mappedProducts = products.Adapt<List<GetProductsWithCategoryQueryResult>>();

            return BaseResult<List<GetProductsWithCategoryQueryResult>>.Success(mappedProducts);


        }
    }
}
