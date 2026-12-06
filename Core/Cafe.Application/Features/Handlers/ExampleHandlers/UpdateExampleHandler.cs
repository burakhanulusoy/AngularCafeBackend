using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ExampleCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ExampleHandlers
{
    public class UpdateExampleHandler(IGenericRepository<Example> genericRepository,
                                      IUnitOfWork unitOfWork,
                                      IFileService fileService) : IRequestHandler<UpdateExampleCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateExampleCommand request, CancellationToken cancellationToken)
        {

            var example = await genericRepository.GetByIdAsync(request.Id);

            if (example is null)
            {
                return BaseResult<object>.Fail("Example not found.");
            }

            request.Adapt(example);


            if (request.ImageFile is not null)
            {
                fileService.DeleteImage(example.ImageUrl);

                example.ImageUrl = await fileService.UploadImageAsync<Example>(request.ImageFile, cancellationToken);

            }


            genericRepository.Update(example);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Failed to update example.");
        }
    }
}
