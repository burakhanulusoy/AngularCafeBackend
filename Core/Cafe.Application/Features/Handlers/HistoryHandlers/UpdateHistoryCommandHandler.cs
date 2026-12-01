using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.HistoryCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.HistoryHandlers;

public class UpdateHistoryCommandHandler(IGenericRepository<History> _genericRepository,
                                         IFileService _fileService,
                                         IUnitOfWork _unitOfWork) : IRequestHandler<UpdateHistoryCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateHistoryCommand request, CancellationToken cancellationToken)
    {

        var history = await _genericRepository.GetByIdAsync(request.Id);

        if (history is null)
        {
            return BaseResult<object>.Fail("History not found");
        }

        request.Adapt(history);

        if (request.ImageFile is not null)
        {
            _fileService.DeleteImage(history.ImageUrl);
            history.ImageUrl = await _fileService.UploadImageAsync<History>(request.ImageFile);

        }

        _genericRepository.Update(history);

        var result = await _unitOfWork.SaveChangesAsync();

        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Failed to update history");



    }
}
