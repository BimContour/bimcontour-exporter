using System;

namespace Microsoft.Extensions.Logging;

internal sealed class _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENullExternalScopeProvider : IExternalScopeProvider
{
	public static IExternalScopeProvider Instance { get; } = new _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENullExternalScopeProvider();

	private _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENullExternalScopeProvider()
	{
	}

	void IExternalScopeProvider.ForEachScope<TState>(Action<object, TState> callback, TState state)
	{
	}

	IDisposable IExternalScopeProvider.Push(object state)
	{
		return _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENullScope.Instance;
	}
}
