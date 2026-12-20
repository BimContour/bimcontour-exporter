using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Extensions.Hosting;

internal interface IHostedService
{
	Task StartAsync(CancellationToken cancellationToken);

	Task StopAsync(CancellationToken cancellationToken);
}
