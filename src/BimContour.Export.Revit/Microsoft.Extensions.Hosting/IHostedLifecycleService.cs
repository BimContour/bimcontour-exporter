using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Extensions.Hosting;

internal interface IHostedLifecycleService : IHostedService
{
	Task StartingAsync(CancellationToken cancellationToken);

	Task StartedAsync(CancellationToken cancellationToken);

	Task StoppingAsync(CancellationToken cancellationToken);

	Task StoppedAsync(CancellationToken cancellationToken);
}
