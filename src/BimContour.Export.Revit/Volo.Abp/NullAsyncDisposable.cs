using System;
using System.Threading.Tasks;

namespace Volo.Abp;

internal sealed class NullAsyncDisposable : IAsyncDisposable
{
	public static NullAsyncDisposable Instance { get; } = new NullAsyncDisposable();

	private NullAsyncDisposable()
	{
	}

	public ValueTask DisposeAsync()
	{
		return default;
	}
}
