using Cafe.API.Endpoints.Category;

namespace Cafe.API.Registrations
{
    public static class EndpointRegistrations
    {

        public static void RegisterEndpoints(this IEndpointRouteBuilder app)
        {
            app.RegisterCategoryEndpoints();


        }





    }
}
