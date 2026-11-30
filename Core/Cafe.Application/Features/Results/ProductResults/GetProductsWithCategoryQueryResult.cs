using Cafe.Application.Features.Results.CategoryResults;

namespace Cafe.Application.Features.Results.ProductResults;

public record GetProductsWithCategoryQueryResult(Guid Id,
                                        string Name,
                                        decimal Price,
                                        string Description,
                                        string ImageUrl,
                                        GetCategoryByIdQueryResult Category,
                                        Guid CategoryId);

