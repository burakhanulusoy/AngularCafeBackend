using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.BannerQueries;
using Cafe.Application.Features.Results.BannerResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.BannerHandlers;

public class GetBannersQueryHandler(IGenericRepository<Banner> genericRepository) : IRequestHandler<GetBannersQuery, BaseResult<List<GetBannersQueryResult>>>
{
    public async Task<BaseResult<List<GetBannersQueryResult>>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
    {
        var banners = await genericRepository.GetAllAsync();

        var mappedBanners = banners.Adapt<List<GetBannersQueryResult>>();

        return BaseResult<List<GetBannersQueryResult>>.Success(mappedBanners);

    }
}
