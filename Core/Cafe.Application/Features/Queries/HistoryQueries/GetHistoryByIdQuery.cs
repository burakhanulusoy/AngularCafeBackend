using Cafe.Application.Base;
using Cafe.Application.Features.Results.HistoryResults;
using MediatR;

namespace Cafe.Application.Features.Queries.HistoryQueries;

public record GetHistoryByIdQuery(Guid Id) : IRequest<BaseResult<GetHistoryByIdQueryResult>>;
