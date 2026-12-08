using Cafe.Application.Base;
using Cafe.Application.Features.Results.MessageResults;
using MediatR;

namespace Cafe.Application.Features.Queries.MessageQueries;

public record GetMessageByIdQuery(Guid Id) : IRequest<BaseResult<GetMessageByIdQueryResult>>;