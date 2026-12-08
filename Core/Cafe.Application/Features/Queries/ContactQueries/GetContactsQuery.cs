using Cafe.Application.Base;
using Cafe.Application.Features.Results.ContactResults;
using MediatR;

namespace Cafe.Application.Features.Queries.ContactQueries;

public record GetContactsQuery : IRequest<BaseResult<List<GetContactsQueryResult>>>;
