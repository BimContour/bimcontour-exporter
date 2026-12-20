using System.Threading.Tasks;

namespace Volo.Abp.EventBus.Distributed;

internal interface IDistributedEventHandler<in TEvent> : IEventHandler
{
	Task HandleEventAsync(TEvent eventData);
}
