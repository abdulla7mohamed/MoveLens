
using MediatR;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Users.Abstraction;
using System.Diagnostics;

namespace MoveLens.Application.Features.Home.Queries;

public sealed class GetHomeScreenQueryHandler(
    IPlaceRepository placeRepo,
    IRestaurantRepository restaurantRepo,
    IGovernorateRepository governorateRepo,
    IUserRepository userRepo,
    IUser currentUser)
    : IRequestHandler<GetHomeScreenQuery, Result<HomeScreenDto>>
{
    private static readonly ActivitySource ActivitySource =
        new("MoveLens.Application");

    // ==========================================
    // OpenTelemetry Tracing Helper
    // ==========================================

    private static async Task<T> TraceRepositoryAsync<T>(
        string operationName,
        Func<Task<T>> operation)
    {
        using var activity = ActivitySource.StartActivity(
            operationName,
            ActivityKind.Internal);

        activity?.SetTag("movelens.layer", "Repository");

        try
        {
            return await operation();
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error);
            activity?.SetTag("error.type", ex.GetType().FullName);

            throw;
        }
    }

    // ==========================================
    // Home Screen Handler
    // ==========================================

    public async Task<Result<HomeScreenDto>> Handle(
        GetHomeScreenQuery query,
        CancellationToken ct)
    {
        var banner = new HeroBannerDto(
            Title: "Movlens",
            Subtitle: "Your smart guide to Egypt",
            CtaText: "Explore Now",
            ImageUrl: "https://movelens.runasp.net/images/home.jpeg");

        // STEP 1: Restaurant Repository

        var restaurants = await TraceRepositoryAsync(
            "RestaurantRepository.GetByGovernorateAsync",
            () => restaurantRepo.GetByGovernorateAsync(
                query.GovernorateId,
                ct));

        var now = DateTime.UtcNow;

        var restaurantCards = restaurants
            .OrderByDescending(r => r.AverageRating)
            .Take(4)
            .Select(r =>
            {
                var activeOffer = r.Offers
                    .Where(o => o.ExpiresAt == null || o.ExpiresAt > now)
                    .OrderByDescending(o => o.DiscountPercent)
                    .FirstOrDefault();

                bool isOpen = IsOpenNow(r.OpeningHours);

                return new RestaurantCardDto(
                    Id: r.Id,
                    Name: r.Name,
                    CoverPhotoUrl: r.PhotoUrls.FirstOrDefault(),
                    Address: r.Address,
                    OpeningHours: r.OpeningHours,
                    IsOpenNow: isOpen,
                    AverageRating: Math.Round(r.AverageRating, 1),
                    RatingCount: r.RatingCount,
                    DiscountPercent: (int?)activeOffer?.DiscountPercent,
                    HasActiveOffers: activeOffer is not null,
                    StatusLabel: isOpen
                        ? "Open Now · Restaurant"
                        : "Closed Now · Restaurant");
            })
            .ToList();

        // STEP 2: User Repository

        var user = string.IsNullOrWhiteSpace(currentUser.Id)
            ? null
            : await TraceRepositoryAsync(
                "UserRepository.FindByIdentityIdAsync",
                () => userRepo.FindByIdentityIdAsync(
                    currentUser.Id,
                    ct));

        var userMoods =
            user?.Preferences.PreferredMoods ?? [OutingMood.Family];

        var firstMood = userMoods.FirstOrDefault();

        // STEP 3: Place Repository

        var moodPlaces = await TraceRepositoryAsync(
            "PlaceRepository.GetByMoodAsync",
            () => placeRepo.GetByMoodAsync(
                query.GovernorateId,
                firstMood,
                ct));

        var topPlace = moodPlaces
            .OrderByDescending(p => p.AverageRating)
            .FirstOrDefault();

        // STEP 4: Governorate Repository

        var governorate = await TraceRepositoryAsync(
            "GovernorateRepository.GetByIdAsync",
            () => governorateRepo.GetByIdAsync(
                query.GovernorateId,
                ct));

        TripOfDaySummaryDto? suggestedTrip = topPlace is not null
            ? new TripOfDaySummaryDto(
                Title: $"A Day in {governorate?.Name ?? topPlace.Name}",
                Description: $"A perfect {firstMood} day within your budget",
                DurationHours: 6,
                TotalCost: user?.Preferences.MaxBudget ?? 200m,
                CoverImageUrl: topPlace.PhotoUrls.FirstOrDefault(),
                MoodLabel: firstMood.ToString())
            : null;

        // STEP 5: Build Mood Cards

        var moodCards = new List<MoodCardDto>
        {
            new(
                OutingMood.Youthful,
                "Youthful",
                "Fun & Energetic Places for Youth",
                "https://movelens.runasp.net/images/youthful.jpeg"),

            new(
                OutingMood.Family,
                "Family",
                "Family & Kid-Friendly Places",
                "https://movelens.runasp.net/images/family.jpeg"),

            new(
                OutingMood.Romantic,
                "Romantic",
                "Fun & Energetic Places for Youth",
                "https://movelens.runasp.net/images/Romantic.jpeg"),

            new(
                OutingMood.Calm,
                "Calm",
                "Peaceful & Relaxing Places",
                "https://movelens.runasp.net/images/calm.jpeg"),
        };

        return new HomeScreenDto(
            HeroBanner: banner,
            TopRestaurants: restaurantCards,
            SuggestedTrip: suggestedTrip,
            ExploreByMood: moodCards);
    }

    // ==========================================
    // Helper Methods
    // ==========================================

    private static bool IsOpenNow(string? openingHours)
    {
        if (string.IsNullOrWhiteSpace(openingHours))
            return true;

        try
        {
            var parts = openingHours.Split('-');

            if (parts.Length != 2)
                return true;

            var open = DateTime.Parse(parts[0].Trim());
            var close = DateTime.Parse(parts[1].Trim());
            var now = DateTime.Now;

            var openTime = new TimeSpan(open.Hour, open.Minute, 0);
            var closeTime = new TimeSpan(close.Hour, close.Minute, 0);
            var nowTime = now.TimeOfDay;

            return nowTime >= openTime && nowTime <= closeTime;
        }
        catch
        {
            return true;
        }
    }
}
