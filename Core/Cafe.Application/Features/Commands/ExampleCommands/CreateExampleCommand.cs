using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.ExampleCommands;

public record CreateExampleCommand(string? Name, IFormFile? ImageFile) : IRequest<BaseResult<object>>
;
