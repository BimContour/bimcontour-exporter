using System;
using System.Threading.Tasks;

namespace Volo.Abp.EventBus;

internal interface IEventBus
{
	Task PublishAsync<TEvent>(TEvent eventData, bool onUnitOfWorkComplete = true) where TEvent : class;

	Task PublishAsync(Type eventType, object eventData, bool onUnitOfWorkComplete = true);

	Task PublishAsync(string eventName, object eventData, bool onUnitOfWorkComplete = true);

	IDisposable Subscribe<TEvent>(Func<TEvent, Task> action) where TEvent : class;

	IDisposable Subscribe<TEvent, THandler>() where TEvent : class where THandler : IEventHandler, new();

	IDisposable Subscribe(Type eventType, IEventHandler handler);

	IDisposable Subscribe(string eventName, IEventHandler handler);

	IDisposable Subscribe(string eventName, IEventHandlerFactory handler);

	IDisposable Subscribe<TEvent>(IEventHandlerFactory factory) where TEvent : class;

	IDisposable Subscribe(Type eventType, IEventHandlerFactory factory);

	void Unsubscribe<TEvent>(Func<TEvent, Task> action) where TEvent : class;

	void Unsubscribe<TEvent>(ILocalEventHandler<TEvent> handler) where TEvent : class;

	void Unsubscribe(Type eventType, IEventHandler handler);

	void Unsubscribe<TEvent>(IEventHandlerFactory factory) where TEvent : class;

	void Unsubscribe(Type eventType, IEventHandlerFactory factory);

	void Unsubscribe(string eventName, IEventHandlerFactory factory);

	void Unsubscribe(string eventName, IEventHandler handler);

	void UnsubscribeAll<TEvent>() where TEvent : class;

	void UnsubscribeAll(Type eventType);

	void UnsubscribeAll(string eventName);
}
