using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.BannerCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.BannerHandlers;

public class UpdateBannerCommandHandler(IGenericRepository<Banner> genericRepository,
                                        IUnitOfWork unitOfWork,
                                        IFileService fileService) : IRequestHandler<UpdateBannerCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateBannerCommand request, CancellationToken cancellationToken)
    {

        var banner = await genericRepository.GetByIdAsync(request.Id);

        if (banner is null)
        {
            return BaseResult<object>.Fail("Banner not found");
        }

        request.Adapt(banner);

        if (request.ImageFile is not null)
        {
            fileService.DeleteImage(banner.ImageUrl);
            banner.ImageUrl = await fileService.UploadImageAsync<Banner>(request.ImageFile, cancellationToken);
        }

        genericRepository.Update(banner);

        var result = await unitOfWork.SaveChangesAsync();

        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Updated failed.");

    }
}
