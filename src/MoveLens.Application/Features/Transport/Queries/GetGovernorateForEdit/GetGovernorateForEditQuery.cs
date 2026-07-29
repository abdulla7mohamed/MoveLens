using MediatR;
using MoveLens.Domain.Common.Results;
using MoveLens.Application.Features.Transport.Dtos;

namespace MoveLens.Application.Features.Transport.Queries.GetGovernorateForEdit;

public sealed record GetGovernorateForEditQuery(Guid Id) : IRequest<Result<UpdateGovernorateDto>>;
