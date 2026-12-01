using Cafe.Application.Base;
using Cafe.Application.Features.Commands.ProductCommands;
using Cafe.Application.Features.Queries.ProductQueries;
using Cafe.Application.Features.Results.ProductResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Cafe.API.Endpoints.Products
{
    public static class ProductEndpoints
    {
        public static void RegisterProductEndpoints(this IEndpointRouteBuilder app)
        {
            var products = app.MapGroup("/products").WithTags("Products");

            // GET /products
            products.MapGet(string.Empty, async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetProductsQuery());
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<List<GetProductsQueryResult>>>(StatusCodes.Status200OK);


            // GET /products/with-category
            products.MapGet("with-category", async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetProductsWithCategoryQuery());
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<List<GetProductsWithCategoryQueryResult>>>(StatusCodes.Status200OK);


            // GET /products/{id}
            products.MapGet("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new GetProductByIdQuery(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.NotFound(response);
            })
            .Produces<BaseResult<GetProductByIdQueryResult>>(StatusCodes.Status200OK)
            .Produces<BaseResult<GetProductByIdQueryResult>>(StatusCodes.Status404NotFound);


            // POST /products  (form-data, fotoğraf zorunlu)
            products.MapPost(string.Empty, async ([FromForm] CreateProductCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .DisableAntiforgery()
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // PUT /products  (form-data, fotoğraf isteğe bağlı)
            products.MapPut(string.Empty, async ([FromForm] UpdateProductCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .DisableAntiforgery()
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // DELETE /products/{id}
            products.MapDelete("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new RemoveProductCommand(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);
        }
    }
}