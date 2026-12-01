using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.HistoryQueries;
using Cafe.Application.Features.Results.HistoryResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.HistoryHandlers;

public class GetHistoriesQueryHandler(IGenericRepository<History> _genericRepository) : IRequestHandler<GetHistoriesQuery, BaseResult<List<GetHistoriesQueryResult>>>
{
    public async Task<BaseResult<List<GetHistoriesQueryResult>>> Handle(GetHistoriesQuery request, CancellationToken cancellationToken)
    {

        var histories = await _genericRepository.GetAllAsync();

        var mappedHistories = histories.Adapt<List<GetHistoriesQueryResult>>();

        return BaseResult<List<GetHistoriesQueryResult>>.Success(mappedHistories);

    }
}
