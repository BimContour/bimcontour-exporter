using System;
using System.Collections.Generic;

namespace Volo.Abp.Data;

internal class AbpDbConnectionOptions
{
	public ConnectionStrings ConnectionStrings { get; set; }

	public AbpDatabaseInfoDictionary Databases { get; set; }

	public AbpDbConnectionOptions()
	{
		ConnectionStrings = new ConnectionStrings();
		Databases = new AbpDatabaseInfoDictionary();
	}

	public string? GetConnectionStringOrNull(string connectionStringName, bool fallbackToDatabaseMappings = true, bool fallbackToDefault = true)
	{
		string orDefault = ConnectionStrings.GetOrDefault(connectionStringName);
		if (!orDefault.IsNullOrEmpty())
		{
			return orDefault;
		}
		if (fallbackToDatabaseMappings)
		{
			AbpDatabaseInfo mappedDatabaseOrNull = Databases.GetMappedDatabaseOrNull(connectionStringName);
			if (mappedDatabaseOrNull != null)
			{
				orDefault = ConnectionStrings.GetOrDefault(mappedDatabaseOrNull.DatabaseName);
				if (!orDefault.IsNullOrEmpty())
				{
					return orDefault;
				}
			}
		}
		if (fallbackToDefault)
		{
			orDefault = ConnectionStrings.Default;
			if (!AbpStringExtensions.IsNullOrWhiteSpace(orDefault))
			{
				return orDefault;
			}
		}
		return null;
	}
}
