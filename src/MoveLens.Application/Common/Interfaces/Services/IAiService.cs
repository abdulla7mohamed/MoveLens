using MoveLens.Application.Features.Ai.Dtos;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Common.Interfaces.Services
{
    public interface IAiService
    {
        Task<Result<AiTripPlanResponse>> GetTripPlanAsync(AiTripPlanRequest request, CancellationToken ct = default);
        Task<Result<List<AiPlaceDto>>> GetPlacesAsync(string city, string? placeType = null, CancellationToken ct = default);
        Task<Result<AiRouteResponse>> GetRouteAsync(AiRouteRequest request, CancellationToken ct = default);
    }

}