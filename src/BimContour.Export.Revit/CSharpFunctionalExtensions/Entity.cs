namespace CSharpFunctionalExtensions;

internal abstract class Entity<TId>
{
	public virtual TId Id { get; protected set; }

	protected Entity()
	{
	}

	protected Entity(TId id)
	{
		Id = id;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Entity<TId> entity))
		{
			return false;
		}
		if ((object)this == entity)
		{
			return true;
		}
		if (ValueObject.GetUnproxiedType(this) != ValueObject.GetUnproxiedType(entity))
		{
			return false;
		}
		if (IsTransient() || entity.IsTransient())
		{
			return false;
		}
		return Id.Equals(entity.Id);
	}

	private bool IsTransient()
	{
		return Id == null || Id.Equals(default(TId));
	}

	public static bool operator ==(Entity<TId> a, Entity<TId> b)
	{
		if ((object)a == null && (object)b == null)
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(Entity<TId> a, Entity<TId> b)
	{
		return !(a == b);
	}

	public override int GetHashCode()
	{
		return (ValueObject.GetUnproxiedType(this).ToString() + Id).GetHashCode();
	}
}
internal abstract class Entity : Entity<long>
{
	protected Entity()
	{
	}

	protected Entity(long id)
		: base(id)
	{
	}
}
