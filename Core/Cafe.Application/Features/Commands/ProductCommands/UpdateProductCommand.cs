using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.ProductCommands;

public record UpdateProductCommand : IRequest<BaseResult<object>>
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
    public decimal? Price { get; init; }
    public string? Description { get; init; }
    public Guid? CategoryId { get; init; }
    public IFormFile? ImageFile { get; init; }
}