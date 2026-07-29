namespace MoveLens.API.Requests.Restaurants
{
    public sealed record CreateRestaurantRequest(
        Guid GovernorateId,
        string Name,
        string Description,
        string PhoneNumber,
        string? Address,
        string? OpeningHours,
        List<string> PhotoUrls);
}
