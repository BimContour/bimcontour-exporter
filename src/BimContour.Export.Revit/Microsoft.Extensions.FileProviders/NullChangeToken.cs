using System;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders;

internal sealed class NullChangeToken : IChangeToken
{
	public static NullChangeToken Singleton { get; } = new NullChangeToken();

	public bool HasChanged => false;

	public bool ActiveChangeCallbacks => false;

	private NullChangeToken()
	{
	}

	public IDisposable RegisterChangeCallback(Action<object?> callback, object? state)
	{
		return _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EEmptyDisposable.Instance;
	}
}
