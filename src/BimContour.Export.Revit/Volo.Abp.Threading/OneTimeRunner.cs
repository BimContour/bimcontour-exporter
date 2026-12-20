using System;

namespace Volo.Abp.Threading;

internal class OneTimeRunner
{
	private volatile bool _runBefore;

	public void Run(Action action)
	{
		if (_runBefore)
		{
			return;
		}
		lock (this)
		{
			if (!_runBefore)
			{
				action();
				_runBefore = true;
			}
		}
	}
}
