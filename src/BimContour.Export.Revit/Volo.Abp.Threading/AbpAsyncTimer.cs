using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.ExceptionHandling;

namespace Volo.Abp.Threading;

internal class AbpAsyncTimer : ITransientDependency
{
	public Func<AbpAsyncTimer, Task> Elapsed = (AbpAsyncTimer _) => Task.CompletedTask;

	private readonly Timer _taskTimer;

	private volatile bool _performingTasks;

	private volatile bool _isRunning;

	public int Period { get; set; }

	public bool RunOnStart { get; set; }

	public ILogger<AbpAsyncTimer> Logger { get; set; }

	public IExceptionNotifier ExceptionNotifier { get; set; }

	public AbpAsyncTimer()
	{
		ExceptionNotifier = NullExceptionNotifier.Instance;
		Logger = NullLogger<AbpAsyncTimer>.Instance;
		_taskTimer = new Timer(TimerCallBack, null, -1, -1);
	}

	public void Start(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (Period <= 0)
		{
			throw new AbpException("Period should be set before starting the timer!");
		}
		lock (_taskTimer)
		{
			_taskTimer.Change((!RunOnStart) ? Period : 0, -1);
			_isRunning = true;
		}
	}

	public void Stop(CancellationToken cancellationToken = default(CancellationToken))
	{
		lock (_taskTimer)
		{
			_taskTimer.Change(-1, -1);
			while (_performingTasks)
			{
				Monitor.Wait(_taskTimer);
			}
			_isRunning = false;
		}
	}

	private void TimerCallBack(object state)
	{
		lock (_taskTimer)
		{
			if (!_isRunning || _performingTasks)
			{
				return;
			}
			_taskTimer.Change(-1, -1);
			_performingTasks = true;
		}
		Timer_Elapsed();
	}

	private async Task Timer_Elapsed()
	{
		_ = 1;
		try
		{
			await Elapsed(this).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			Logger.LogException(ex);
			await ExceptionNotifier.NotifyAsync(ex).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			lock (_taskTimer)
			{
				_performingTasks = false;
				if (_isRunning)
				{
					_taskTimer.Change(Period, -1);
				}
				Monitor.Pulse(_taskTimer);
			}
		}
	}
}
