namespace Cafe.Application.Features.Results.ContactResults;

public record GetContactByIdQueryResult(Guid Id,
                                       string Address,
                                       string PhoneNumber,
                                       string MapUrl,
                                       string Email,
                                       TimeOnly StartingHour,
                                       TimeOnly ClosingHour);


