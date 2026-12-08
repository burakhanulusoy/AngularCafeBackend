using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ContactCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ContactHandlers
{
    public class CreateContactCommandHandler(IGenericRepository<Contact> genericRepository,
                                            IUnitOfWork unitOfWork) : IRequestHandler<CreateContactCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(CreateContactCommand request, CancellationToken cancellationToken)
        {

            var contact = request.Adapt<Contact>();

            await genericRepository.CreateAsync(contact);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("created failed");



        }
    }
}
