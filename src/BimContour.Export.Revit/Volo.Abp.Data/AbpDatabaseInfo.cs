using System.Collections.Generic;

namespace Volo.Abp.Data;

internal class AbpDatabaseInfo
{
	public string DatabaseName { get; }

	public HashSet<string> MappedConnections { get; }

	public bool IsUsedByTenants { get; set; } = true;

	internal AbpDatabaseInfo(string databaseName)
	{
		DatabaseName = databaseName;
		MappedConnections = new HashSet<string>();
	}

	public void MapConnection(params string[] connectionNames)
	{
		foreach (string item in connectionNames)
		{
			MappedConnections.AddIfNotContains(item);
		}
	}
}
