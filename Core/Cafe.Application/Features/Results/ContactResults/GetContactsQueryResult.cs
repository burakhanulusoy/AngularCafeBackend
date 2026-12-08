namespace Cafe.Application.Features.Results.ContactResults;

public record GetContactsQueryResult(Guid Id,
                                     string Address,
                                     string PhoneNumber,
                                     string MapUrl,
                                     string Email,
                                     TimeOnly StartingHour,
                                     TimeOnly ClosingHour);
