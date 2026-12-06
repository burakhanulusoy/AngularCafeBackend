using Cafe.Application.Base;
using Cafe.Application.Features.Commands.ExampleCommands;
using Cafe.Application.Features.Queries.ExampleQueries;
using Cafe.Application.Features.Results.ExampleResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Cafe.API.Endpoints.Example
{
    public static class ExampleEndpoints
    {

        public static void RegisterExampleEndpoints(this IEndpointRouteBuilder app)
        {

            var examples = app.MapGroup("/examples").WithTags("Examples");

            examples.MapGet(string.Empty, async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetExamplesQuery());

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);


            }).Produces<BaseResult<List<GetExamplesQueryResult>>>(StatusCodes.Status200OK);

            examples.MapGet("{id:guid}", async (IMediator mediator, Guid id) =>
            {
                var response = await mediator.Send(new GetExampleByIdQuery(id));

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

            }).Produces<BaseResult<GetExampleByIdQueryResult>>(StatusCodes.Status200OK)
              .Produces<BaseResult<GetExampleByIdQueryResult>>(StatusCodes.Status404NotFound);


            examples.MapPost(string.Empty, async (IMediator mediator, [FromForm] CreateExampleCommand command) =>
            {

                var response = await mediator.Send(command);

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

            }).DisableAntiforgery()
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            examples.MapPut(string.Empty, async (IMediator mediator, [FromForm] UpdateExampleCommand command) =>
            {

                var response = await mediator.Send(command);

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

            }).DisableAntiforgery()
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            examples.MapDelete("{id:guid}", async (IMediator mediator, Guid id) =>
            {
                var response = await mediator.Send(new RemoveExampleCommand(id));

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            }).Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);





        }


    }
}
