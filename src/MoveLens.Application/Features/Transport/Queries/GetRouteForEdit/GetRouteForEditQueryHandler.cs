using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using AutoMapper;

namespace MoveLens.Application.Features.Transport.Queries.GetRouteForEdit;

public sealed class GetRouteForEditQueryHandler(
    ITransportRouteRepository routeRepository,
    IMapper mapper)
    : IRequestHandler<GetRouteForEditQuery, Result<UpdateRouteDto>>
{
    public async Task<Result<UpdateRouteDto>> Handle(GetRouteForEditQuery request, CancellationToken cancellationToken)
    {
        var route = await routeRepository.GetByIdAsync(request.Id, cancellationToken);
        if (route is null)
            return TransportErrors.Route.NotFound(request.Id);

        return mapper.Map<UpdateRouteDto>(route);
    }
}
