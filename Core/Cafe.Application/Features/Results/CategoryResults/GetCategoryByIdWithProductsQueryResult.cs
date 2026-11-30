using Cafe.Application.Features.Results.ProductResults;

namespace Cafe.Application.Features.Results.CategoryResults;

public record GetCategoryByIdWithProductsQueryResult(Guid Id,
                                                    string Name,
                                                    List<GetProductByIdQueryResult> Products);
