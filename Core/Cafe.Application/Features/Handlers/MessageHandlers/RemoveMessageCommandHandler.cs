using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.MessageCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.MessageHandlers;

public class RemoveMessageCommandHandler(IGenericRepository<Message> genericRepository,
                                         IUnitOfWork unitOfWork) : IRequestHandler<RemoveMessageCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(RemoveMessageCommand request, CancellationToken cancellationToken)
    {
        var message = await genericRepository.GetByIdAsync(request.Id);

        if (message is null)
            return BaseResult<object>.Fail("Mesaj bulunamadý.");

        genericRepository.Delete(message);
        var result = await unitOfWork.SaveChangesAsync();

        return result
            ? BaseResult<object>.Success()
            : BaseResult<object>.Fail("Mesaj silinemedi.");
    }
}