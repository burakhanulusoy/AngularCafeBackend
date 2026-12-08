using Cafe.Domain.Enums;

namespace Cafe.Application.Features.Results.MessageResults;

public record GetMessageByIdQueryResult(
    Guid Id,
    string Name,
    string Email,
    string Subject,
    string Content,
    MessageStatus MessageStatus,
    DateTime CreatedAt);