using System;

namespace Volo.Abp.EventBus.Distributed;

internal class InboxConfig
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

	public Func<Type, bool>? EventSelector { get; set; }

	public Func<Type, bool>? HandlerSelector { get; set; }

	public bool IsProcessingEnabled { get; set; } = true;

	public InboxConfig(string name)
	{
		Name = Check.NotNullOrWhiteSpace(name, "name");
	}
}
