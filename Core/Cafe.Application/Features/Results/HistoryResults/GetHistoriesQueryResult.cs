namespace Cafe.Application.Features.Results.HistoryResults;

public record GetHistoriesQueryResult(Guid Id,
    string Description,
    string MainDescription,
    string Description2,
    string ImageUrl,
    string CreatedYear);
