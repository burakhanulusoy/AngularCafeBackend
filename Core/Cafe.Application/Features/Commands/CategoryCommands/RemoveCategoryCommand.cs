using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.CategoryCommands;

public record RemoveCategoryCommand(Guid Id) : IRequest<BaseResult<object>>;
