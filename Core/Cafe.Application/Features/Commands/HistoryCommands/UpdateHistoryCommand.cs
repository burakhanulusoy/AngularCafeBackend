using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.HistoryCommands;

public record UpdateHistoryCommand : IRequest<BaseResult<object>>
{
    public Guid Id { get; init; }
    public string? Description { get; init; }
    public string? CreatedYear { get; init; }
    public string? MainDescription { get; init; }
    public string? Description2 { get; init; }
    public IFormFile? ImageFile { get; init; }
}