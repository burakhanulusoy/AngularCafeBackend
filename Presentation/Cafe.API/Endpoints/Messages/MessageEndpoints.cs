using Cafe.Application.Base;
using Cafe.Application.Features.Commands.MessageCommands;
using Cafe.Application.Features.Queries.MessageQueries;
using Cafe.Application.Features.Results.MessageResults;
using MediatR;

namespace Cafe.API.Endpoints.Messages
{
    public static class MessageEndpoints
    {
        public static void RegisterMessageEndpoints(this IEndpointRouteBuilder app)
        {
            var messages = app.MapGroup("/messages").WithTags("Messages");

            // GET /messages → admin: bütün mesajlar (en yeni üstte)
            messages.MapGet(string.Empty, async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetMessagesQuery());
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<List<GetMessagesQueryResult>>>(StatusCodes.Status200OK);


            // GET /messages/{id} → admin: mesaj detayı
            messages.MapGet("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new GetMessageByIdQuery(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.NotFound(response);
            })
            .Produces<BaseResult<GetMessageByIdQueryResult>>(StatusCodes.Status200OK)
            .Produces<BaseResult<GetMessageByIdQueryResult>>(StatusCodes.Status404NotFound);


            // POST /messages → kullanıcı: sitedeki formdan mesaj gönderme
            messages.MapPost(string.Empty, async (CreateMessageCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // PATCH /messages/status → admin: mesaj durumunu değiştirme
            messages.MapPatch("status", async (UpdateMessageStatusCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // DELETE /messages/{id} → admin: mesajı silme
            messages.MapDelete("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new RemoveMessageCommand(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);
        }
    }
}