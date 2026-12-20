using System;
using System.Collections.Generic;

namespace Volo.Abp.Data;

internal class DataSeedContext
{
	public Guid? TenantId { get; set; }

	public object? this[string name]
	{
		get
		{
			return Properties.GetOrDefault(name);
		}
		set
		{
			Properties[name] = value;
		}
	}

	public Dictionary<string, object?> Properties { get; }

	public DataSeedContext(Guid? tenantId = null)
	{
		TenantId = tenantId;
		Properties = new Dictionary<string, object>();
	}

	public virtual DataSeedContext WithProperty(string key, object? value)
	{
		Properties[key] = value;
		return this;
	}
}
