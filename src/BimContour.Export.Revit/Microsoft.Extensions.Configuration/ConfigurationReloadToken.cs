using System;
using System.Threading;
using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.Configuration;

internal class ConfigurationReloadToken : IChangeToken
{
	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	public bool ActiveChangeCallbacks { get; private set; } = true;

	public bool HasChanged => _cts.IsCancellationRequested;

	public IDisposable RegisterChangeCallback(Action<object?> callback, object? state)
	{
		return _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EChangeCallbackRegistrar.UnsafeRegisterChangeCallback(callback, state, _cts.Token, (ConfigurationReloadToken s) =>
		{
			s.ActiveChangeCallbacks = false;
		}, this);
	}

	public void OnReload()
	{
		_cts.Cancel();
	}
}
