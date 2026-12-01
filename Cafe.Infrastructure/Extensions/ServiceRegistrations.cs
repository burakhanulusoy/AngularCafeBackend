using Cafe.Application.Contracts.Infrastructure;
using Cafe.Infrastructure.Services.FileServices;
using Microsoft.Extensions.DependencyInjection;

namespace Cafe.Infrastructure.Extensions;

public static class ServiceRegistrations
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IFileService, FileService>();
        return services;
    }
}