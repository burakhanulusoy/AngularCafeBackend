using Cafe.Domain.Enums;

namespace Cafe.Application.Features.Results.MessageResults;

public record GetMessagesQueryResult(
    Guid Id,
    string Name,
    string Email,
    string Subject,
    MessageStatus MessageStatus,
    DateTime CreatedAt);