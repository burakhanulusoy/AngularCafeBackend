using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.MessageCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.MessageHandlers;

public class UpdateMessageStatusCommandHandler(IGenericRepository<Message> genericRepository,
                                               IUnitOfWork unitOfWork) : IRequestHandler<UpdateMessageStatusCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateMessageStatusCommand request, CancellationToken cancellationToken)
    {
        var message = await genericRepository.GetByIdAsync(request.Id);

        if (message is null)
            return BaseResult<object>.Fail("Mesaj bulunamadý.");

        message.MessageStatus = request.MessageStatus!.Value;

        genericRepository.Update(message);
        var result = await unitOfWork.SaveChangesAsync();

        return result
            ? BaseResult<object>.Success()
            : BaseResult<object>.Fail("Mesaj durumu güncellenemedi.");
    }
}