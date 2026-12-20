using System;
using System.Collections.Generic;

namespace Volo.Abp.EventBus.Local;

internal interface ILocalEventBus : IEventBus
{
	IDisposable Subscribe<TEvent>(ILocalEventHandler<TEvent> handler) where TEvent : class;

	List<EventTypeWithEventHandlerFactories> GetEventHandlerFactories(Type eventType);

	List<EventTypeWithEventHandlerFactories> GetDynamicEventHandlerFactories(string eventName);
}
