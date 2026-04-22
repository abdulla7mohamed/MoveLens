using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Transport.Enums;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed record CreateGovernorateCommand(string Name) : IRequest<Result<Guid>>;

