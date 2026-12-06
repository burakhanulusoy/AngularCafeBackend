using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.ExampleCommands;

public record UpdateExampleCommand : IRequest<BaseResult<object>>
{

    public Guid Id { get; init; }
    public string? Name { get; set; }
    public IFormFile? ImageFile { get; set; }

}