using System;
using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.StaticDefinitions;

internal class StaticDefinitionCache<TKey, TValue> : IStaticDefinitionCache<TKey, TValue>
{
	private Lazy<Task<TValue>>? _lazy;

	public virtual async Task<TValue> GetOrCreateAsync(Func<Task<TValue>> factory)
	{
		Lazy<Task<TValue>> lazy = _lazy;
		if (lazy != null)
		{
			return await lazy.Value.ConfigureAwait(continueOnCapturedContext: false);
		}
		Lazy<Task<TValue>> lazy2 = new Lazy<Task<TValue>>(factory, LazyThreadSafetyMode.ExecutionAndPublication);
		lazy = Interlocked.CompareExchange(ref _lazy, lazy2, null) ?? lazy2;
		return await lazy.Value.ConfigureAwait(continueOnCapturedContext: false);
	}

	public virtual Task ClearAsync()
	{
		Interlocked.Exchange(ref _lazy, null);
		return Task.CompletedTask;
	}
}
