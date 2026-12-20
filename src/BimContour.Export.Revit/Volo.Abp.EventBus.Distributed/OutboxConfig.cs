using System;

namespace Volo.Abp.EventBus.Distributed;

internal class OutboxConfig
{
	private string _databaseName;

	public string Name { get; }

	public string DatabaseName
	{
		get
		{
			return _databaseName;
		}
		set
		{
			_databaseName = Check.NotNullOrWhiteSpace(value, "DatabaseName");
		}
	}

	public Type ImplementationType { get; set; }

	public Func<Type, bool>? Selector { get; set; }

	public bool IsSendingEnabled { get; set; } = true;

	public OutboxConfig(string name)
	{
		Name = Check.NotNullOrWhiteSpace(name, "name");
	}
}
