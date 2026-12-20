using System;
using System.Threading.Tasks;

namespace Volo.Abp.EventBus.Distributed;

internal interface IDistributedEventBus : IEventBus
{
	IDisposable Subscribe<TEvent>(IDistributedEventHandler<TEvent> handler) where TEvent : class;

	Task PublishAsync<TEvent>(TEvent eventData, bool onUnitOfWorkComplete = true, bool useOutbox = true) where TEvent : class;

	Task PublishAsync(Type eventType, object eventData, bool onUnitOfWorkComplete = true, bool useOutbox = true);

	IDisposable Subscribe(string eventName, IDistributedEventHandler<DynamicEventData> handler);

	Task PublishAsync(string eventName, object eventData, bool onUnitOfWorkComplete = true, bool useOutbox = true);
}
