using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.EventBus.Distributed;

internal interface IInboxProcessor
{
	Task StartAsync(InboxConfig inboxConfig, CancellationToken cancellationToken = default(CancellationToken));

	Task StopAsync(CancellationToken cancellationToken = default(CancellationToken));
}
