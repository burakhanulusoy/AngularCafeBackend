using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.BannerCommands;

public record CreateBannerCommand(
                                  string? Title,
                                  string? Description,
                                  IFormFile? ImageFile) : IRequest<BaseResult<object>>;
