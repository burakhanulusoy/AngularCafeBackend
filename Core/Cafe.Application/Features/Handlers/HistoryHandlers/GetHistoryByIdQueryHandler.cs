using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.HistoryQueries;
using Cafe.Application.Features.Results.HistoryResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.HistoryHandlers
{
    public class GetHistoryByIdQueryHandler(IGenericRepository<History> _genericRepository) : IRequestHandler<GetHistoryByIdQuery, BaseResult<GetHistoryByIdQueryResult>>
    {
        public async Task<BaseResult<GetHistoryByIdQueryResult>> Handle(GetHistoryByIdQuery request, CancellationToken cancellationToken)
        {

            var history = await _genericRepository.GetByIdAsync(request.Id);

            if (history is null)
            {
                return BaseResult<GetHistoryByIdQueryResult>.Fail("History not found");
            }

            var mappedHistory = history.Adapt<GetHistoryByIdQueryResult>();

            return BaseResult<GetHistoryByIdQueryResult>.Success(mappedHistory);




        }
    }
}
