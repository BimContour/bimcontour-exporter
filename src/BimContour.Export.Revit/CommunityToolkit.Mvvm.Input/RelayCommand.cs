using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CommunityToolkit.Mvvm.Input;

internal sealed class RelayCommand : IRelayCommand, ICommand
{
	private readonly Action execute;

	private readonly Func<bool>? canExecute;

	public event EventHandler? CanExecuteChanged;

	public RelayCommand(Action execute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		this.execute = execute;
	}

	public RelayCommand(Action execute, Func<bool> canExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.execute = execute;
		this.canExecute = canExecute;
	}

	public void NotifyCanExecuteChanged()
	{
		CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool CanExecute(object? parameter)
	{
		return canExecute?.Invoke() ?? true;
	}

	public void Execute(object? parameter)
	{
		execute();
	}
}
internal sealed class RelayCommand<T> : IRelayCommand<T>, IRelayCommand, ICommand
{
	private readonly Action<T?> execute;

	private readonly Predicate<T?>? canExecute;

	public event EventHandler? CanExecuteChanged;

	public RelayCommand(Action<T?> execute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		this.execute = execute;
	}

	public RelayCommand(Action<T?> execute, Predicate<T?> canExecute)
	{
		System.ExceptionPolyfills.ThrowIfNull(execute, "execute");
		System.ExceptionPolyfills.ThrowIfNull(canExecute, "canExecute");
		this.execute = execute;
		this.canExecute = canExecute;
	}

	public void NotifyCanExecuteChanged()
	{
		CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool CanExecute(T? parameter)
	{
		return canExecute?.Invoke(parameter) ?? true;
	}

	public bool CanExecute(object? parameter)
	{
		if (parameter == null && default(T) != null)
		{
			return false;
		}
		if (!TryGetCommandArgument(parameter, out T result))
		{
			ThrowArgumentExceptionForInvalidCommandArgument(parameter);
		}
		return CanExecute(result);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Execute(T? parameter)
	{
		execute(parameter);
	}

	public void Execute(object? parameter)
	{
		if (!TryGetCommandArgument(parameter, out T result))
		{
			ThrowArgumentExceptionForInvalidCommandArgument(parameter);
		}
		Execute(result);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetCommandArgument(object? parameter, out T? result)
	{
		if (parameter == null && default(T) == null)
		{
			result = default;
			return true;
		}
		if (parameter is T val)
		{
			result = val;
			return true;
		}
		result = default;
		return false;
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
	internal static void ThrowArgumentExceptionForInvalidCommandArgument(object? parameter)
	{
		throw GetException(parameter);
		[MethodImpl(MethodImplOptions.NoInlining)]
		static Exception GetException(object? obj)
		{
			if (obj == null)
			{
				return new ArgumentException(string.Format("Parameter \"{0}\" (object) must not be null, as the command type requires an argument of type {1}.", "parameter", typeof(T)), "parameter");
			}
			return new ArgumentException(string.Format("Parameter \"{0}\" (object) cannot be of type {1}, as the command type requires an argument of type {2}.", "parameter", obj.GetType(), typeof(T)), "parameter");
		}
	}
}
