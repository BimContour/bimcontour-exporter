using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Logging;

internal readonly struct EventId : IEquatable<EventId>
{
	public int Id { get; }

	public string? Name { get; }

	public static implicit operator EventId(int i)
	{
		return new EventId(i);
	}

	public static bool operator ==(EventId left, EventId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EventId left, EventId right)
	{
		return !left.Equals(right);
	}

	public EventId(int id, string? name = null)
	{
		Id = id;
		Name = name;
	}

	public override string ToString()
	{
		return Name ?? Id.ToString();
	}

	public bool Equals(EventId other)
	{
		return Id == other.Id;
	}

	public override bool Equals([_003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENotNullWhen(true)] object? obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is EventId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Id;
	}
}
