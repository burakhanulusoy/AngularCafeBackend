using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.BannerCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.BannerHandlers;

public class RemoveBannerCommandHandler(IGenericRepository<Banner> genericRepository,
                                        IUnitOfWork unitOfWork,
                                        IFileService fileService) : IRequestHandler<RemoveBannerCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(RemoveBannerCommand request, CancellationToken cancellationToken)
    {

        var banner = await genericRepository.GetByIdAsync(request.Id);

        if (banner == null)
        {
            return BaseResult<object>.Fail("Banner Not Found");
        }

        genericRepository.Delete(banner);

        var result = await unitOfWork.SaveChangesAsync();

        if (!result)
            return BaseResult<object>.Fail("Deleted failed");

        fileService.DeleteImage(banner.ImageUrl);

        return BaseResult<object>.Success();





    }
}
