using Cafe.Application.Base;
using Cafe.Application.Features.Results.ExampleResults;
using MediatR;

namespace Cafe.Application.Features.Queries.ExampleQueries;

public record GetExamplesQuery : IRequest<BaseResult<List<GetExamplesQueryResult>>>;
