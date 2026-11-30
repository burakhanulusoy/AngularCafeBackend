using Cafe.Application.Base;
using Cafe.Application.Features.Results.CategoryResults;
using MediatR;

namespace Cafe.Application.Features.Queries.CategoryQueries;

public record GetCategoriesQuery : IRequest<BaseResult<List<GetCategoriesQueryResult>>>;
