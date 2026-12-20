using System;

namespace Volo.Abp;

internal class DisposeAction : IDisposable
{
	private readonly Action _action;

	public DisposeAction(Action action)
	{
		Check.NotNull(action, "action");
		_action = action;
	}

	public void Dispose()
	{
		_action();
	}
}
internal class DisposeAction<T> : IDisposable
{
	private readonly Action<T> _action;

	private readonly T? _parameter;

	public DisposeAction(Action<T> action, T parameter)
	{
		Check.NotNull(action, "action");
		_action = action;
		_parameter = parameter;
	}

	public void Dispose()
	{
		if (_parameter != null)
		{
			_action(_parameter);
		}
	}
}
