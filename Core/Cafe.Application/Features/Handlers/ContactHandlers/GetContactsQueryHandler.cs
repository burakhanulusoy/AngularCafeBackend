using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.ContactQueries;
using Cafe.Application.Features.Results.ContactResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ContactHandlers;

public class GetContactsQueryHandler(IGenericRepository<Contact> genericRepository) : IRequestHandler<GetContactsQuery, BaseResult<List<GetContactsQueryResult>>>
{
    public async Task<BaseResult<List<GetContactsQueryResult>>> Handle(GetContactsQuery request, CancellationToken cancellationToken)
    {
        var contact = await genericRepository.GetAllAsync();

        var mappedContact = contact.Adapt<List<GetContactsQueryResult>>();

        return BaseResult<List<GetContactsQueryResult>>.Success(mappedContact);


    }
}
