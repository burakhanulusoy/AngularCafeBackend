using Cafe.Application.Base;
using Cafe.Application.Features.Results.ProductResults;
using MediatR;

namespace Cafe.Application.Features.Queries.ProductQueries;

public record GetProductsWithCategoryQuery : IRequest<BaseResult<List<GetProductsWithCategoryQueryResult>>>;
