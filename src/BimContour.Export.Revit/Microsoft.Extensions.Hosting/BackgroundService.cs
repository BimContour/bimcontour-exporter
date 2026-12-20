using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Extensions.Hosting;

internal abstract class BackgroundService : IHostedService, IDisposable
{
	private Task _executeTask;

	private CancellationTokenSource _stoppingCts;

	public virtual Task? ExecuteTask => _executeTask;

	protected abstract Task ExecuteAsync(CancellationToken stoppingToken);

	public virtual Task StartAsync(CancellationToken cancellationToken)
	{
		_stoppingCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		_executeTask = Task.Run(() => ExecuteAsync(_stoppingCts.Token), _stoppingCts.Token);
		return Task.CompletedTask;
	}

	public virtual async Task StopAsync(CancellationToken cancellationToken)
	{
		if (_executeTask != null)
		{
			object obj = null;
			try
			{
				_stoppingCts.Cancel();
			}
			catch (Exception obj2)
			{
				obj = obj2;
			}
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			using (cancellationToken.Register((object s) =>
			{
				((TaskCompletionSource<object>)s).SetCanceled();
			}, taskCompletionSource))
			{
				await Task.WhenAny(_executeTask, taskCompletionSource.Task).ConfigureAwait(continueOnCapturedContext: false);
			}
			object obj3 = obj;
			if (obj3 != null)
			{
				ExceptionDispatchInfo.Capture((Exception)obj3).Throw();
			}
		}
	}

	public virtual void Dispose()
	{
		_stoppingCts?.Cancel();
	}
}
