using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.HistoryCommands;

public record CreateHistoryCommand(
                                   string? Description,
                                   string? CreatedYear,
                                   string? MainDescription,
                                   IFormFile? ImageFile,
                                   string? Description2) : IRequest<BaseResult<object>>;
