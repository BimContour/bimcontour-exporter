using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp.Logging;

internal class DefaultInitLoggerFactory : IInitLoggerFactory
{
	private readonly Dictionary<Type, object> _cache = new Dictionary<Type, object>();

	private readonly List<List<AbpInitLogEntry>> _entryLists = new List<List<AbpInitLogEntry>>();

	public virtual IInitLogger<T> Create<T>()
	{
		return (IInitLogger<T>)_cache.GetOrAdd(typeof(T), () =>
		{
			DefaultInitLogger<T> defaultInitLogger = new DefaultInitLogger<T>();
			_entryLists.Add(defaultInitLogger.Entries);
			return defaultInitLogger;
		});
	}

	public virtual List<AbpInitLogEntry> GetAllEntries()
	{
		return _entryLists.SelectMany((List<AbpInitLogEntry> l) => l).ToList();
	}

	public virtual void ClearAllEntries()
	{
		foreach (List<AbpInitLogEntry> entryList in _entryLists)
		{
			entryList.Clear();
		}
	}
}
