using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.MessageCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.MessageHandlers;

public class CreateMessageCommandHandler(IGenericRepository<Message> genericRepository,
                                         IUnitOfWork unitOfWork) : IRequestHandler<CreateMessageCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(CreateMessageCommand request, CancellationToken cancellationToken)
    {
        var message = request.Adapt<Message>();

        await genericRepository.CreateAsync(message);
        var result = await unitOfWork.SaveChangesAsync();

        return result
            ? BaseResult<object>.Success()
            : BaseResult<object>.Fail("Mesaj gönderilemedi.");
    }
}