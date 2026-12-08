namespace Cafe.Application.Features.Results.BannerResults;

public record GetBannersQueryResult(Guid Id,
                                   string Title,
                                   string Description,
                                   string ImageUrl);
