using Cafe.Application.Features.Results.ProductResults;

namespace Cafe.Application.Features.Results.CategoryResults;

public record GetCategoriesWithProductsQueryResult(Guid Id,
                                                   string Name,
                                                   IList<GetProductsQueryResult> Products);
