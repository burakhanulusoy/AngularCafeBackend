using Cafe.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;

namespace Cafe.Application.Contracts.Infrastructure;

public interface IFileService
{
    Task<string> UploadImageAsync<TEntity>(IFormFile file, CancellationToken cancellationToken = default)
        where TEntity : BaseEntity;

    void DeleteImage(string? imagePath);
}