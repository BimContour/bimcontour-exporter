using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input.Internals;

namespace CommunityToolkit.Mvvm.Input;

internal sealed class AsyncRelayCommand : IAsyncRelayCommand, IRelayCommand, ICommand, INotifyPropertyChanged, ICancellationAwareCommand
{
	internal static readonly PropertyChangedEventArgs ExecutionTaskChangedEventArgs = new PropertyChangedEventArgs("ExecutionTask");

	internal static readonly PropertyChangedEventArgs CanBeCanceledChangedEventArgs = new PropertyChangedEventArgs("CanBeCanceled");

	internal static readonly PropertyChangedEventArgs IsCancellationRequestedChangedEventArgs = new PropertyChangedEventArgs("IsCancellationRequested");

	internal static readonly PropertyChangedEventArgs IsRunningChangedEventArgs = new PropertyChangedEventArgs("IsRunning");

	private readonly Func<Task>? execute;

	private readonly Func<CancellationToken, Task>? cancelableExecute;

	private readonly Func<bool>? canExecute;

	private readonly AsyncRelayCommandOptions options;

	private CancellationTokenSource? cancellationTokenSource;

	private Task? executionTask;

	public Task? ExecutionTask
	{
		get
		{
			return executionTask;
		}
		private set
		{
			if (executionTask != value)
			{
				executionTask = value;
				PropertyChanged?.Invoke(this, ExecutionTaskChangedEventArgs);
				PropertyChanged?.Invoke(this, IsRunningChangedEventArgs);
				bool num = value?.IsCompleted ?? true;
				if (cancellationTokenSource != null)
				{
					PropertyChanged?.Invoke(this, CanBeCanceledChangedEventArgs);
					PropertyChanged?.Invoke(this, IsCancellationRequestedChangedEventArgs);
				}
				if (!num)
				{
					MonitorTask(this, value);
				}
			}
			static async void MonitorTask(AsyncRelayCommand @this, Task task)
			{
				await task.GetAwaitableWithoutEndValidation();
				if (@this.executionTask == task)
				{
					@this.PropertyChanged?.Invoke(@this, ExecutionTaskChangedEventArgs);
					@this.PropertyChanged?.Invoke(@this, IsRunningChangedEventArgs);
					if (@this.cancellationTokenSource != null)
					{
						@this.PropertyChanged?.Invoke(@this, CanBeCanceledChangedEventArgs);
					}
					if ((@this.options & AsyncRelayCommandOptions.AllowConcurrentExecutions) == 0)
					{
						@this.CanExecuteChanged?.Invoke(@this, EventArgs.Empty);
					}
				}
			}
		}
	}

	public bool CanBeCanceled
	{
		get
		{
			if (IsRunning)
			{
				CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource;
				if (cancellationTokenSource != null)
				{
					return !cancellationTokenSource.IsCancellationRequested;
				}
				return false;
			}
			return false;
		}
	}

	public bool IsCancellationRequested => cancellationTokenSource?.IsCancellationRequested ?? false;

	public bool IsRunning
	{
		get
		{
			Task task = ExecutionTask;
			if (task != null)
			{
				return !task.IsCompleted;
			}
			return false;
		}
	}

	bool ICancellationAwareCommand.IsCancellationSupported => execute == null;

	public event PropertyChangedEventHandler? PropertyChanged;

	public event EventHandler? CanExecuteChanged;

	public AsyncRelayCommand(Func<Task> execute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		this.execute = execute;
	}

	public AsyncRelayCommand(Func<Task> execute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		this.execute = execute;
		this.options = options;
	}

	public AsyncRelayCommand(Func<CancellationToken, Task> cancelableExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		this.cancelableExecute = cancelableExecute;
	}

	public AsyncRelayCommand(Func<CancellationToken, Task> cancelableExecute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		this.cancelableExecute = cancelableExecute;
		this.options = options;
	}

	public AsyncRelayCommand(Func<Task> execute, Func<bool> canExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.execute = execute;
		this.canExecute = canExecute;
	}

	public AsyncRelayCommand(Func<Task> execute, Func<bool> canExecute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.execute = execute;
		this.canExecute = canExecute;
		this.options = options;
	}

	public AsyncRelayCommand(Func<CancellationToken, Task> cancelableExecute, Func<bool> canExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.cancelableExecute = cancelableExecute;
		this.canExecute = canExecute;
	}

