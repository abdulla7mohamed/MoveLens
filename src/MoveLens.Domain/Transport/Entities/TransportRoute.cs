using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Enums;
using MoveLens.Domain.Transport.Errors;
using static System.Collections.Specialized.BitVector32;

namespace MoveLens.Domain.Transport.Entities;

public sealed class TransportRoute : AuditableEntity
{
    public Guid FromStationId { get; private set; }
    public int WaitingTimeMinutes { get; set; }
    public Station FromStation { get; private set; } = default!;
    public Guid ToStationId { get; private set; }
    public Station ToStation { get; private set; } = default!;
    public TransportType TransportType { get; private set; }
    public string Name { get; private set; } = default!;
    public int DurationMinutes { get; private set; }
    public decimal OfficialFareEgp { get; private set; }
    public bool IsActive { get; private set; }

    private TransportRoute() { }

    private TransportRoute(
        Guid id,
        Guid fromStationId, Guid toStationId,
        TransportType transportType,
        string name,
        int durationMinutes,
        decimal officialFareEgp,
        int waitingTimeMinutes
        )
        : base(id)
    {
        FromStationId = fromStationId;
        ToStationId = toStationId;
        TransportType = transportType;
        Name = name;
        DurationMinutes = durationMinutes;
        WaitingTimeMinutes = waitingTimeMinutes;
        OfficialFareEgp = officialFareEgp;
        IsActive = true;
    }

    public static Result<TransportRoute> Create(
        Guid fromStationId,
        Guid toStationId,
        TransportType transportType,
        string? name,
        int durationMinutes,
        decimal officialFareEgp,
        int waitingTimeMinutes)
    {
        if (fromStationId == Guid.Empty || toStationId == Guid.Empty)
            return TransportErrors.Route.InvalidStations;

        if (fromStationId == toStationId)
            return TransportErrors.Route.SameStation;

        if (string.IsNullOrWhiteSpace(name))
            return TransportErrors.Route.NameRequired;

        if (durationMinutes <= 0)
            return TransportErrors.Route.InvalidDuration;

        if (officialFareEgp < 0)
            return TransportErrors.Route.InvalidFare;

        return new TransportRoute(
            Guid.NewGuid(),
            fromStationId,
            toStationId,
            transportType,
            name.Trim(),
            durationMinutes,
            officialFareEgp,
            waitingTimeMinutes);
    }

    public Result<Updated> Update(
        MoveLens.Domain.Transport.Enums.TransportType transportType,
        string? name,
        int durationMinutes,
        decimal officialFareEgp,
        int waitingTimeMinutes)
    {
        if (string.IsNullOrWhiteSpace(name))
            return TransportErrors.Route.NameRequired;

        if (durationMinutes <= 0)
            return TransportErrors.Route.InvalidDuration;

        if (officialFareEgp < 0)
            return TransportErrors.Route.InvalidFare;

        TransportType = transportType;
        Name = name.Trim();
        DurationMinutes = durationMinutes;
        OfficialFareEgp = officialFareEgp;
        WaitingTimeMinutes = waitingTimeMinutes;

        return Result.Updated;
    }

    public Result<Updated> UpdateFare(decimal newFare)
    {
        if (newFare < 0) return TransportErrors.Route.InvalidFare;
        OfficialFareEgp = newFare;
        return Result.Updated;
    }

    public Result<Updated> UpdateDuration(int minutes)
    {
        if (minutes <= 0) return TransportErrors.Route.InvalidDuration;
        DurationMinutes = minutes;
        return Result.Updated;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}