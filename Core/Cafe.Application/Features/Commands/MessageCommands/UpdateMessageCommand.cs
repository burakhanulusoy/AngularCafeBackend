using Cafe.Application.Base;
using Cafe.Domain.Enums;
using MediatR;

namespace Cafe.Application.Features.Commands.MessageCommands;

public record UpdateMessageStatusCommand(
    Guid Id,
    MessageStatus? MessageStatus) : IRequest<BaseResult<object>>;