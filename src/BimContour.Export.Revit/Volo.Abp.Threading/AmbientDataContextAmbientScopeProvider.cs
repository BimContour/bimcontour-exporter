using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Volo.Abp.Threading;

internal class AmbientDataContextAmbientScopeProvider<T> : IAmbientScopeProvider<T>
{
	private class ScopeItem
	{
		public string Id { get; }

		public ScopeItem? Outer { get; }

		public T Value { get; }

		public ScopeItem(T value, ScopeItem? outer = null)
		{
			Id = Guid.NewGuid().ToString();
			Value = value;
			Outer = outer;
		}
	}

	private static readonly ConcurrentDictionary<string, ScopeItem> ScopeDictionary = new ConcurrentDictionary<string, ScopeItem>();

	private readonly IAmbientDataContext _dataContext;

	public ILogger<AmbientDataContextAmbientScopeProvider<T>> Logger { get; set; }

	public AmbientDataContextAmbientScopeProvider(IAmbientDataContext dataContext)
	{
		Check.NotNull(dataContext, "dataContext");
		_dataContext = dataContext;
		Logger = NullLogger<AmbientDataContextAmbientScopeProvider<T>>.Instance;
	}

	public T? GetValue(string contextKey)
	{
		ScopeItem currentItem = GetCurrentItem(contextKey);
		if (currentItem == null)
		{
			return default;
		}
		return currentItem.Value;
	}

	public IDisposable BeginScope(string contextKey, T value)
	{
		ScopeItem scopeItem = new ScopeItem(value, GetCurrentItem(contextKey));
		if (!ScopeDictionary.TryAdd(scopeItem.Id, scopeItem))
		{
			throw new AbpException("Can not add item! ScopeDictionary.TryAdd returns false!");
		}
		_dataContext.SetData(contextKey, scopeItem.Id);
		return new DisposeAction<(ConcurrentDictionary<string, ScopeItem>, ScopeItem, IAmbientDataContext, string)>(((ConcurrentDictionary<string, ScopeItem>, ScopeItem, IAmbientDataContext, string) state) =>
		{
			var (concurrentDictionary, value2, ambientDataContext, key) = state;
			concurrentDictionary.TryRemove(value2.Id, out value2);
			if (value2 != null)
			{
				if (value2.Outer == null)
				{
					ambientDataContext.SetData(key, null);
				}
				else
				{
					ambientDataContext.SetData(key, value2.Outer.Id);
				}
			}
		}, (ScopeDictionary, scopeItem, _dataContext, contextKey));
	}

	private ScopeItem? GetCurrentItem(string contextKey)
	{
		if (!(_dataContext.GetData(contextKey) is string key))
		{
			return null;
		}
		return ScopeDictionary.GetOrDefault(key);
	}
}
