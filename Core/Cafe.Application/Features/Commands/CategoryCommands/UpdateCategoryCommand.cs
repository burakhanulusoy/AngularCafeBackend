using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.CategoryCommands;

public record UpdateCategoryCommand(Guid Id, string? Name) : IRequest<BaseResult<object>>;