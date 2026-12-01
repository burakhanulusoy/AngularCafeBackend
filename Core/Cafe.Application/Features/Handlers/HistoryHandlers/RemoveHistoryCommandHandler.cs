using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.HistoryCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.HistoryHandlers;

public class RemoveHistoryCommandHandler(IGenericRepository<History> _genericRepository,
                                         IFileService _fileService,
                                         IUnitOfWork _unitOfWork) : IRequestHandler<RemoveHistoryCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(RemoveHistoryCommand request, CancellationToken cancellationToken)
    {


        var history = await _genericRepository.GetByIdAsync(request.Id);

        if (history is null)
        {
            return BaseResult<object>.Fail("History not found");
        }

        _genericRepository.Delete(history);

        var result = await _unitOfWork.SaveChangesAsync();

        if (!result)
            return BaseResult<object>.Fail("Failed to remove history");

        _fileService.DeleteImage(history.ImageUrl);
        return BaseResult<object>.Success();








    }
}
