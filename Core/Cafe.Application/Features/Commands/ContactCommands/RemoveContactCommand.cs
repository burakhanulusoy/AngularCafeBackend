using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.ContactCommands;

public record RemoveContactCommand(Guid Id) : IRequest<BaseResult<object>>;