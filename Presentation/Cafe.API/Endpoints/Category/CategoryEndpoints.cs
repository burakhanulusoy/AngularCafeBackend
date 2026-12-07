using Cafe.Application.Base;
using Cafe.Application.Features.Commands.CategoryCommands;
using Cafe.Application.Features.Queries.CategoryQueries;
using Cafe.Application.Features.Results.CategoryResults;
using MediatR;

namespace Cafe.API.Endpoints.Category
{
    public static class CategoryEndpoints
    {

        public static void RegisterCategoryEndpoints(this IEndpointRouteBuilder app)
        {

            var categories = app.MapGroup("/categories").WithTags("Categories");


            categories.MapGet(string.Empty, async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetCategoriesQuery());

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);



            }).Produces<BaseResult<List<GetCategoriesQueryResult>>>(StatusCodes.Status200OK);



            categories.MapGet("{id:guid}", async (Guid id, IMediator mediator) =>
            {

                var response = await mediator.Send(new GetCategoryByIdQuery(id));

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

            }).Produces<BaseResult<GetCategoryByIdQueryResult>>(StatusCodes.Status200OK)
              .Produces<BaseResult<GetCategoryByIdQueryResult>>(StatusCodes.Status404NotFound);


            categories.MapPost(string.Empty, async (IMediator mediator, CreateCategoryCommand command) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
               .Produces<BaseResult<object>>(StatusCodes.Status200OK)
               .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);



            categories.MapPut(string.Empty, async (IMediator mediator, UpdateCategoryCommand command) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
              .Produces<BaseResult<object>>(StatusCodes.Status200OK)
              .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);



            categories.MapDelete("{id:guid}", async (IMediator mediator, Guid id) =>
            {
                var response = await mediator.Send(new RemoveCategoryCommand(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
               .Produces<BaseResult<object>>(StatusCodes.Status200OK)
              .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            categories.MapGet("with-products", async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetCategoriesWithProductsQuery());

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);


            }).Produces<BaseResult<List<GetCategoriesWithProductsQueryResult>>>(StatusCodes.Status200OK);


        }
















    }
}
