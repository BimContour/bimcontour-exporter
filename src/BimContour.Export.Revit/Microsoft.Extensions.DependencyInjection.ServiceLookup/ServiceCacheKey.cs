using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal readonly struct ServiceCacheKey : IEquatable<ServiceCacheKey>
{
	public ServiceIdentifier ServiceIdentifier { get; }

	public int Slot { get; }

	public ServiceCacheKey(object key, Type type, int slot)
	{
		ServiceIdentifier = new ServiceIdentifier(key, type);
		Slot = slot;
	}

	public ServiceCacheKey(ServiceIdentifier type, int slot)
	{
		ServiceIdentifier = type;
		Slot = slot;
	}

	public bool Equals(ServiceCacheKey other)
	{
		if (ServiceIdentifier.Equals(other.ServiceIdentifier))
		{
			return Slot == other.Slot;
		}
		return false;
	}

	public override bool Equals([_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ENotNullWhen(true)] object? obj)
	{
		if (obj is ServiceCacheKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (ServiceIdentifier.GetHashCode() * 397) ^ Slot;
	}
}
