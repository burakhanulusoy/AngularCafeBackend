namespace Cafe.Application.Features.Results.ProductResults;

public record GetProductsQueryResult(Guid Id,
                                        string Name,
                                        decimal Price,
                                        string Description,
                                        string ImageUrl);
