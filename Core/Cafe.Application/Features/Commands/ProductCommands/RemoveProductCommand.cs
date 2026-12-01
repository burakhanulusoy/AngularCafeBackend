using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.ProductCommands;

public record RemoveProductCommand(Guid Id) : IRequest<BaseResult<object>>;
