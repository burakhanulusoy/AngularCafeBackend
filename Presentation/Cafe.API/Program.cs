using Cafe.API.CustomMiddlewares;
using Cafe.API.Registrations;
using Cafe.Application.Extensions;
using Cafe.Infrastructure.Extensions;
using Cafe.Persistence.Extensions;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddPersistenceServices(builder.Configuration)
                .AddApplicationServices(builder.Configuration)
                .AddInfrastructureServices();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // 
              .AllowAnyHeader()
              .AllowAnyMethod();


    });



});

//enumlarý jsonda yazý olaarak göderiyoruz.

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("AngularPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}
app.UseMiddleware<CustomExceptionHandlingMiddleware>();

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGroup("/api").RegisterEndpoints();
app.Run();
