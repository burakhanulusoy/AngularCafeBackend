using Cafe.Application.Base;
using Cafe.Application.Contracts.Infrastructure;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Commands.ProductCommands;
using Cafe.Domain.Entities;
using MediatR;

namespace Cafe.Application.Features.Handlers.ProductHandlers
{
    public class RemoveProductCommandHandler(IGenericRepository<Product> _genericRepository, IUnitOfWork _unitOfWork, IFileService _fileService) : IRequestHandler<RemoveProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {

            var product = await _genericRepository.GetByIdAsync(request.Id);

            if (product is null)
            {
                return BaseResult<object>.Fail("Ürün bulunamadý.");
            }


            _genericRepository.Delete(product);

            var result = await _unitOfWork.SaveChangesAsync();

            if (!result)
                return BaseResult<object>.Fail("Ürün silinirken bir hata oluþtu.");


            _fileService.DeleteImage(product.ImageUrl);   // sadece kayýt baþarýlýysa fotoðrafý sil
            return BaseResult<object>.Success();





        }
    }
}
