using System;

namespace Volo.Abp.DependencyInjection;

internal readonly struct ServiceIdentifier : IEquatable<ServiceIdentifier>
{
	public object? ServiceKey { get; }

	public Type ServiceType { get; }

	public ServiceIdentifier(Type serviceType)
	{
		ServiceKey = null;
		ServiceType = serviceType;
	}

	public ServiceIdentifier(object? serviceKey, Type serviceType)
	{
		ServiceKey = serviceKey;
		ServiceType = serviceType;
	}

	public bool Equals(ServiceIdentifier other)
	{
		if (ServiceKey == null && other.ServiceKey == null)
		{
			return ServiceType == other.ServiceType;
		}
		if (ServiceKey != null && other.ServiceKey != null)
		{
			if (ServiceType == other.ServiceType)
			{
				return ServiceKey.Equals(other.ServiceKey);
			}
			return false;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ServiceIdentifier)
		{
			return Equals((ServiceIdentifier)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (ServiceKey == null)
		{
			return ServiceType.GetHashCode();
		}
		return (ServiceType.GetHashCode() * 397) ^ ServiceKey.GetHashCode();
	}
}
