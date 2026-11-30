using Cafe.Application.Behaviors;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Cafe.Application.Extensions
{
    public static class ServiceRegistrations
    {

        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {


            services.AddMediatR(options =>
            {
                options.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());

                options.AddOpenBehavior(typeof(ValidationBehavior<,>));


            });

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());





            return services;
        }



    }
}
