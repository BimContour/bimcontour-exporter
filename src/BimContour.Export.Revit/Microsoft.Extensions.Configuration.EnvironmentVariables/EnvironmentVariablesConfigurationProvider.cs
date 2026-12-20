using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Extensions.Configuration.EnvironmentVariables;

internal class EnvironmentVariablesConfigurationProvider : ConfigurationProvider
{
	private const string MySqlServerPrefix = "MYSQLCONNSTR_";

	private const string SqlAzureServerPrefix = "SQLAZURECONNSTR_";

	private const string SqlServerPrefix = "SQLCONNSTR_";

	private const string CustomConnectionStringPrefix = "CUSTOMCONNSTR_";

	private const string PostgreSqlServerPrefix = "POSTGRESQLCONNSTR_";

	private const string ApiHubPrefix = "APIHUBCONNSTR_";

	private const string DocDbPrefix = "DOCDBCONNSTR_";

	private const string EventHubPrefix = "EVENTHUBCONNSTR_";

	private const string NotificationHubPrefix = "NOTIFICATIONHUBCONNSTR_";

	private const string RedisCachePrefix = "REDISCACHECONNSTR_";

	private const string ServiceBusPrefix = "SERVICEBUSCONNSTR_";

	private readonly string _prefix;

	private readonly string _normalizedPrefix;

	public EnvironmentVariablesConfigurationProvider()
	{
		_prefix = string.Empty;
		_normalizedPrefix = string.Empty;
	}

	public EnvironmentVariablesConfigurationProvider(string? prefix)
	{
		_prefix = prefix ?? string.Empty;
		_normalizedPrefix = Normalize(_prefix);
	}

	public override void Load()
	{
		Load(Environment.GetEnvironmentVariables());
	}

	public override string ToString()
	{
		string text = GetType().Name;
		if (!string.IsNullOrEmpty(_prefix))
		{
			text = text + " Prefix: '" + _prefix + "'";
		}
		return text;
	}

	internal void Load(IDictionary envVariables)
	{
		Dictionary<string, string> data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		IDictionaryEnumerator dictionaryEnumerator = envVariables.GetEnumerator();
		try
		{
			while (dictionaryEnumerator.MoveNext())
			{
				string text = (string)dictionaryEnumerator.Entry.Key;
				string value = (string)dictionaryEnumerator.Entry.Value;
				if (text.StartsWith("MYSQLCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "MYSQLCONNSTR_", "MySql.Data.MySqlClient", text, value);
				}
				else if (text.StartsWith("SQLAZURECONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "SQLAZURECONNSTR_", "System.Data.SqlClient", text, value);
				}
				else if (text.StartsWith("SQLCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "SQLCONNSTR_", "System.Data.SqlClient", text, value);
				}
				else if (text.StartsWith("POSTGRESQLCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "POSTGRESQLCONNSTR_", "Npgsql", text, value);
				}
				else if (text.StartsWith("APIHUBCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "APIHUBCONNSTR_", null, text, value);
				}
				else if (text.StartsWith("DOCDBCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "DOCDBCONNSTR_", null, text, value);
				}
				else if (text.StartsWith("EVENTHUBCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "EVENTHUBCONNSTR_", null, text, value);
				}
				else if (text.StartsWith("NOTIFICATIONHUBCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "NOTIFICATIONHUBCONNSTR_", null, text, value);
				}
				else if (text.StartsWith("REDISCACHECONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "REDISCACHECONNSTR_", null, text, value);
				}
				else if (text.StartsWith("SERVICEBUSCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "SERVICEBUSCONNSTR_", null, text, value);
				}
				else if (text.StartsWith("CUSTOMCONNSTR_", StringComparison.OrdinalIgnoreCase))
				{
					HandleMatchedConnectionStringPrefix(data, "CUSTOMCONNSTR_", null, text, value);
				}
				else
				{
					AddIfNormalizedKeyMatchesPrefix(data, Normalize(text), value);
				}
			}
		}
		finally
		{
			IDisposable disposable = dictionaryEnumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		Data = data;
	}

	private void HandleMatchedConnectionStringPrefix(Dictionary<string, string> data, string connectionStringPrefix, string provider, string fullKey, string value)
	{
		string text = Normalize(fullKey.Substring(connectionStringPrefix.Length));
		AddIfNormalizedKeyMatchesPrefix(data, "ConnectionStrings:" + text, value);
		if (provider != null)
		{
			AddIfNormalizedKeyMatchesPrefix(data, "ConnectionStrings:" + text + "_ProviderName", provider);
		}
	}

	private void AddIfNormalizedKeyMatchesPrefix(Dictionary<string, string> data, string normalizedKey, string value)
	{
		if (normalizedKey.StartsWith(_normalizedPrefix, StringComparison.OrdinalIgnoreCase))
		{
			data[normalizedKey.Substring(_normalizedPrefix.Length)] = value;
		}
	}

	private static string Normalize(string key)
	{
		return key.Replace("__", ConfigurationPath.KeyDelimiter);
	}
}
