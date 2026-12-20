using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CommunityToolkit.Mvvm.ComponentModel;

public abstract class ObservableObject : INotifyPropertyChanged, INotifyPropertyChanging
{
	private interface ITaskNotifier<TTask> where TTask : Task
	{
		TTask? Task { get; set; }
	}

	protected sealed class TaskNotifier : ITaskNotifier<Task>
	{
		private Task? task;

		Task? ITaskNotifier<Task>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task?(TaskNotifier? notifier)
		{
			return notifier?.task;
		}
	}

	protected sealed class TaskNotifier<T> : ITaskNotifier<Task<T>>
	{
		private Task<T>? task;

		Task<T>? ITaskNotifier<Task<T>>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task<T>?(TaskNotifier<T>? notifier)
		{
			return notifier?.task;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public event PropertyChangingEventHandler? PropertyChanging;

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		System.ExceptionPolyfills.ThrowIfNull(e, "e");
		PropertyChanged?.Invoke(this, e);
	}

	protected virtual void OnPropertyChanging(PropertyChangingEventArgs e)
	{
		System.ExceptionPolyfills.ThrowIfNull(e, "e");
		if (FeatureSwitches.EnableINotifyPropertyChangingSupport)
		{
			PropertyChanging?.Invoke(this, e);
		}
	}

	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
	}

	protected void OnPropertyChanging([CallerMemberName] string? propertyName = null)
	{
		if (FeatureSwitches.EnableINotifyPropertyChangingSupport)
		{
			OnPropertyChanging(new PropertyChangingEventArgs(propertyName));
		}
	}

	protected bool SetProperty<T>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullIfNotNull("newValue")] ref T field, T newValue, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, newValue))
		{
			return false;
		}
		OnPropertyChanging(propertyName);
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	protected bool SetProperty<T>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullIfNotNull("newValue")] ref T field, T newValue, IEqualityComparer<T> comparer, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		if (comparer.Equals(field, newValue))
		{
			return false;
		}
		OnPropertyChanging(propertyName);
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	protected bool SetProperty<T>(T oldValue, T newValue, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		OnPropertyChanging(propertyName);
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	protected bool SetProperty<T>(T oldValue, T newValue, IEqualityComparer<T> comparer, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		OnPropertyChanging(propertyName);
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	protected bool SetProperty<TModel, T>(T oldValue, T newValue, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		System.ExceptionPolyfills.ThrowIfNull(model, "model");
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		OnPropertyChanging(propertyName);
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	protected bool SetProperty<TModel, T>(T oldValue, T newValue, IEqualityComparer<T> comparer, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		System.ExceptionPolyfills.ThrowIfNull(model, "model");
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		OnPropertyChanging(propertyName);
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	protected bool SetPropertyAndNotifyOnCompletion([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNull] ref TaskNotifier? taskNotifier, Task? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, null, propertyName);
	}

	protected bool SetPropertyAndNotifyOnCompletion([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNull] ref TaskNotifier? taskNotifier, Task? newValue, Action<Task?> callback, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, callback, propertyName);
	}

	protected bool SetPropertyAndNotifyOnCompletion<T>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, null, propertyName);
	}

	protected bool SetPropertyAndNotifyOnCompletion<T>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, Action<Task<T>?> callback, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, callback, propertyName);
	}

	private bool SetPropertyAndNotifyOnCompletion<TTask>(ITaskNotifier<TTask> taskNotifier, TTask? newValue, Action<TTask?>? callback, [CallerMemberName] string? propertyName = null) where TTask : Task
	{
		if (taskNotifier.Task == newValue)
		{
			return false;
		}
		bool num = newValue?.IsCompleted ?? true;
		OnPropertyChanging(propertyName);
		taskNotifier.Task = newValue;
		OnPropertyChanged(propertyName);
		if (num)
		{
			if (callback != null)
			{
				callback(newValue);
			}
			return true;
		}
		MonitorTask();
		return true;
		async void MonitorTask()
		{
			await newValue.GetAwaitableWithoutEndValidation();
			if (taskNotifier.Task == newValue)
			{
				OnPropertyChanged(propertyName);
			}
			if (callback != null)
			{
				callback(newValue);
			}
		}
	}
}
