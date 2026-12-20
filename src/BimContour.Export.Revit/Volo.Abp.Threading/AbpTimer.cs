using System;
using System.Threading;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.ExceptionHandling;

namespace Volo.Abp.Threading;

internal class AbpTimer : ITransientDependency
{
	private readonly Timer _taskTimer;

	private volatile bool _performingTasks;

	private volatile bool _isRunning;

	public int Period { get; set; }

	public bool RunOnStart { get; set; }

	public ILogger<AbpTimer> Logger { get; set; }

	public IExceptionNotifier ExceptionNotifier { get; set; }

	public event EventHandler Elapsed;

	public AbpTimer()
	{
		ExceptionNotifier = NullExceptionNotifier.Instance;
		Logger = NullLogger<AbpTimer>.Instance;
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
		try
		{
			Elapsed.InvokeSafely(this, EventArgs.Empty);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Logger.LogException(ex2);
			AsyncHelper.RunSync(() => ExceptionNotifier.NotifyAsync(ex2));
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
