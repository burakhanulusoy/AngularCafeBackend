using Cafe.Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Features.Commands.HistoryCommands;

public record UpdateHistoryCommand(Guid Id,
                                   string? Description,
                                   string? CreatedYear,
                                   string? MainDescriprtion,
                                   IFormFile? ImageFile,
                                   string? Description2) : IRequest<BaseResult<object>>;
