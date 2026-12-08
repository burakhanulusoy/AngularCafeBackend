using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.BannerCommands;

public record UpdateBannerCommand : IRequest<BaseResult<object>>
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public IFormFile? ImageFile { get; set; }

};
