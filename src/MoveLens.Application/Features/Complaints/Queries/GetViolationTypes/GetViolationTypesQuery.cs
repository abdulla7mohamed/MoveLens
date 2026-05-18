using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Complaints.Enums;


namespace MoveLens.Application.Features.Complaints.Queries.GetViolationTypes;

public sealed record GetViolationTypesQuery : IRequest<Result<List<ViolationTypeDto>>>;






