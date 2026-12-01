using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ProductCommands;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ProductHandlers;

public class UpdateProductCommandHandler(IGenericRepository<Product> _genericRepository,
                                         IUnitOfWork _unitOfWork,
                                         IFileService _fileService) : IRequestHandler<UpdateProductCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _genericRepository.GetByIdAsync(request.Id);

        if (product is null)
            return BaseResult<object>.Fail("Ürün bulunamadý.");

        // Ad, fiyat, kategori gibi alanlarý request'ten product'a aktar
        request.Adapt(product);

        // Yeni fotoðraf geldiyse: eskisini sil, yenisini yükle
        if (request.ImageFile is not null)
        {
            _fileService.DeleteImage(product.ImageUrl);
            product.ImageUrl = await _fileService.UploadImageAsync<Product>(request.ImageFile, cancellationToken);
        }
        // Fotoðraf gelmediyse hiçbir þey yapma, eski ImageUrl korunur

        _genericRepository.Update(product);
        var result = await _unitOfWork.SaveChangesAsync();

        return result
            ? BaseResult<object>.Success()
            : BaseResult<object>.Fail("Ürün güncellenemedi!");
    }
}