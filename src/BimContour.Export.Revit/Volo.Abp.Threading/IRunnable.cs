using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.Threading;

internal interface IRunnable
{
	Task StartAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task StopAsync(CancellationToken cancellationToken = default(CancellationToken));
}
