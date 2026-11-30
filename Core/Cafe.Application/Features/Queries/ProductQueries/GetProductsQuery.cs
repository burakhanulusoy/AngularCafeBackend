using Cafe.Application.Base;
using Cafe.Application.Features.Results.ProductResults;
using MediatR;

namespace Cafe.Application.Features.Queries.ProductQueries;

public record GetProductsQuery : IRequest<BaseResult<List<GetProductsQueryResult>>>;
