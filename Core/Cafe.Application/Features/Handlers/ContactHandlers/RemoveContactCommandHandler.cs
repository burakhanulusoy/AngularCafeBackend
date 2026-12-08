using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ContactCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.ContactHandlers;

public class RemoveContactCommandHandler(IGenericRepository<Contact> genericRepository,
                                        IUnitOfWork unitOfWork) : IRequestHandler<RemoveContactCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(RemoveContactCommand request, CancellationToken cancellationToken)
    {

        var contact = await genericRepository.GetByIdAsync(request.Id);

        if (contact is null)
        {
            return BaseResult<object>.Fail("contact not found");
        }

        genericRepository.Delete(contact);

        var result = await unitOfWork.SaveChangesAsync();

        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("deletd failed");




    }
}
