using FluentValidation;
using MediatR;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Errors;

// ══════════════════════════════════════════════════════════════════════════════
// GET /api/transport/governorates
// ══════════════════════════════════════════════════════════════════════════════

namespace MoveLens.Application.Features.Transport.Queries.GetGovernorates;

public sealed record GetGovernoratesQuery : IRequest<Result<List<GovernorateDto>>>;




