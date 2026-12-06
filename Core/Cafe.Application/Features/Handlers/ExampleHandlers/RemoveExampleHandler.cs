using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ExampleCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.ExampleHandlers
{
    public class RemoveExampleHandler(IGenericRepository<Example> genericRepository,
                                     IUnitOfWork unitOfWork,
                                     IFileService fileService) : IRequestHandler<RemoveExampleCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(RemoveExampleCommand request, CancellationToken cancellationToken)
        {

            var example = await genericRepository.GetByIdAsync(request.Id);

            if (example is null)
            {
                return BaseResult<object>.Fail("Example bulunamadý");
            }

            genericRepository.Delete(example);

            var result = await unitOfWork.SaveChangesAsync();

            if (!result)
            {
                return BaseResult<object>.Fail("Example silinirken hata oluþtu");
            }

            fileService.DeleteImage(example.ImageUrl);
            return BaseResult<object>.Success();


        }
    }
}
