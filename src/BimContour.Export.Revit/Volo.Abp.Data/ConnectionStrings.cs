using System;
using System.Collections.Generic;

namespace Volo.Abp.Data;

[Serializable]
internal class ConnectionStrings : Dictionary<string, string?>
{
	public const string DefaultConnectionStringName = "Default";

	public string? Default
	{
		get
		{
			return this.GetOrDefault("Default");
		}
		set
		{
			base["Default"] = value;
		}
	}
}
