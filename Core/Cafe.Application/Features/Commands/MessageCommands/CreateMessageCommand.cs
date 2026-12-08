using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.MessageCommands;

public record CreateMessageCommand(
    string? Name,
    string? Email,
    string? Subject,
    string? Content) : IRequest<BaseResult<object>>;