using MediatR;
using MoveLens.Application.Features.Ai.Dtos;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.AI.Queries.GetAiPlaces;


public sealed record GetAiPlacesQuery(string City, string? PlaceType)
    : IRequest<Result<List<AiPlaceDto>>>;
