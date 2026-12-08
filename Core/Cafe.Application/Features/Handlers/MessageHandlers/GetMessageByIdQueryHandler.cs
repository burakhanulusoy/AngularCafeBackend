using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.MessageQueries;
using Cafe.Application.Features.Results.MessageResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.MessageHandlers;

public class GetMessageByIdQueryHandler(IGenericRepository<Message> genericRepository) : IRequestHandler<GetMessageByIdQuery, BaseResult<GetMessageByIdQueryResult>>
{
    public async Task<BaseResult<GetMessageByIdQueryResult>> Handle(GetMessageByIdQuery request, CancellationToken cancellationToken)
    {
        var message = await genericRepository.GetByIdAsync(request.Id);

        if (message is null)
            return BaseResult<GetMessageByIdQueryResult>.Fail("Mesaj bulunamadý.");

        var mappedMessage = message.Adapt<GetMessageByIdQueryResult>();

        return BaseResult<GetMessageByIdQueryResult>.Success(mappedMessage);
    }
}