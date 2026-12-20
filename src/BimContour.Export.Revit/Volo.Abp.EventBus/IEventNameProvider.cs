using System;

namespace Volo.Abp.EventBus;

internal interface IEventNameProvider
{
	string GetName(Type eventType);
}
