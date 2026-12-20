using System;
using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.Threading;

internal class AsyncOneTimeRunner
{
	private volatile bool _runBefore;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public async Task RunAsync(Func<Task> action)
	{
		if (_runBefore)
		{
			return;
		}
		using (await _semaphore.LockAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			if (_runBefore)
			{
				return;
			}
			await action().ConfigureAwait(continueOnCapturedContext: false);
			_runBefore = true;
		}
	}
}
