using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Domain.Transport.Entities;

public sealed class Station : AuditableEntity
{
    public Guid GovernorateId { get; private set; }
    public Governorate Governorate { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public int PopularityScore { get; private set; }
    public bool IsActive { get; private set; }

    private Station() { }

    private Station(
        Guid id, Guid governorateId,
        string name)
        : base(id)
    {
        GovernorateId = governorateId;
        Name = name;
        PopularityScore = 0;
        IsActive = true;
    }

    public static Result<Station> Create(
        Guid governorateId,
        string? name,
        Guid? id = null)
    {
        if (governorateId == Guid.Empty)
            return TransportErrors.Station.InvalidGovernorate;

        if (string.IsNullOrWhiteSpace(name))
            return TransportErrors.Station.NameRequired;

        return new Station(id ?? Guid.NewGuid(), governorateId, name.Trim());
    }

    public Result<Updated> Update(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return TransportErrors.Station.NameRequired;

        Name = name.Trim();
        return Result.Updated;
    }

    public void UpdatePopularity(int score) => PopularityScore = score;
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
