namespace JobAutopilot.Domain.Common;

/// <summary>Base type for aggregates identified by a <see cref="Guid"/>. Equality is by identity.</summary>
public abstract class Entity : IEquatable<Entity>
{
    protected Entity(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("Entity id must not be empty.");
        }

        Id = id;
    }

    public Guid Id { get; private set; }

    public bool Equals(Entity? other) =>
        other is not null && other.GetType() == GetType() && other.Id == Id;

    public override bool Equals(object? obj) => Equals(obj as Entity);

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
