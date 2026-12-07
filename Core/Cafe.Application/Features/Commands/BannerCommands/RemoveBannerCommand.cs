using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.BannerCommands;

public record RemoveBannerCommand(Guid Id) : IRequest<BaseResult<object>>;




