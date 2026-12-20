using System.Collections.Concurrent;
using System.Threading;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Threading;

internal class AsyncLocalAmbientDataContext : IAmbientDataContext, ISingletonDependency
{
	private static readonly ConcurrentDictionary<string, AsyncLocal<object?>> AsyncLocalDictionary = new ConcurrentDictionary<string, AsyncLocal<object>>();

	public void SetData(string key, object? value)
	{
		AsyncLocalDictionary.GetOrAdd(key, (string k) => new AsyncLocal<object>()).Value = value;
	}

	public object? GetData(string key)
	{
		return AsyncLocalDictionary.GetOrAdd(key, (string k) => new AsyncLocal<object>()).Value;
	}
}
