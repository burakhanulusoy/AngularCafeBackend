using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.HistoryCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.HistoryHandlers;

public class CreateHistoryCommandHandler(IGenericRepository<History> _genericRepository,
                                         IFileService _fileService,
                                         IUnitOfWork _unitOfWork) : IRequestHandler<CreateHistoryCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(CreateHistoryCommand request, CancellationToken cancellationToken)
    {
        var history = request.Adapt<History>();

        history.ImageUrl = await _fileService.UploadImageAsync<History>(request.ImageFile!, cancellationToken);

        await _genericRepository.CreateAsync(history);
        var result = await _unitOfWork.SaveChangesAsync();

        if (!result)
        {
            _fileService.DeleteImage(history.ImageUrl);   // kayýt baþarýsýzsa yüklenen fotoðrafý geri al
            return BaseResult<object>.Fail("Geçmiþ kaydý oluþturulamadý.");
        }

        return BaseResult<object>.Success();
    }
}
