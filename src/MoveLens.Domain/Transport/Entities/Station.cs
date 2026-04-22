using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Domain.Transport.Entities;

public sealed class Station : AuditableEntity
{
    public Guid GovernorateId { get; private set; }
    public Governorate Governorate { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public int PopularityScore { get; private set; }
    public bool IsActive { get; private set; }

    private Station() { }

    private Station(
        Guid id, Guid governorateId,
        string name,
        double latitude, double longitude)
        : base(id)
    {
        GovernorateId = governorateId;
        Name = name;
        Latitude = latitude;
        Longitude = longitude;
        PopularityScore = 0;
        IsActive = true;
    }

    public static Result<Station> Create(
        Guid governorateId,
        string? name,
        double latitude,
        double longitude)
    {
        if (governorateId == Guid.Empty)
            return TransportErrors.Station.InvalidGovernorate;

        if (string.IsNullOrWhiteSpace(name))
            return TransportErrors.Station.NameRequired;

        if (latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
            return TransportErrors.Station.InvalidCoordinates;

        return new Station(Guid.NewGuid(), governorateId, name.Trim(), latitude, longitude);
    }

    public void UpdatePopularity(int score) => PopularityScore = score;
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
