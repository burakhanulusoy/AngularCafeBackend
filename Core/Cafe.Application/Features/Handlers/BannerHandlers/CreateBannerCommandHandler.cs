using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.BannerCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.BannerHandlers
{
    public class CreateBannerCommandHandler(IGenericRepository<Banner> genericRepository,
                                            IUnitOfWork unitOfWork,
                                            IFileService fileService) : IRequestHandler<CreateBannerCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
        {

            var banner = request.Adapt<Banner>();

            banner.ImageUrl = await fileService.UploadImageAsync<Banner>(request.ImageFile, cancellationToken);


            await genericRepository.CreateAsync(banner);

            var result = await unitOfWork.SaveChangesAsync();

            if (!result)
            {
                fileService.DeleteImage(banner.ImageUrl);
                return BaseResult<object>.Fail("Created Faied");

            }


            return BaseResult<object>.Success();


        }
    }
}
