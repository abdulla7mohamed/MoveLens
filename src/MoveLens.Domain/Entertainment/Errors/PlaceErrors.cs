using MoveLens.Domain.Common.Results;

namespace MoveLens.Domain.Entertainment.Errors;

public static class PlaceErrors
{
    public static Error InvalidGovernorate =>
        Error.Validation("Place.InvalidGovernorate", "A valid governorate ID is required.");

    public static Error NameRequired =>
        Error.Validation("Place.NameRequired", "Place name is required.");

    public static Error DescriptionRequired =>
        Error.Validation("Place.DescriptionRequired", "Place description is required.");

    public static Error InvalidCoordinates =>
        Error.Validation("Place.InvalidCoordinates",
            "Latitude must be between -90 and 90, longitude between -180 and 180.");

    public static Error MoodsRequired =>
        Error.Validation("Place.MoodsRequired", "At least one mood is required.");

    public static Error InvalidRating =>
        Error.Validation("Place.InvalidRating", "Rating must be between 1 and 5.");

    public static Error AlreadyRated =>
        Error.Conflict("Place.AlreadyRated", "You have already rated this place.");

    public static Error NotFound(Guid id) =>
        Error.NotFound("Place.NotFound", $"Place '{id}' was not found.");
}