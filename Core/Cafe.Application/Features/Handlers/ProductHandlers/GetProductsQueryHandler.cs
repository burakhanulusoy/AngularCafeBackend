using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.ProductQueries;
using Cafe.Application.Features.Results.ProductResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ProductHandlers;

public class GetProductsQueryHandler(IGenericRepository<Product> _genericRepository) : IRequestHandler<GetProductsQuery, BaseResult<List<GetProductsQueryResult>>>
{
    public async Task<BaseResult<List<GetProductsQueryResult>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _genericRepository.GetAllAsync();

        var mappedProducts = products.Adapt<List<GetProductsQueryResult>>();

        return BaseResult<List<GetProductsQueryResult>>.Success(mappedProducts);


    }
}
