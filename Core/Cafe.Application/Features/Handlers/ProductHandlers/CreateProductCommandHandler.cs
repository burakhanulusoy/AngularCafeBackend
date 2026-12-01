using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ProductCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ProductHandlers;

public class CreateProductCommandHandler(IGenericRepository<Product> _genericRepository,
                                         IUnitOfWork _unitOfWork,
                                         IFileService _fileService) : IRequestHandler<CreateProductCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = request.Adapt<Product>();

        // Validator ImageFile'ýn boþ olmadýðýný garanti ediyor, o yüzden "!" kullanýyoruz
        product.ImageUrl = await _fileService.UploadImageAsync<Product>(request.ImageFile!, cancellationToken);

        await _genericRepository.CreateAsync(product);
        var result = await _unitOfWork.SaveChangesAsync();

        if (!result)
        {
            _fileService.DeleteImage(product.ImageUrl);   // kayýt baþarýsýzsa yüklenen fotoðrafý geri sil
            return BaseResult<object>.Fail("Ürün eklenemedi.");
        }

        return BaseResult<object>.Success();
    }
}
