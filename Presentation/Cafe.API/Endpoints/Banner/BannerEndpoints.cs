using Cafe.Application.Base;
using Cafe.Application.Features.Commands.BannerCommands;
using Cafe.Application.Features.Queries.BannerQueries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Cafe.API.Endpoints.Banner
{
    public static class BannerEndpoints
    {

        public static void RegisterBannerEndpoints(this IEndpointRouteBuilder app)
        {

            var banners = app.MapGroup("/banners").WithTags("Banners");


            banners.MapGet(string.Empty, async (IMediator mediator) =>
            {

                var response = await mediator.Send(new GetBannersQuery());

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            });


            banners.MapGet("{id:guid}", async (IMediator mediator, Guid Id) =>
            {

                var response = await mediator.Send(new GetBannerByIdQuery(Id));

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            });

            banners.MapPost(string.Empty, async (IMediator mediator, [FromForm] CreateBannerCommand command) =>
            {

                var response = await mediator.Send(command);

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            }).DisableAntiforgery();



            // FORM-DATA --> Multipart/form-data


            banners.MapPut(string.Empty, async (IMediator mediator, [FromForm] UpdateBannerCommand command) =>
            {

                var response = await mediator.Send(command);

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            }).DisableAntiforgery()
            .Produces<BaseResult<object>>(StatusCodes.Status200OK)
            .Produces<BaseResult<object>>(StatusCodes.Status400BadRequest); ;


            banners.MapDelete("{id:guid}", async (IMediator mediator, Guid Id) =>
            {

                var response = await mediator.Send(new RemoveBannerCommand(Id));

                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            });




        }


    }
}