	public AsyncRelayCommand(Func<CancellationToken, Task> cancelableExecute, Func<bool> canExecute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.cancelableExecute = cancelableExecute;
		this.canExecute = canExecute;
		this.options = options;
	}

	public void NotifyCanExecuteChanged()
	{
		CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool CanExecute(object? parameter)
	{
		Func<bool>? func = canExecute;
		if (func == null || func())
		{
			if ((options & AsyncRelayCommandOptions.AllowConcurrentExecutions) == 0)
			{
				return ExecutionTask?.IsCompleted ?? true;
			}
			return true;
		}
		return false;
	}

	public void Execute(object? parameter)
	{
		Task task = ExecuteAsync(parameter);
		if ((options & AsyncRelayCommandOptions.FlowExceptionsToTaskScheduler) == 0)
		{
			AwaitAndThrowIfFailed(task);
		}
	}

	public Task ExecuteAsync(object? parameter)
	{
		Task result;
		if (execute != null)
		{
			Task task = (ExecutionTask = execute());
			result = task;
		}
		else
		{
			this.cancellationTokenSource?.Cancel();
			CancellationTokenSource cancellationTokenSource = (this.cancellationTokenSource = new CancellationTokenSource());
			Task task = (ExecutionTask = cancelableExecute(cancellationTokenSource.Token));
			result = task;
		}
		if ((options & AsyncRelayCommandOptions.AllowConcurrentExecutions) == 0)
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
		return result;
	}

	public void Cancel()
	{
		CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource;
		if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
		{
			cancellationTokenSource.Cancel();
			PropertyChanged?.Invoke(this, CanBeCanceledChangedEventArgs);
			PropertyChanged?.Invoke(this, IsCancellationRequestedChangedEventArgs);
		}
	}

	internal static async void AwaitAndThrowIfFailed(Task executionTask)
	{
		await executionTask;
	}
}
internal sealed class AsyncRelayCommand<T> : IAsyncRelayCommand<T>, IAsyncRelayCommand, IRelayCommand, ICommand, INotifyPropertyChanged, IRelayCommand<T>, ICancellationAwareCommand
{
	private readonly Func<T?, Task>? execute;

	private readonly Func<T?, CancellationToken, Task>? cancelableExecute;

	private readonly Predicate<T?>? canExecute;

	private readonly AsyncRelayCommandOptions options;

	private CancellationTokenSource? cancellationTokenSource;

	private Task? executionTask;

	public Task? ExecutionTask
	{
		get
		{
			return executionTask;
		}
		private set
		{
			if (executionTask != value)
			{
				executionTask = value;
				PropertyChanged?.Invoke(this, AsyncRelayCommand.ExecutionTaskChangedEventArgs);
				PropertyChanged?.Invoke(this, AsyncRelayCommand.IsRunningChangedEventArgs);
				bool num = value?.IsCompleted ?? true;
				if (cancellationTokenSource != null)
				{
					PropertyChanged?.Invoke(this, AsyncRelayCommand.CanBeCanceledChangedEventArgs);
					PropertyChanged?.Invoke(this, AsyncRelayCommand.IsCancellationRequestedChangedEventArgs);
				}
				if (!num)
				{
					MonitorTask(this, value);
				}
			}
			static async void MonitorTask(AsyncRelayCommand<T> @this, Task task)
			{
				await task.GetAwaitableWithoutEndValidation();
				if (@this.executionTask == task)
				{
					@this.PropertyChanged?.Invoke(@this, AsyncRelayCommand.ExecutionTaskChangedEventArgs);
					@this.PropertyChanged?.Invoke(@this, AsyncRelayCommand.IsRunningChangedEventArgs);
					if (@this.cancellationTokenSource != null)
					{
						@this.PropertyChanged?.Invoke(@this, AsyncRelayCommand.CanBeCanceledChangedEventArgs);
					}
					if ((@this.options & AsyncRelayCommandOptions.AllowConcurrentExecutions) == 0)
					{
						@this.CanExecuteChanged?.Invoke(@this, EventArgs.Empty);
					}
				}
			}
		}
	}

	public bool CanBeCanceled
	{
		get
		{
			if (IsRunning)
			{
				CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource;
				if (cancellationTokenSource != null)
				{
					return !cancellationTokenSource.IsCancellationRequested;
				}
				return false;
			}
			return false;
		}
	}

	public bool IsCancellationRequested => cancellationTokenSource?.IsCancellationRequested ?? false;

