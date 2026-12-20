using System;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.DependencyInjection;

internal class DependencyAttribute : Attribute
{
	public virtual ServiceLifetime? Lifetime { get; set; }

	public virtual bool TryRegister { get; set; }

	public virtual bool ReplaceServices { get; set; }

	public DependencyAttribute()
	{
	}

	public DependencyAttribute(ServiceLifetime lifetime)
	{
		Lifetime = lifetime;
	}
}
