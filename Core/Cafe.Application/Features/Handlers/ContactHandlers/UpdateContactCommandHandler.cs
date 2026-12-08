using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ContactCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ContactHandlers;

public class UpdateContactCommandHandler(IGenericRepository<Contact> genericRepository,
                                         IUnitOfWork unitOfWork) : IRequestHandler<UpdateContactCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
    {

        var contact = await genericRepository.GetByIdAsync(request.Id);

        if (contact is null)
        {
            return BaseResult<object>.Fail("Contact not found");
        }

        request.Adapt(contact);

        genericRepository.Update(contact);

        var result = await unitOfWork.SaveChangesAsync();

        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("updated failed.");

    }
}
