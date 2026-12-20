using System;

namespace Volo.Abp.EventBus;

internal interface IEventHandlerDisposeWrapper : IDisposable
{
	IEventHandler EventHandler { get; }
}
