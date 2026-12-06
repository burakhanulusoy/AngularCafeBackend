namespace Cafe.Application.Features.Results.ProductResults;

public record GetProductByIdQueryResult(Guid Id,
                                        string Name,
                                        decimal Price,
                                        string Description,
                                        string ImageUrl,
                                        Guid CategoryId
                                        );
