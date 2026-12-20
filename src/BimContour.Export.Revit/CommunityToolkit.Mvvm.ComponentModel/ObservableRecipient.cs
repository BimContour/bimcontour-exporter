using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace CommunityToolkit.Mvvm.ComponentModel;

internal abstract class ObservableRecipient : ObservableObject
{
	private bool isActive;

	protected IMessenger Messenger { get; }

	public bool IsActive
	{
		get
		{
			return isActive;
		}
		set
		{
			if (SetProperty(ref isActive, value, broadcast: true, "IsActive"))
			{
				if (value)
				{
					OnActivated();
				}
				else
				{
					OnDeactivated();
				}
			}
		}
	}

	protected ObservableRecipient()
		: this(WeakReferenceMessenger.Default)
	{
	}

	protected ObservableRecipient(IMessenger messenger)
	{
		System.ExceptionPolyfills.ThrowIfNull(messenger, "messenger");
		Messenger = messenger;
	}

	protected virtual void OnActivated()
	{
		Messenger.RegisterAll(this);
	}

	protected virtual void OnDeactivated()
	{
		Messenger.UnregisterAll(this);
	}

	protected virtual void Broadcast<T>(T oldValue, T newValue, string? propertyName)
	{
		PropertyChangedMessage<T> message = new PropertyChangedMessage<T>(this, propertyName, oldValue, newValue);
		Messenger.Send(message);
	}

	protected bool SetProperty<T>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullIfNotNull("newValue")] ref T field, T newValue, bool broadcast, [CallerMemberName] string? propertyName = null)
	{
		T oldValue = field;
		bool flag = SetProperty(ref field, newValue, propertyName);
		if (flag & broadcast)
		{
			Broadcast(oldValue, newValue, propertyName);
		}
		return flag;
	}

	protected bool SetProperty<T>([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullIfNotNull("newValue")] ref T field, T newValue, IEqualityComparer<T> comparer, bool broadcast, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		T oldValue = field;
		bool flag = SetProperty(ref field, newValue, comparer, propertyName);
		if (flag & broadcast)
		{
			Broadcast(oldValue, newValue, propertyName);
		}
		return flag;
	}

	protected bool SetProperty<T>(T oldValue, T newValue, Action<T> callback, bool broadcast, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		bool flag = SetProperty(oldValue, newValue, callback, propertyName);
		if (flag & broadcast)
		{
			Broadcast(oldValue, newValue, propertyName);
		}
		return flag;
	}

	protected bool SetProperty<T>(T oldValue, T newValue, IEqualityComparer<T> comparer, Action<T> callback, bool broadcast, [CallerMemberName] string? propertyName = null)
	{
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		bool flag = SetProperty(oldValue, newValue, comparer, callback, propertyName);
		if (flag & broadcast)
		{
			Broadcast(oldValue, newValue, propertyName);
		}
		return flag;
	}

	protected bool SetProperty<TModel, T>(T oldValue, T newValue, TModel model, Action<TModel, T> callback, bool broadcast, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		System.ExceptionPolyfills.ThrowIfNull(model, "model");
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		bool flag = SetProperty(oldValue, newValue, model, callback, propertyName);
		if (flag & broadcast)
		{
			Broadcast(oldValue, newValue, propertyName);
		}
		return flag;
	}

	protected bool SetProperty<TModel, T>(T oldValue, T newValue, IEqualityComparer<T> comparer, TModel model, Action<TModel, T> callback, bool broadcast, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		System.ExceptionPolyfills.ThrowIfNull(comparer, "comparer");
		System.ExceptionPolyfills.ThrowIfNull(model, "model");
		System.ExceptionPolyfills.ThrowIfNull(callback, "callback");
		bool flag = SetProperty(oldValue, newValue, comparer, model, callback, propertyName);
		if (flag & broadcast)
		{
			Broadcast(oldValue, newValue, propertyName);
		}
		return flag;
	}
}
