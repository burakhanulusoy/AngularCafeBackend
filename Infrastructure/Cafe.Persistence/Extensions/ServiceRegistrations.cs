using Cafe.Application.Contracts.Persistence;
using Cafe.Persistence.Concrete;
using Cafe.Persistence.Context;
using Cafe.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cafe.Persistence.Extensions
{
    public static class ServiceRegistrations
    {

        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("PostqreSqlConnection"));
                options.AddInterceptors(new AuditDbContextInterceptor());


            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));






            return services;
        }


    }
}
