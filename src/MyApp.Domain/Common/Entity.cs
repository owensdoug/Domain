using System;

namespace MyApp.Domain.Common
{
    public abstract class Entity
    {
        public Guid Id { get; protected init; }

        protected Entity() => Id = Guid.NewGuid();
        protected Entity(Guid id) => Id = id;

        public override bool Equals(object? obj)
        {
            if (obj is not Entity other) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id != Guid.Empty && Id == other.Id;
        }

        public override int GetHashCode() => HashCode.Combine(GetType(), Id);
    }
}
