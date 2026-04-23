namespace MoveLens.API.Requests.Transport
{
    public sealed record CreateStationRequest(
        Guid GovernorateId,
        string Name,
        double Latitude,
        double Longitude);
}
