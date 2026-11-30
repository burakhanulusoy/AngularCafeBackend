using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.ProductQueries;
using Cafe.Application.Features.Results.ProductResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ProductHandlers;

public class GetProductByIdQueryHandler(IGenericRepository<Product> _genericRepository) : IRequestHandler<GetProductByIdQuery, BaseResult<GetProductByIdQueryResult>>
{
    public async Task<BaseResult<GetProductByIdQueryResult>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {

        var product = await _genericRepository.GetByIdAsync(request.id);

        if (product is null)
        {
            return BaseResult<GetProductByIdQueryResult>.Fail("Product not found");
        }

        var mappedProduct = product.Adapt<GetProductByIdQueryResult>();

        return BaseResult<GetProductByIdQueryResult>.Success(mappedProduct);



    }
}
