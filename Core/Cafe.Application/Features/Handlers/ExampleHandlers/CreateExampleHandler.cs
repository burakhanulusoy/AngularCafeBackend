using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ExampleCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ExampleHandlers
{
    public class CreateExampleHandler(IGenericRepository<Example> genericRepository,
                                      IUnitOfWork unitOfWork,
                                      IFileService fileService) : IRequestHandler<CreateExampleCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(CreateExampleCommand request, CancellationToken cancellationToken)
        {

            var example = request.Adapt<Example>();

            example.ImageUrl = await fileService.UploadImageAsync<Example>(request.ImageFile!, cancellationToken);

            await genericRepository.CreateAsync(example);

            var result = await unitOfWork.SaveChangesAsync();

            if (!result)
            {
                fileService.DeleteImage(example.ImageUrl);
                return BaseResult<object>.Fail("Failed to create example.");

            }

            return BaseResult<object>.Success();




        }
    }
}
