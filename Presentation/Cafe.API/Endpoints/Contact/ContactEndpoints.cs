using Cafe.Application.Base;
using Cafe.Application.Features.Commands.ContactCommands;
using Cafe.Application.Features.Queries.ContactQueries;
using Cafe.Application.Features.Results.ContactResults;
using MediatR;

namespace Cafe.API.Endpoints.Contacts
{
    public static class ContactEndpoints
    {
        public static void RegisterContactEndpoints(this IEndpointRouteBuilder app)
        {
            var contacts = app.MapGroup("/contacts").WithTags("Contacts");

            // GET /contacts
            contacts.MapGet(string.Empty, async (IMediator mediator) =>
            {
                var response = await mediator.Send(new GetContactsQuery());
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<List<GetContactsQueryResult>>>(StatusCodes.Status200OK);


            // GET /contacts/{id}
            contacts.MapGet("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new GetContactByIdQuery(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.NotFound(response);
            })
            .Produces<BaseResult<GetContactByIdQueryResult>>(StatusCodes.Status200OK)
            .Produces<BaseResult<GetContactByIdQueryResult>>(StatusCodes.Status404NotFound);


            // POST /contacts  (JSON)
            contacts.MapPost(string.Empty, async (CreateContactCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // PUT /contacts  (JSON)
            contacts.MapPut(string.Empty, async (UpdateContactCommand command, IMediator mediator) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);


            // DELETE /contacts/{id}
            contacts.MapDelete("{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var response = await mediator.Send(new RemoveContactCommand(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            })
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest);
        }
    }
}