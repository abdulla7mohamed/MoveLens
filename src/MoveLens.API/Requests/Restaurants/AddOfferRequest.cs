namespace MoveLens.API.Requests.Restaurants
{
    public sealed record AddOfferRequest(
        string Title,
        string Details,
        decimal? DiscountPercent,
        DateTime? ExpiresAt);
}
