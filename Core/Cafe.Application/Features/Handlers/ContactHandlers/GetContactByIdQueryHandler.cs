using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.ContactQueries;
using Cafe.Application.Features.Results.ContactResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ContactHandlers;

public class GetContactByIdQueryHandler(IGenericRepository<Contact> genericRepository) : IRequestHandler<GetContactByIdQuery, BaseResult<GetContactByIdQueryResult>>
{
    public async Task<BaseResult<GetContactByIdQueryResult>> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
    {
        var contact = await genericRepository.GetByIdAsync(request.Id);

        if (contact == null)
        {
            return BaseResult<GetContactByIdQueryResult>.Fail("contact not found");
        }

        var mappedContact = contact.Adapt<GetContactByIdQueryResult>();

        return BaseResult<GetContactByIdQueryResult>.Success(mappedContact);


    }
}
