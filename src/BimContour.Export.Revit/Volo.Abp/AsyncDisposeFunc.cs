using System;
using System.Threading.Tasks;

namespace Volo.Abp;

internal class AsyncDisposeFunc : IAsyncDisposable
{
	private readonly Func<Task> _func;

	public AsyncDisposeFunc(Func<Task> func)
	{
		Check.NotNull(func, "func");
		_func = func;
	}

	public async ValueTask DisposeAsync()
	{
		await _func().ConfigureAwait(continueOnCapturedContext: false);
	}
}
