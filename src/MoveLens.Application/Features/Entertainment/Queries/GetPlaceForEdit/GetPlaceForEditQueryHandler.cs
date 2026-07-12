using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Errors;
using AutoMapper;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaceForEdit;

public sealed class GetPlaceForEditQueryHandler(
    IPlaceRepository placeRepository,
    IMapper mapper)
    : IRequestHandler<GetPlaceForEditQuery, Result<UpdatePlaceDto>>
{
    public async Task<Result<UpdatePlaceDto>> Handle(GetPlaceForEditQuery request, CancellationToken cancellationToken)
    {
        var place = await placeRepository.GetByIdAsync(request.Id, cancellationToken);
        if (place is null)
            return PlaceErrors.NotFound(request.Id);

        return mapper.Map<UpdatePlaceDto>(place);
    }
}
