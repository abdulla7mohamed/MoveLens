using MoveLens.Domain.Common.Results;

namespace MoveLens.Domain.Restaurants.Errors;

public static class RestaurantErrors
{
    public static Error InvalidGovernorate =>
        Error.Validation("Restaurant.InvalidGovernorate", "A valid governorate ID is required.");

    public static Error NameRequired =>
        Error.Validation("Restaurant.NameRequired", "Restaurant name is required.");

    public static Error DescriptionRequired =>
        Error.Validation("Restaurant.DescriptionRequired", "Restaurant description is required.");

    public static Error PhoneRequired =>
        Error.Validation("Restaurant.PhoneRequired", "Phone number is required.");

    public static Error InvalidCoordinates =>
        Error.Validation("Restaurant.InvalidCoordinates",
            "Latitude must be between -90 and 90, longitude between -180 and 180.");

    public static Error OfferTitleRequired =>
        Error.Validation("Restaurant.OfferTitleRequired", "Offer title is required.");

    public static Error InvalidRating =>
        Error.Validation("Restaurant.InvalidRating", "Rating must be between 1 and 5.");

    public static Error AlreadyRated =>
        Error.Conflict("Restaurant.AlreadyRated", "You have already rated this restaurant.");

    public static Error NotFound(Guid id) =>
        Error.NotFound("Restaurant.NotFound", $"Restaurant '{id}' was not found.");
}