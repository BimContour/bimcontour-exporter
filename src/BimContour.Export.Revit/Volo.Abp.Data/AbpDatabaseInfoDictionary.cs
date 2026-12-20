using System;
using System.Collections.Generic;

namespace Volo.Abp.Data;

internal class AbpDatabaseInfoDictionary : Dictionary<string, AbpDatabaseInfo>
{
	private Dictionary<string, AbpDatabaseInfo> ConnectionIndex { get; set; }

	public AbpDatabaseInfoDictionary()
	{
		ConnectionIndex = new Dictionary<string, AbpDatabaseInfo>();
	}

	public AbpDatabaseInfo? GetMappedDatabaseOrNull(string connectionStringName)
	{
		return ConnectionIndex.GetOrDefault(connectionStringName);
	}

	public AbpDatabaseInfoDictionary Configure(string databaseName, Action<AbpDatabaseInfo> configureAction)
	{
		AbpDatabaseInfo orAdd = this.GetOrAdd(databaseName, () => new AbpDatabaseInfo(databaseName));
		configureAction(orAdd);
		return this;
	}

	public void RefreshIndexes()
	{
		ConnectionIndex = new Dictionary<string, AbpDatabaseInfo>();
		foreach (AbpDatabaseInfo value in Values)
		{
			foreach (string mappedConnection in value.MappedConnections)
			{
				if (ConnectionIndex.ContainsKey(mappedConnection))
				{
					throw new AbpException("A connection name can not map to multiple databases: " + mappedConnection + ".");
				}
				ConnectionIndex[mappedConnection] = value;
			}
		}
	}
}
