using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Features.Ai.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Infrastructure.Settings;

namespace MoveLens.Infrastructure.ExternalServices;

public sealed class AiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AiService> _logger;
    private readonly AiApiSettings _settings;

  
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    public AiService(
        IHttpClientFactory httpClientFactory,
        IOptions<AiApiSettings> options,
        ILogger<AiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("AiApiClient");
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<Result<AiTripPlanResponse>> GetTripPlanAsync(AiTripPlanRequest request, CancellationToken ct)
    {
        try
        {
            var externalRequest = new
            {
                city = request.City,
                budget = request.Budget,
                mood = request.Mood.ToString().ToLowerInvariant() 
            };
            var response = await _httpClient.PostAsJsonAsync("/ai/trip-plan", externalRequest, ct);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("AI Trip Plan failed: {StatusCode} - {Error}", response.StatusCode, error);
                return Error.Failure("Ai.TripPlanFailed", "AI service returned an error.");
            }

            var result = await response.Content.ReadFromJsonAsync<AiTripPlanResponse>(_jsonOptions, ct);

          
            if (result is null)
                return Error.Failure("Ai.TripPlanEmpty", "AI response was empty.");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling AI Trip Plan API.");
            return Error.Unexpected("Ai.TripPlanError", "Failed to contact AI service.");
        }
    }

    public async Task<Result<List<AiPlaceDto>>> GetPlacesAsync(string city, string? placeType, CancellationToken ct)
    {
        try
        {
            var url = string.IsNullOrWhiteSpace(placeType)
                ? $"/ai/places/{city}"
                : $"/ai/places/{city}/{placeType}";

            var response = await _httpClient.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AI Places failed: {StatusCode}", response.StatusCode);
                return Error.Failure("Ai.PlacesFailed", "AI service returned an error.");
            }

            var result = await response.Content.ReadFromJsonAsync<List<AiPlaceDto>>(_jsonOptions, ct);

            
            if (result is null)
                return new List<AiPlaceDto>();

            return result; 
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling AI Places API.");
            return Error.Unexpected("Ai.PlacesError", "Failed to contact AI service.");
        }
    }

    public async Task<Result<AiRouteResponse>> GetRouteAsync(AiRouteRequest request, CancellationToken ct)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/ai/routes", request, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AI Route failed: {StatusCode}", response.StatusCode);
                return Error.Failure("Ai.RouteFailed", "AI service returned an error.");
            }

            var result = await response.Content.ReadFromJsonAsync<AiRouteResponse>(_jsonOptions, ct);

            if (result is null)
                return Error.Failure("Ai.RouteEmpty", "AI response was empty.");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling AI Route API.");
            return Error.Unexpected("Ai.RouteError", "Failed to contact AI service.");
        }
    }
}