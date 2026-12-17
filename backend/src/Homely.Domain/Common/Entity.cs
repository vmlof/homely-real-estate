namespace Homely.Domain.Common;

public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : struct
{
    public TId Id { get; protected set; }

    public bool Equals(Entity<TId>? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        var comparer = EqualityComparer<TId>.Default;
        return other is not null && other.GetType() == GetType() &&
            !comparer.Equals(Id, default) && comparer.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => obj is Entity<TId> entity && Equals(entity);
    
    public override int GetHashCode() => GetType().GetHashCode();
}
