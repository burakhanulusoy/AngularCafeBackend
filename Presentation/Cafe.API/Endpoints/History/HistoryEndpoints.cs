using Cafe.Application.Base;
using Cafe.Application.Features.Commands.HistoryCommands;
using Cafe.Application.Features.Queries.HistoryQueries;
using Cafe.Application.Features.Results.HistoryResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Cafe.API.Endpoints.Histories
{
    public static class HistoryEndpoints
    {
        public static void RegisterHistoryEndpoints(this IEndpointRouteBuilder app)
        {
            var histories = app.MapGroup("/histories").WithTags("Histories");

            // GET /histories
            histories.MapGet(string.Empty, async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetHistoriesQuery());
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<List<GetHistoriesQueryResult>>>(StatusCodes.Status200OK);


            // GET /histories/{id}
            histories.MapGet("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new GetHistoryByIdQuery(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.NotFound(response);
            })
            .Produces<BaseResult<GetHistoryByIdQueryResult>>(StatusCodes.Status200OK)
            .Produces<BaseResult<GetHistoryByIdQueryResult>>(StatusCodes.Status404NotFound);


            // POST /histories  (form-data, resim zorunlu)
            histories.MapPost(string.Empty, async ([FromForm] CreateHistoryCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .DisableAntiforgery()
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // PUT /histories  (form-data, resim isteğe bağlı)
            histories.MapPut(string.Empty, async ([FromForm] UpdateHistoryCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .DisableAntiforgery()
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // DELETE /histories/{id}
            histories.MapDelete("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new RemoveHistoryCommand(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);
        }
    }
}