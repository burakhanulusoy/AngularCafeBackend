using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.HistoryCommands;

public record RemoveHistoryCommand(Guid Id) : IRequest<BaseResult<object>>;
