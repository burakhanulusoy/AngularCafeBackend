using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.ExampleQueries;
using Cafe.Application.Features.Results.ExampleResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ExampleHandlers
{
    public class GetExamplesQueryHandler(IGenericRepository<Example> genericRepository) : IRequestHandler<GetExamplesQuery, BaseResult<List<GetExamplesQueryResult>>>
    {
        public async Task<BaseResult<List<GetExamplesQueryResult>>> Handle(GetExamplesQuery request, CancellationToken cancellationToken)
        {
            var example = await genericRepository.GetAllAsync();
            var mappedExample = example.Adapt<List<GetExamplesQueryResult>>();
            return BaseResult<List<GetExamplesQueryResult>>.Success(mappedExample);


        }
    }
}
