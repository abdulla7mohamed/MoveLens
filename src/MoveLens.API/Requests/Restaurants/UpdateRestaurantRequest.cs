namespace MoveLens.API.Requests.Restaurants;

public sealed record UpdateRestaurantRequest(
    string Name,
    string Description,
    string PhoneNumber,
    string? Address,
    string? OpeningHours,
    List<string> PhotoUrls,
    List<string>? Tags = null,
    List<string>? Facilities = null
);
