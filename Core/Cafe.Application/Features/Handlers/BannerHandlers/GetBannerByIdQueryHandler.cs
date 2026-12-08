using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.BannerQueries;
using Cafe.Application.Features.Results.BannerResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.BannerHandlers
{
    public class GetBannerByIdQueryHandler(IGenericRepository<Banner> genericRepository) : IRequestHandler<GetBannerByIdQuery, BaseResult<GetBannerByIdQueryResult>>
    {
        public async Task<BaseResult<GetBannerByIdQueryResult>> Handle(GetBannerByIdQuery request, CancellationToken cancellationToken)
        {

            var banner = await genericRepository.GetByIdAsync(request.Id);

            if (banner == null)
            {
                return BaseResult<GetBannerByIdQueryResult>.Fail("Banner not found");
            }


            var mappedBanner = banner.Adapt<GetBannerByIdQueryResult>();

            return BaseResult<GetBannerByIdQueryResult>.Success(mappedBanner);




        }
    }
}
