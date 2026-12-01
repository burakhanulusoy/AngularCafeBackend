using Cafe.Application.Base;
using Cafe.Application.Features.Results.HistoryResults;
using MediatR;

namespace Cafe.Application.Features.Queries.HistoryQueries;

public record GetHistoriesQuery : IRequest<BaseResult<List<GetHistoriesQueryResult>>>;
