using System;
using System.Threading.Tasks;

namespace Volo.Abp.EventBus;

internal interface IEventHandlerInvoker
{
	Task InvokeAsync(IEventHandler eventHandler, object eventData, Type eventType);
}
