using Cafe.Application.Base;
using MediatR;

namespace Cafe.Application.Features.Commands.ContactCommands;

public record CreateContactCommand(string? Address,
                                   string? PhoneNumber,
                                   string? MapUrl,
                                   string? Email,
                                   TimeOnly? StartingHour,
                                   TimeOnly? ClosingHour) : IRequest<BaseResult<object>>;
