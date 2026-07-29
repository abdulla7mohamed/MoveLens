using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;
using AutoMapper;

namespace MoveLens.Application.Features.Transport.Queries.GetGovernorateForEdit;

public sealed class GetGovernorateForEditQueryHandler(
    IGovernorateRepository governorateRepository,
    IMapper mapper)
    : IRequestHandler<GetGovernorateForEditQuery, Result<UpdateGovernorateDto>>
{
    public async Task<Result<UpdateGovernorateDto>> Handle(GetGovernorateForEditQuery request, CancellationToken cancellationToken)
    {
        var governorate = await governorateRepository.GetByIdAsync(request.Id, cancellationToken);
        if (governorate is null)
            return TransportErrors.Governorate.NotFound(request.Id);

        return mapper.Map<UpdateGovernorateDto>(governorate);
    }
}
