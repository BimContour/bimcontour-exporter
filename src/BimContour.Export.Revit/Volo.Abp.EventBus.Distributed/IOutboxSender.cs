using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.EventBus.Distributed;

internal interface IOutboxSender
{
	Task StartAsync(OutboxConfig outboxConfig, CancellationToken cancellationToken = default(CancellationToken));

	Task StopAsync(CancellationToken cancellationToken = default(CancellationToken));
}
