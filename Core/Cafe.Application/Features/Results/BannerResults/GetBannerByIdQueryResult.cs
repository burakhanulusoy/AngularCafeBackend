namespace Cafe.Application.Features.Results.BannerResults;

public record GetBannerByIdQueryResult(Guid Id,
                                   string Title,
                                   string Description,
                                   string ImageUrl);
