using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.MessageQueries;
using Cafe.Application.Features.Results.MessageResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.MessageHandlers;

public class GetMessagesQueryHandler(IGenericRepository<Message> genericRepository) : IRequestHandler<GetMessagesQuery, BaseResult<List<GetMessagesQueryResult>>>
{
    public async Task<BaseResult<List<GetMessagesQueryResult>>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
    {
        var messages = await genericRepository.GetAllAsync();

        var mappedMessages = messages
            .OrderByDescending(m => m.CreatedAt)
            .Adapt<List<GetMessagesQueryResult>>();

        return BaseResult<List<GetMessagesQueryResult>>.Success(mappedMessages);
    }
}