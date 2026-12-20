using System.Collections.Generic;

namespace Volo.Abp.EventBus;

internal interface IEventHandlerFactory
{
	IEventHandlerDisposeWrapper GetHandler();

	bool IsInFactories(List<IEventHandlerFactory> handlerFactories);
}
