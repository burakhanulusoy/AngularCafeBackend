using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.ProductCommands;

public record CreateProductCommand(
    string? Name,
    decimal? Price,
    string? Description,
    IFormFile? ImageFile,
    Guid? CategoryId) : IRequest<BaseResult<object>>;