	public bool IsRunning
	{
		get
		{
			Task task = ExecutionTask;
			if (task != null)
			{
				return !task.IsCompleted;
			}
			return false;
		}
	}

	bool ICancellationAwareCommand.IsCancellationSupported => execute == null;

	public event PropertyChangedEventHandler? PropertyChanged;

	public event EventHandler? CanExecuteChanged;

	public AsyncRelayCommand(Func<T?, Task> execute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		this.execute = execute;
	}

	public AsyncRelayCommand(Func<T?, Task> execute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		this.execute = execute;
		this.options = options;
	}

	public AsyncRelayCommand(Func<T?, CancellationToken, Task> cancelableExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		this.cancelableExecute = cancelableExecute;
	}

	public AsyncRelayCommand(Func<T?, CancellationToken, Task> cancelableExecute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		this.cancelableExecute = cancelableExecute;
		this.options = options;
	}

	public AsyncRelayCommand(Func<T?, Task> execute, Predicate<T?> canExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.execute = execute;
		this.canExecute = canExecute;
	}

	public AsyncRelayCommand(Func<T?, Task> execute, Predicate<T?> canExecute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.execute = execute;
		this.canExecute = canExecute;
		this.options = options;
	}

	public AsyncRelayCommand(Func<T?, CancellationToken, Task> cancelableExecute, Predicate<T?> canExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.cancelableExecute = cancelableExecute;
		this.canExecute = canExecute;
	}

	public AsyncRelayCommand(Func<T?, CancellationToken, Task> cancelableExecute, Predicate<T?> canExecute, AsyncRelayCommandOptions options)
	{
		System.ExceptionPolyfills.ThrowIfNull(cancelableExecute, "cancelableExecute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.cancelableExecute = cancelableExecute;
		this.canExecute = canExecute;
		this.options = options;
	}

	public void NotifyCanExecuteChanged()
	{
		CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool CanExecute(T? parameter)
	{
		Predicate<T?>? predicate = canExecute;
		if (predicate == null || predicate(parameter))
		{
			if ((options & AsyncRelayCommandOptions.AllowConcurrentExecutions) == 0)
			{
				return ExecutionTask?.IsCompleted ?? true;
			}
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool CanExecute(object? parameter)
	{
		if (parameter == null && default(T) != null)
		{
			return false;
		}
		if (!RelayCommand<T>.TryGetCommandArgument(parameter, out T result))
		{
			RelayCommand<T>.ThrowArgumentExceptionForInvalidCommandArgument(parameter);
		}
		return CanExecute(result);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Execute(T? parameter)
	{
		Task task = ExecuteAsync(parameter);
		if ((options & AsyncRelayCommandOptions.FlowExceptionsToTaskScheduler) == 0)
		{
			AsyncRelayCommand.AwaitAndThrowIfFailed(task);
		}
	}

	public void Execute(object? parameter)
	{
		if (!RelayCommand<T>.TryGetCommandArgument(parameter, out T result))
		{
			RelayCommand<T>.ThrowArgumentExceptionForInvalidCommandArgument(parameter);
		}
		Execute(result);
	}

	public Task ExecuteAsync(T? parameter)
	{
		Task result;
		if (execute != null)
		{
			Task task = (ExecutionTask = execute(parameter));
			result = task;
		}
		else
		{
			this.cancellationTokenSource?.Cancel();
			CancellationTokenSource cancellationTokenSource = (this.cancellationTokenSource = new CancellationTokenSource());
			Task task = (ExecutionTask = cancelableExecute(parameter, cancellationTokenSource.Token));
			result = task;
		}
		if ((options & AsyncRelayCommandOptions.AllowConcurrentExecutions) == 0)
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
		return result;
	}

	public Task ExecuteAsync(object? parameter)
	{
		if (!RelayCommand<T>.TryGetCommandArgument(parameter, out T result))
		{
			RelayCommand<T>.ThrowArgumentExceptionForInvalidCommandArgument(parameter);
		}
		return ExecuteAsync(result);
	}

	public void Cancel()
	{
		CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource;
		if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
		{
			cancellationTokenSource.Cancel();
			PropertyChanged?.Invoke(this, AsyncRelayCommand.CanBeCanceledChangedEventArgs);
			PropertyChanged?.Invoke(this, AsyncRelayCommand.IsCancellationRequestedChangedEventArgs);
		}
	}
}
