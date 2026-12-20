using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Microsoft.Extensions.DependencyInjection;

[DebuggerDisplay("{ServiceProvider,nq}")]
internal readonly struct AsyncServiceScope : IServiceScope, IDisposable, IAsyncDisposable
{
	private readonly IServiceScope _serviceScope;

	public IServiceProvider ServiceProvider => _serviceScope.ServiceProvider;

	public AsyncServiceScope(IServiceScope serviceScope)
	{
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(serviceScope, "serviceScope");
		_serviceScope = serviceScope;
	}

	public void Dispose()
	{
		_serviceScope.Dispose();
	}

	public ValueTask DisposeAsync()
	{
		if (_serviceScope is IAsyncDisposable asyncDisposable)
		{
			return asyncDisposable.DisposeAsync();
		}
		_serviceScope.Dispose();
		return default;
	}
}
