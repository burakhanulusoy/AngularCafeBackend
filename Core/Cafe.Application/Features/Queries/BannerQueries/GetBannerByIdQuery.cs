using Cafe.Application.Base;
using Cafe.Application.Features.Results.BannerResults;
using MediatR;

namespace Cafe.Application.Features.Queries.BannerQueries;

public record GetBannerByIdQuery(Guid Id) : IRequest<BaseResult<GetBannerByIdQueryResult>>;