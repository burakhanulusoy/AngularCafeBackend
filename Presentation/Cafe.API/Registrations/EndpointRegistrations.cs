using Cafe.API.Endpoints.Category;
using Cafe.API.Endpoints.Example;
using Cafe.API.Endpoints.Histories;
using Cafe.API.Endpoints.Products;

namespace Cafe.API.Registrations
{
    public static class EndpointRegistrations
    {

        public static void RegisterEndpoints(this IEndpointRouteBuilder app)
        {
            app.RegisterCategoryEndpoints();
            app.RegisterProductEndpoints();
            app.RegisterHistoryEndpoints();
            app.RegisterExampleEndpoints();

        }





    }
}
