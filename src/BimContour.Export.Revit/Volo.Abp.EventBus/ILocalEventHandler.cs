using System.Threading.Tasks;

namespace Volo.Abp.EventBus;

internal interface ILocalEventHandler<in TEvent> : IEventHandler
{
	Task HandleEventAsync(TEvent eventData);
}
