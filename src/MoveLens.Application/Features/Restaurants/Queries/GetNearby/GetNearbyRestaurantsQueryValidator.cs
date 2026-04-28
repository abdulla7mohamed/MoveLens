using FluentValidation;


namespace MoveLens.Application.Features.Restaurants.Queries.GetNearby;

public sealed class GetNearbyRestaurantsQueryValidator
    : AbstractValidator<GetNearbyRestaurantsQuery>
{
    public GetNearbyRestaurantsQueryValidator()
    {
        RuleFor(x => x.GovernorateId).NotEmpty();
        RuleFor(x => x.UserLat).InclusiveBetween(-90, 90);
        RuleFor(x => x.UserLng).InclusiveBetween(-180, 180);
        RuleFor(x => x.RadiusKm)
            .GreaterThan(0).LessThanOrEqualTo(50)
            .WithMessage("Radius must be between 0 and 50 km.");
    }
}
