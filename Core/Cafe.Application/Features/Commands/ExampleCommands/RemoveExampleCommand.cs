using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.ExampleCommands;

public record RemoveExampleCommand(Guid Id
) : IRequest<BaseResult<object>>;