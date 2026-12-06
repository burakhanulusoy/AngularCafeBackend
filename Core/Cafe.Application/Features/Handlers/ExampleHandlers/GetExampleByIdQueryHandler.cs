using Cafe.Application.Base;
using Cafe.Application.Contracts.Persistence;
using Cafe.Application.Features.Queries.ExampleQueries;
using Cafe.Application.Features.Results.ExampleResults;
using Cafe.Domain.Entities;
using Mapster;
using MediatR;

namespace Cafe.Application.Features.Handlers.ExampleHandlers;

public class GetExampleByIdQueryHandler(IGenericRepository<Example> genericRepository) : IRequestHandler<GetExampleByIdQuery, BaseResult<GetExampleByIdQueryResult>>
{
    public async Task<BaseResult<GetExampleByIdQueryResult>> Handle(GetExampleByIdQuery request, CancellationToken cancellationToken)
    {

        var example = await genericRepository.GetByIdAsync(request.Id);

        if (example is null)
        {
            return BaseResult<GetExampleByIdQueryResult>.Fail("example not found");
        }

        var mappedExample = example.Adapt<GetExampleByIdQueryResult>();

        return BaseResult<GetExampleByIdQueryResult>.Success(mappedExample);



    }
}
