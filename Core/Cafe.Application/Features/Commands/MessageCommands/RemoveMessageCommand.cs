using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.MessageCommands;

public record RemoveMessageCommand(Guid Id) : IRequest<BaseResult<object>>;