using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Errors;

namespace MoveLens.Domain.Transport.Entities;


public sealed class Governorate : Entity
{
    public string Name { get; private set; } = default!;
    public bool IsActive { get; private set; }

    private Governorate() { }

    private Governorate(Guid id, string name) : base(id)
    {
        Name = name;
        IsActive = true;
    }

    public static Result<Governorate> Create(string? name, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return TransportErrors.Governorate.NameRequired;

        return new Governorate(id ?? Guid.NewGuid(), name.Trim());
    }

    public Result<Updated> Update(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return TransportErrors.Governorate.NameRequired;

        Name = name.Trim();
        return Result.Updated;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}