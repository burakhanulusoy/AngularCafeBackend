using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.CategoryCommands;

public record CreateCategoryCommand(string? Name) : IRequest<BaseResult<object>>;
