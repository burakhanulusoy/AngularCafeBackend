namespace Cafe.Application.Features.Results.ExampleResults;

public record GetExampleByIdQueryResult(Guid Id, string Name, string ImageUrl);